namespace StayFlow.Application.Dashboard;

public sealed record DashboardMetrics(
    int TotalBookings,
    int ActiveHotels,
    int ActiveRooms,
    int OccupiedRoomsToday,
    decimal ConfirmedBookingValueThisMonth,
    IReadOnlyList<DashboardRecentBooking> RecentBookings);
