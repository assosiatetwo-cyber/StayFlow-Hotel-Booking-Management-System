using StayFlow.Domain.Enums;

namespace StayFlow.Application.Rooms;

public enum RoomSortBy
{
    RoomNumber,
    Capacity,
    PricePerNight
}

public sealed record RoomSearchCriteria(
    int HotelId,
    RoomType? Type,
    int? MinimumCapacity,
    int? MaximumCapacity,
    decimal? MinimumPrice,
    decimal? MaximumPrice,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    int Page,
    int PageSize,
    RoomSortBy SortBy,
    bool Descending);
