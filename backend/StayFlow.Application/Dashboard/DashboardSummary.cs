namespace StayFlow.Application.Dashboard;

public sealed record DashboardSummary(
    DateOnly AsOfUtcDate,
    DateOnly RevenueMonth,
    int TotalBookings,
    int ActiveHotels,
    int ActiveRooms,
    int OccupiedRoomsToday,
    decimal OccupancyRatePercent,
    decimal ConfirmedBookingValueThisMonth,
    IReadOnlyList<DashboardRecentBooking> RecentBookings);
