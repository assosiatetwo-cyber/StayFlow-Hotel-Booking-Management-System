namespace StayFlow.Application.Authentication;

public interface IAccountService
{
    Task<RegisterCustomerResult> RegisterCustomerAsync(
        RegisterCustomerCommand command,
        CancellationToken cancellationToken);

    Task<AccountUser?> AuthenticateAsync(
        LoginCommand command,
        CancellationToken cancellationToken);
}

public sealed record RegisterCustomerCommand(
    string Email,
    string DisplayName,
    string Password);

public sealed record LoginCommand(string Email, string Password);

public sealed record AccountUser(
    int Id,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles);

public sealed record RegisterCustomerResult(
    AccountUser? User,
    bool EmailAlreadyRegistered,
    IReadOnlyDictionary<string, string[]> Errors);

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Customer = "Customer";
    public const string Management = Admin + "," + Manager;

    public static IReadOnlyList<string> All { get; } = [Admin, Manager, Customer];
}
