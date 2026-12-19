namespace StayFlow.Application.Bookings;

public sealed record CreateBookingRequest(
    int RoomId,
    int GuestId,
    DateOnly CheckIn,
    DateOnly CheckOut);
