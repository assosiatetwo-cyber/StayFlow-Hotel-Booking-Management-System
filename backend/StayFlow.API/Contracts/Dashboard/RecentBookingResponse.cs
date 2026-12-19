using StayFlow.Application.Dashboard;
using StayFlow.Domain.Enums;

namespace StayFlow.API.Contracts.Dashboard;

/// <summary>Recent booking details displayed on the management dashboard.</summary>
/// <param name="Id">Database-generated booking ID.</param>
/// <param name="GuestName">Display name of the customer.</param>
/// <param name="HotelName">Hotel attached to the reserved room.</param>
/// <param name="RoomNumber">Room number reserved by the customer.</param>
/// <param name="CheckIn">First night of the stay.</param>
/// <param name="CheckOut">Checkout date, which is not an occupied night.</param>
/// <param name="TotalPrice">Total value calculated from the price snapshot and stay length.</param>
/// <param name="Status">Current booking status.</param>
public sealed record RecentBookingResponse(
    int Id,
    string GuestName,
    string HotelName,
    string RoomNumber,
    DateOnly CheckIn,
    DateOnly CheckOut,
    decimal TotalPrice,
    BookingStatus Status)
{
    public static RecentBookingResponse From(DashboardRecentBooking booking) =>
        new(
            booking.Id,
            booking.GuestName,
            booking.HotelName,
            booking.RoomNumber,
            booking.CheckIn,
            booking.CheckOut,
            booking.TotalPrice,
            booking.Status);
}
