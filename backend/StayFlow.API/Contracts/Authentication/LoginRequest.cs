using System.ComponentModel.DataAnnotations;

namespace StayFlow.API.Contracts.Authentication;

/// <summary>Credentials used to obtain an access token.</summary>
public sealed record LoginRequest
{
    /// <summary>Email address associated with the account.</summary>
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    /// <summary>Account password.</summary>
    [Required, StringLength(128)]
    public required string Password { get; init; }
}
