using StayFlow.Domain.Enums;

namespace StayFlow.Application.Dashboard;

public sealed record DashboardRecentBooking(
    int Id,
    string GuestName,
    string HotelName,
    string RoomNumber,
    DateOnly CheckIn,
    DateOnly CheckOut,
    decimal PricePerNight,
    BookingStatus Status)
{
    public decimal TotalPrice => PricePerNight * (CheckOut.DayNumber - CheckIn.DayNumber);
}
