namespace StayFlow.Application.Exceptions;

public sealed class RoomUnavailableException(int roomId)
    : Exception($"Room '{roomId}' is inactive or already booked for the selected dates.");
