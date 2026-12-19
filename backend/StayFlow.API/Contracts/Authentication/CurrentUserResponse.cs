namespace StayFlow.API.Contracts.Authentication;

/// <summary>Identity and roles represented by the current access token.</summary>
public sealed record CurrentUserResponse(
    int UserId,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles);
