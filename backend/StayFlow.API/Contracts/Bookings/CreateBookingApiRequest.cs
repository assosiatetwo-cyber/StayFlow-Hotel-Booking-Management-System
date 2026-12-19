using System.ComponentModel.DataAnnotations;

namespace StayFlow.API.Contracts.Bookings;

/// <summary>Request payload for creating a room booking.</summary>
public sealed record CreateBookingApiRequest
{
    /// <summary>Identifier of the room to reserve.</summary>
    [Range(1, int.MaxValue)]
    public required int RoomId { get; init; }

    /// <summary>Identifier of the guest making the reservation.</summary>
    [Range(1, int.MaxValue)]
    public required int GuestId { get; init; }

    /// <summary>First night of the stay, in the hotel's local calendar.</summary>
    [Required]
    public required DateOnly CheckIn { get; init; }

    /// <summary>Checkout date; this date is not charged as a night.</summary>
    [Required]
    public required DateOnly CheckOut { get; init; }
}
