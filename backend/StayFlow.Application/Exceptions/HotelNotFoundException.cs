namespace StayFlow.Application.Exceptions;

public sealed class HotelNotFoundException(int hotelId)
    : Exception($"Hotel '{hotelId}' was not found.")
{
    public int HotelId { get; } = hotelId;
}
