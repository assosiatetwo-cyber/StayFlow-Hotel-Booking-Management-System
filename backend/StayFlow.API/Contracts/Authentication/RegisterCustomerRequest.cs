using System.ComponentModel.DataAnnotations;

namespace StayFlow.API.Contracts.Authentication;

/// <summary>Payload for creating a customer account.</summary>
public sealed record RegisterCustomerRequest
{
    /// <summary>Email address used to sign in.</summary>
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    /// <summary>Name displayed for the customer.</summary>
    [Required, StringLength(150, MinimumLength = 2)]
    [RegularExpression(@".*\S.*", ErrorMessage = "Display name must contain a non-whitespace character.")]
    public required string DisplayName { get; init; }

    /// <summary>Password for the new account.</summary>
    [Required, StringLength(128, MinimumLength = 12)]
    public required string Password { get; init; }
}
