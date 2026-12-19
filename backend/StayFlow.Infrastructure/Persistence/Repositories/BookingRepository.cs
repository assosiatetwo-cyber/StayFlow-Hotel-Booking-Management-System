using Microsoft.EntityFrameworkCore;
using Npgsql;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Bookings;
using StayFlow.Application.Common;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;
using StayFlow.Infrastructure.Persistence;

namespace StayFlow.Infrastructure.Persistence.Repositories;

public sealed class BookingRepository(StayFlowDbContext dbContext) : IBookingRepository
{
    public Task<Booking?> GetByIdAsync(int bookingId, CancellationToken cancellationToken) =>
        dbContext.Bookings
            .AsNoTracking()
            .SingleOrDefaultAsync(booking => booking.Id == bookingId, cancellationToken);

    public async Task<PagedResult<Booking>> SearchAsync(
        BookingSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Bookings.AsNoTracking().AsQueryable();

        if (criteria.GuestId.HasValue)
        {
            query = query.Where(booking => booking.GuestId == criteria.GuestId.Value);
        }

        if (criteria.RoomId.HasValue)
        {
            query = query.Where(booking => booking.RoomId == criteria.RoomId.Value);
        }

        if (criteria.Status.HasValue)
        {
            query = query.Where(booking => booking.Status == criteria.Status.Value);
        }

        if (criteria.CheckInFrom.HasValue)
        {
            query = query.Where(booking => booking.CheckIn >= criteria.CheckInFrom.Value);
        }

        if (criteria.CheckInTo.HasValue)
        {
            query = query.Where(booking => booking.CheckIn <= criteria.CheckInTo.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var orderedQuery = (criteria.SortBy, criteria.Descending) switch
        {
            (BookingSortBy.CheckOut, false) =>
                query.OrderBy(booking => booking.CheckOut).ThenBy(booking => booking.Id),
            (BookingSortBy.CheckOut, true) =>
                query.OrderByDescending(booking => booking.CheckOut)
                    .ThenByDescending(booking => booking.Id),
            (BookingSortBy.Status, false) =>
                query.OrderBy(booking => booking.Status).ThenBy(booking => booking.Id),
            (BookingSortBy.Status, true) =>
                query.OrderByDescending(booking => booking.Status)
                    .ThenByDescending(booking => booking.Id),
            (BookingSortBy.CheckIn, true) =>
                query.OrderByDescending(booking => booking.CheckIn)
                    .ThenByDescending(booking => booking.Id),
            _ =>
                query.OrderBy(booking => booking.CheckIn).ThenBy(booking => booking.Id)
        };

        var items = await orderedQuery
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<Booking>(
            items,
            criteria.Page,
            criteria.PageSize,
            totalCount);
    }

    public Task<Booking?> GetForUpdateAsync(
        int bookingId,
        CancellationToken cancellationToken) =>
        dbContext.Bookings
            .SingleOrDefaultAsync(booking => booking.Id == bookingId, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task<bool> TryAddIfAvailableAsync(
        Booking booking,
        CancellationToken cancellationToken)
    {
        dbContext.Bookings.Add(booking);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsRoomDateConflict(exception))
        {
            dbContext.Entry(booking).State = EntityState.Detached;
            return false;
        }
    }

    private static bool IsRoomDateConflict(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ExclusionViolation,
            ConstraintName: BookingDatabaseConstraints.RoomDateRange
        };
}
