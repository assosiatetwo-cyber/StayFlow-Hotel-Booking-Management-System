using System.ComponentModel.DataAnnotations;
using StayFlow.Application.Hotels;

namespace StayFlow.API.Contracts.Hotels;

/// <summary>Filters and pagination options for hotel search.</summary>
public sealed record HotelSearchRequest
{
    /// <summary>Case-insensitive match against hotel name, location, or description.</summary>
    [StringLength(200)]
    public string? Search { get; init; }

    /// <summary>Optional case-insensitive location filter.</summary>
    [StringLength(300)]
    public string? Location { get; init; }

    /// <summary>One-based result page.</summary>
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    /// <summary>Number of results per page, from 1 to 100.</summary>
    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    /// <summary>Field used to sort results.</summary>
    [EnumDataType(typeof(HotelSortBy))]
    public HotelSortBy SortBy { get; init; } = HotelSortBy.Name;

    /// <summary>Sort in descending order when true.</summary>
    public bool Descending { get; init; }
}
