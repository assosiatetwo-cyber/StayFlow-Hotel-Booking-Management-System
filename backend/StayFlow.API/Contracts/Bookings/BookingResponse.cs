using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;

namespace StayFlow.API.Contracts.Bookings;

/// <summary>Booking details returned by the StayFlow API.</summary>
public sealed record BookingResponse(
    int Id,
    int RoomId,
    int GuestId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Nights,
    decimal PricePerNight,
    decimal TotalPrice,
    BookingStatus Status)
{
    public static BookingResponse From(Booking booking) =>
        new(
            booking.Id,
            booking.RoomId,
            booking.GuestId,
            booking.CheckIn,
            booking.CheckOut,
            booking.Nights,
            booking.PricePerNight,
            booking.TotalPrice,
            booking.Status);
}
