using Microsoft.AspNetCore.Identity;
using StayFlow.Application.Authentication;

namespace StayFlow.Infrastructure.Identity;

public sealed class IdentityAccountService(
    UserManager<StayFlowUser> userManager,
    SignInManager<StayFlowUser> signInManager) : IAccountService
{
    public async Task<RegisterCustomerResult> RegisterCustomerAsync(
        RegisterCustomerCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new StayFlowUser
        {
            DisplayName = command.DisplayName.Trim(),
            Email = command.Email.Trim(),
            UserName = command.Email.Trim(),
            LockoutEnabled = true
        };

        var createResult = await userManager.CreateAsync(user, command.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.ToArray();
            return new RegisterCustomerResult(
                null,
                errors.Any(error =>
                    error.Code is "DuplicateEmail" or "DuplicateUserName"),
                GroupErrors(errors));
        }

        var roleResult = await userManager.AddToRoleAsync(user, UserRoles.Customer);
        if (!roleResult.Succeeded)
        {
            var cleanupResult = await userManager.DeleteAsync(user);
            if (!cleanupResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "The customer role could not be assigned and the new account could not be removed.");
            }

            return new RegisterCustomerResult(
                null,
                false,
                GroupErrors(roleResult.Errors));
        }

        return new RegisterCustomerResult(
            await ToAccountUserAsync(user),
            false,
            new Dictionary<string, string[]>());
    }

    public async Task<AccountUser?> AuthenticateAsync(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await userManager.FindByEmailAsync(command.Email);
        if (user is null)
        {
            return null;
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            user,
            command.Password,
            lockoutOnFailure: true);
        if (!signInResult.Succeeded)
        {
            return null;
        }

        return await ToAccountUserAsync(user);
    }

    private async Task<AccountUser> ToAccountUserAsync(StayFlowUser user)
    {
        var email = user.Email ?? throw new InvalidOperationException(
            "The authenticated account does not have an email address.");
        var roles = await userManager.GetRolesAsync(user);

        return new AccountUser(
            user.Id,
            email,
            user.DisplayName,
            roles.ToArray());
    }

    private static IReadOnlyDictionary<string, string[]> GroupErrors(
        IEnumerable<IdentityError> errors) =>
        errors
            .GroupBy(error => GetErrorField(error.Code))
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Description).ToArray());

    private static string GetErrorField(string code)
    {
        if (code.StartsWith("Password", StringComparison.OrdinalIgnoreCase))
        {
            return "password";
        }

        if (code.StartsWith("Email", StringComparison.OrdinalIgnoreCase) ||
            code.StartsWith("UserName", StringComparison.OrdinalIgnoreCase) ||
            code.StartsWith("Duplicate", StringComparison.OrdinalIgnoreCase))
        {
            return "email";
        }

        return "registration";
    }
}
