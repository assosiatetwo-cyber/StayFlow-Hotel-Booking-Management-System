using StayFlow.Domain.Enums;

namespace StayFlow.Application.Bookings;

public enum BookingSortBy
{
    CheckIn,
    CheckOut,
    Status
}

public sealed record BookingSearchCriteria(
    int? GuestId,
    int? RoomId,
    BookingStatus? Status,
    DateOnly? CheckInFrom,
    DateOnly? CheckInTo,
    int Page,
    int PageSize,
    BookingSortBy SortBy,
    bool Descending);
