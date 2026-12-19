namespace StayFlow.API.Contracts.Dashboard;

/// <summary>Management dashboard counts and current booking metrics.</summary>
/// <param name="AsOfUtcDate">UTC date used to calculate current occupancy.</param>
/// <param name="RevenueMonth">UTC calendar month used for booking value.</param>
/// <param name="TotalBookings">All bookings, including cancelled bookings.</param>
/// <param name="ActiveHotels">Hotels currently available to customers.</param>
/// <param name="ActiveRooms">Active rooms in active hotels.</param>
/// <param name="OccupiedRoomsToday">Active rooms reserved for the UTC date.</param>
/// <param name="OccupancyRatePercent">Occupied rooms divided by active rooms, as a percentage.</param>
/// <param name="ConfirmedBookingValueThisMonth">
/// Estimated value of confirmed stays checking in this month; this is not cash collected.
/// </param>
/// <param name="RecentBookings">The five most recently-created bookings by database ID.</param>
public sealed record DashboardSummaryResponse(
    DateOnly AsOfUtcDate,
    DateOnly RevenueMonth,
    int TotalBookings,
    int ActiveHotels,
    int ActiveRooms,
    int OccupiedRoomsToday,
    decimal OccupancyRatePercent,
    decimal ConfirmedBookingValueThisMonth,
    IReadOnlyList<RecentBookingResponse> RecentBookings);
