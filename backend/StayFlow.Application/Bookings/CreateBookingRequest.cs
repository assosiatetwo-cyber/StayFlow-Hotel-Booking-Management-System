namespace StayFlow.Application.Bookings;

public sealed record CreateBookingRequest(
    Guid RoomId,
    Guid GuestId,
    DateOnly CheckIn,
    DateOnly CheckOut);
