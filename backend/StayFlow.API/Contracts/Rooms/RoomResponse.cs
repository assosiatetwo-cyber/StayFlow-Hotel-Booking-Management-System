using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;

namespace StayFlow.API.Contracts.Rooms;

/// <summary>Room details returned by the API.</summary>
public sealed record RoomResponse(
    int Id,
    int HotelId,
    string RoomNumber,
    RoomType Type,
    int Capacity,
    decimal PricePerNight,
    bool IsActive)
{
    public static RoomResponse From(Room room) =>
        new(
            room.Id,
            room.HotelId,
            room.RoomNumber,
            room.Type,
            room.Capacity,
            room.PricePerNight,
            room.IsActive);
}
