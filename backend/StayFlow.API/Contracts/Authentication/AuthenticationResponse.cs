namespace StayFlow.API.Contracts.Authentication;

/// <summary>Account details and the bearer token used for authenticated API requests.</summary>
public sealed record AuthenticationResponse(
    int UserId,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles,
    string AccessToken,
    DateTimeOffset ExpiresAtUtc);
