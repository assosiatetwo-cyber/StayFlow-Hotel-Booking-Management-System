using Microsoft.EntityFrameworkCore;
using Npgsql;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Domain.Entities;
using StayFlow.Infrastructure.Persistence;

namespace StayFlow.Infrastructure.Persistence.Repositories;

public sealed class BookingRepository(StayFlowDbContext dbContext) : IBookingRepository
{
    public Task<Booking?> GetByIdAsync(int bookingId, CancellationToken cancellationToken) =>
        dbContext.Bookings
            .AsNoTracking()
            .SingleOrDefaultAsync(booking => booking.Id == bookingId, cancellationToken);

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
