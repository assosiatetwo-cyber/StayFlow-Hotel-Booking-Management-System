using System.ComponentModel.DataAnnotations;
using StayFlow.Application.Bookings;
using StayFlow.Domain.Enums;

namespace StayFlow.API.Contracts.Bookings;

/// <summary>Filters and pagination options for booking history and management searches.</summary>
public sealed record BookingSearchRequest
{
    /// <summary>Optional guest ID filter. Customer history always uses the authenticated guest.</summary>
    [Range(1, int.MaxValue)]
    public int? GuestId { get; init; }

    /// <summary>Optional room ID filter.</summary>
    [Range(1, int.MaxValue)]
    public int? RoomId { get; init; }

    /// <summary>Optional booking status filter.</summary>
    [EnumDataType(typeof(BookingStatus))]
    public BookingStatus? Status { get; init; }

    /// <summary>Optional inclusive lower bound for the check-in date.</summary>
    public DateOnly? CheckInFrom { get; init; }

    /// <summary>Optional inclusive upper bound for the check-in date.</summary>
    public DateOnly? CheckInTo { get; init; }

    /// <summary>One-based result page.</summary>
    [Range(1, 1_000_000)]
    public int Page { get; init; } = 1;

    /// <summary>Number of results per page, from 1 to 100.</summary>
    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    /// <summary>Field used to sort results.</summary>
    [EnumDataType(typeof(BookingSortBy))]
    public BookingSortBy SortBy { get; init; } = BookingSortBy.CheckIn;

    /// <summary>Sort in descending order when true.</summary>
    public bool Descending { get; init; }

    public BookingSearchCriteria ToCriteria(int? guestIdOverride = null) =>
        new(
            guestIdOverride ?? GuestId,
            RoomId,
            Status,
            CheckInFrom,
            CheckInTo,
            Page,
            PageSize,
            SortBy,
            Descending);
}
