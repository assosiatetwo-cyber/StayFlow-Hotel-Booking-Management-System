namespace StayFlow.Application.Exceptions;

public sealed class RoomNumberAlreadyExistsException()
    : Exception("A room with the same number already exists in this hotel.");
