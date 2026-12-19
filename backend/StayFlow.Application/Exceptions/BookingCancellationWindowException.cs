namespace StayFlow.Application.Exceptions;

public sealed class BookingCancellationWindowException()
    : Exception("Customers may cancel only before the UTC check-in date.");
