using System.ComponentModel.DataAnnotations;
using StayFlow.Application.Rooms;
using StayFlow.Domain.Enums;

namespace StayFlow.API.Contracts.Rooms;

/// <summary>Filters and pagination options for a hotel's rooms.</summary>
public sealed record RoomSearchRequest
{
    /// <summary>Optional room category filter.</summary>
    [EnumDataType(typeof(RoomType))]
    public RoomType? Type { get; init; }

    /// <summary>Optional minimum guest capacity.</summary>
    [Range(1, int.MaxValue)]
    public int? MinimumCapacity { get; init; }

    /// <summary>Optional maximum guest capacity.</summary>
    [Range(1, int.MaxValue)]
    public int? MaximumCapacity { get; init; }

    /// <summary>Optional minimum nightly price.</summary>
    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? MinimumPrice { get; init; }

    /// <summary>Optional maximum nightly price.</summary>
    [Range(typeof(decimal), "0", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? MaximumPrice { get; init; }

    /// <summary>First date of an optional availability window.</summary>
    public DateOnly? CheckIn { get; init; }

    /// <summary>Checkout date of an optional availability window.</summary>
    public DateOnly? CheckOut { get; init; }

    /// <summary>One-based result page.</summary>
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    /// <summary>Number of results per page, from 1 to 100.</summary>
    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    /// <summary>Field used to sort results.</summary>
    [EnumDataType(typeof(RoomSortBy))]
    public RoomSortBy SortBy { get; init; } = RoomSortBy.RoomNumber;

    /// <summary>Sort in descending order when true.</summary>
    public bool Descending { get; init; }
}
