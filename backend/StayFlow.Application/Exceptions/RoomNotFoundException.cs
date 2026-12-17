namespace StayFlow.Application.Exceptions;

public sealed class RoomNotFoundException(Guid roomId)
    : Exception($"Room '{roomId}' was not found.");
