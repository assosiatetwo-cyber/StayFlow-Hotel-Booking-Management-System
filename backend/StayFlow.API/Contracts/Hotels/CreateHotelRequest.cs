using System.ComponentModel.DataAnnotations;

namespace StayFlow.API.Contracts.Hotels;

/// <summary>Payload for creating a hotel.</summary>
public sealed record CreateHotelRequest
{
    /// <summary>Hotel's display name.</summary>
    [Required, StringLength(200, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>Hotel's city or address.</summary>
    [Required, StringLength(300, MinimumLength = 1)]
    public required string Location { get; init; }

    /// <summary>Optional hotel description.</summary>
    [StringLength(2000)]
    public string? Description { get; init; }
}
