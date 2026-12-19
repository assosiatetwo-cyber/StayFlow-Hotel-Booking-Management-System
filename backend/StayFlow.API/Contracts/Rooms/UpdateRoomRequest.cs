using System.ComponentModel.DataAnnotations;
using StayFlow.Domain.Enums;

namespace StayFlow.API.Contracts.Rooms;

/// <summary>Payload for replacing a room's details and active state.</summary>
public sealed record UpdateRoomRequest
{
    /// <summary>Room number, unique within its hotel.</summary>
    [Required, StringLength(20, MinimumLength = 1)]
    public required string RoomNumber { get; init; }

    /// <summary>Room category.</summary>
    [EnumDataType(typeof(RoomType))]
    public required RoomType Type { get; init; }

    /// <summary>Maximum number of guests.</summary>
    [Range(1, int.MaxValue)]
    public required int Capacity { get; init; }

    /// <summary>Nightly price in the property's configured currency.</summary>
    [Range(typeof(decimal), "0.01", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public required decimal PricePerNight { get; init; }

    /// <summary>Whether the room can be booked.</summary>
    public required bool IsActive { get; init; }
}
