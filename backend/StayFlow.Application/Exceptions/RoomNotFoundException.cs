namespace StayFlow.Application.Exceptions;

public sealed class RoomNotFoundException(int roomId)
    : Exception($"Room '{roomId}' was not found.");
