namespace StayFlow.Domain.Exceptions;

public sealed class BookingStateException(string message) : DomainException(message);
