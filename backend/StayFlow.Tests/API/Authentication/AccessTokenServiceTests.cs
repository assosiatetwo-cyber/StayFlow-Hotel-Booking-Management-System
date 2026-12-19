using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StayFlow.API.Authentication;
using StayFlow.Application.Authentication;

namespace StayFlow.Tests.API.Authentication;

public sealed class AccessTokenServiceTests
{
    [Fact]
    public void CreateToken_IssuesSignedTokenWithAccountAndRoleClaims()
    {
        const string signingKey =
            "stayflow-test-signing-key-with-at-least-32-characters";
        const string issuer = "StayFlow.Tests";
        const string audience = "StayFlow.Tests.Client";
        var service = new AccessTokenService(Options.Create(new JwtTokenOptions
        {
            Issuer = issuer,
            Audience = audience,
            SigningKey = signingKey,
            AccessTokenMinutes = 30
        }));
        var user = new AccountUser(
            42,
            "guest@example.com",
            "Test Guest",
            [UserRoles.Customer]);

        var response = service.CreateToken(user);

        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = handler.ValidateToken(
            response.AccessToken,
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(signingKey)),
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                NameClaimType = "name",
                RoleClaimType = "role"
            },
            out var validatedToken);

        Assert.IsType<JwtSecurityToken>(validatedToken);
        Assert.Equal("42", principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value);
        Assert.Equal(
            "guest@example.com",
            principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value);
        Assert.Equal("Test Guest", principal.FindFirst("name")?.Value);
        Assert.Contains(
            UserRoles.Customer,
            principal.FindAll("role").Select(claim => claim.Value));
        Assert.Equal(42, response.UserId);
        Assert.True(response.ExpiresAtUtc > DateTimeOffset.UtcNow);
    }
}
