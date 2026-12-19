using Microsoft.EntityFrameworkCore;
using Npgsql;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Common;
using StayFlow.Application.Exceptions;
using StayFlow.Application.Rooms;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;

namespace StayFlow.Infrastructure.Persistence.Repositories;

public sealed class RoomRepository(StayFlowDbContext dbContext) : IRoomRepository
{
    public Task<Room?> GetByIdAsync(int roomId, CancellationToken cancellationToken) =>
        dbContext.Rooms
            .AsNoTracking()
            .SingleOrDefaultAsync(
                room => room.Id == roomId &&
                    dbContext.Hotels.Any(hotel =>
                        hotel.Id == room.HotelId && hotel.IsActive),
                cancellationToken);

    public async Task<PagedResult<Room>> SearchByHotelAsync(
        RoomSearchCriteria criteria,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Rooms
            .AsNoTracking()
            .Where(room => room.HotelId == criteria.HotelId);

        if (!includeInactive)
        {
            query = query.Where(room => room.IsActive);
            query = query.Where(room =>
                dbContext.Hotels.Any(hotel =>
                    hotel.Id == room.HotelId && hotel.IsActive));
        }

        if (criteria.Type.HasValue)
        {
            query = query.Where(room => room.Type == criteria.Type.Value);
        }

        if (criteria.MinimumCapacity.HasValue)
        {
            query = query.Where(room => room.Capacity >= criteria.MinimumCapacity.Value);
        }

        if (criteria.MaximumCapacity.HasValue)
        {
            query = query.Where(room => room.Capacity <= criteria.MaximumCapacity.Value);
        }

        if (criteria.MinimumPrice.HasValue)
        {
            query = query.Where(room => room.PricePerNight >= criteria.MinimumPrice.Value);
        }

        if (criteria.MaximumPrice.HasValue)
        {
            query = query.Where(room => room.PricePerNight <= criteria.MaximumPrice.Value);
        }

        if (criteria.CheckIn.HasValue && criteria.CheckOut.HasValue)
        {
            var checkIn = criteria.CheckIn.Value;
            var checkOut = criteria.CheckOut.Value;
            query = query.Where(room =>
                !dbContext.Bookings.Any(booking =>
                    booking.RoomId == room.Id &&
                    (booking.Status == BookingStatus.Pending ||
                     booking.Status == BookingStatus.Confirmed) &&
                    booking.CheckIn < checkOut &&
                    booking.CheckOut > checkIn));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var orderedQuery = (criteria.SortBy, criteria.Descending) switch
        {
            (RoomSortBy.Capacity, true) =>
                query.OrderByDescending(room => room.Capacity).ThenBy(room => room.Id),
            (RoomSortBy.Capacity, false) =>
                query.OrderBy(room => room.Capacity).ThenBy(room => room.Id),
            (RoomSortBy.PricePerNight, true) =>
                query.OrderByDescending(room => room.PricePerNight).ThenBy(room => room.Id),
            (RoomSortBy.PricePerNight, false) =>
                query.OrderBy(room => room.PricePerNight).ThenBy(room => room.Id),
            (RoomSortBy.RoomNumber, true) =>
                query.OrderByDescending(room => room.RoomNumber).ThenBy(room => room.Id),
            _ => query.OrderBy(room => room.RoomNumber).ThenBy(room => room.Id)
        };

        var rooms = await orderedQuery
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<Room>(
            rooms,
            criteria.Page,
            criteria.PageSize,
            totalCount);
    }

    public Task<Room?> GetForManagementAsync(
        int roomId,
        CancellationToken cancellationToken) =>
        dbContext.Rooms.SingleOrDefaultAsync(room => room.Id == roomId, cancellationToken);

    public Task<bool> HotelExistsAsync(
        int hotelId,
        bool includeInactive,
        CancellationToken cancellationToken) =>
        dbContext.Hotels.AnyAsync(
            hotel => hotel.Id == hotelId && (includeInactive || hotel.IsActive),
            cancellationToken);

    public Task<bool> RoomNumberExistsAsync(
        int hotelId,
        string roomNumber,
        int? exceptRoomId,
        CancellationToken cancellationToken) =>
        dbContext.Rooms.AnyAsync(
            room => room.HotelId == hotelId &&
                room.RoomNumber == roomNumber &&
                (!exceptRoomId.HasValue || room.Id != exceptRoomId.Value),
            cancellationToken);

    public async Task AddAsync(Room room, CancellationToken cancellationToken)
    {
        dbContext.Rooms.Add(room);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateRoomNumber(exception))
        {
            throw new RoomNumberAlreadyExistsException();
        }
    }

    private static bool IsDuplicateRoomNumber(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: RoomDatabaseConstraints.RoomNumber
        };
}
