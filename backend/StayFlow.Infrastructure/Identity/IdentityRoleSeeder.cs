using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StayFlow.Application.Authentication;

namespace StayFlow.Infrastructure.Identity;

public static class IdentityRoleSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<int>>>();

        foreach (var roleName in UserRoles.All)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole<int>(roleName));
            if (!result.Succeeded)
            {
                var errorCodes = string.Join(", ", result.Errors.Select(error => error.Code));
                throw new InvalidOperationException(
                    $"Could not create the required '{roleName}' role. Identity error codes: {errorCodes}.");
            }
        }
    }
}
