using StayFlow.Domain.Entities;

namespace StayFlow.API.Contracts.Hotels;

/// <summary>Hotel details returned by the API.</summary>
public sealed record HotelResponse(
    int Id,
    string Name,
    string Location,
    string? Description,
    bool IsActive)
{
    public static HotelResponse From(Hotel hotel) =>
        new(
            hotel.Id,
            hotel.Name,
            hotel.Location,
            hotel.Description,
            hotel.IsActive);
}
