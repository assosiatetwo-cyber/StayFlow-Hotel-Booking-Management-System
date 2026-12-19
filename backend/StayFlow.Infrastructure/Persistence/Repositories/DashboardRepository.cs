using Microsoft.EntityFrameworkCore;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Dashboard;
using StayFlow.Domain.Enums;
using StayFlow.Infrastructure.Persistence;

namespace StayFlow.Infrastructure.Persistence.Repositories;

public sealed class DashboardRepository(StayFlowDbContext dbContext) : IDashboardRepository
{
    public async Task<DashboardMetrics> GetMetricsAsync(
        DateOnly utcToday,
        DateOnly utcMonthStart,
        DateOnly nextUtcMonthStart,
        CancellationToken cancellationToken)
    {
        var totalBookings = await dbContext.Bookings
            .CountAsync(cancellationToken);

        var activeHotels = await dbContext.Hotels
            .CountAsync(hotel => hotel.IsActive, cancellationToken);

        var activeRooms = await dbContext.Rooms
            .Where(room => room.IsActive &&
                dbContext.Hotels.Any(hotel =>
                    hotel.Id == room.HotelId && hotel.IsActive))
            .CountAsync(cancellationToken);

        var occupiedRoomsToday = await (
                from booking in dbContext.Bookings.AsNoTracking()
                join room in dbContext.Rooms.AsNoTracking()
                    on booking.RoomId equals room.Id
                join hotel in dbContext.Hotels.AsNoTracking()
                    on room.HotelId equals hotel.Id
                where
                    room.IsActive &&
                    hotel.IsActive &&
                    (booking.Status == BookingStatus.Pending ||
                        booking.Status == BookingStatus.Confirmed) &&
                    booking.CheckIn <= utcToday &&
                    booking.CheckOut > utcToday
                select room.Id)
            .Distinct()
            .CountAsync(cancellationToken);

        var confirmedBookingValueThisMonth = await dbContext.Database
            .SqlQuery<decimal>($"""
                SELECT COALESCE(
                    SUM("PricePerNight" * ("CheckOut" - "CheckIn")),
                    0
                ) AS "Value"
                FROM "Bookings"
                WHERE "Status" = {BookingStatus.Confirmed.ToString()}
                    AND "CheckIn" >= {utcMonthStart}
                    AND "CheckIn" < {nextUtcMonthStart}
                """)
            .SingleAsync(cancellationToken);

        var recentBookings = await (
                from booking in dbContext.Bookings.AsNoTracking()
                join guest in dbContext.Users.AsNoTracking()
                    on booking.GuestId equals guest.Id
                join room in dbContext.Rooms.AsNoTracking()
                    on booking.RoomId equals room.Id
                join hotel in dbContext.Hotels.AsNoTracking()
                    on room.HotelId equals hotel.Id
                orderby booking.Id descending
                select new DashboardRecentBooking(
                    booking.Id,
                    guest.DisplayName,
                    hotel.Name,
                    room.RoomNumber,
                    booking.CheckIn,
                    booking.CheckOut,
                    booking.PricePerNight,
                    booking.Status))
            .Take(5)
            .ToArrayAsync(cancellationToken);

        return new DashboardMetrics(
            totalBookings,
            activeHotels,
            activeRooms,
            occupiedRoomsToday,
            confirmedBookingValueThisMonth,
            recentBookings);
    }
}
