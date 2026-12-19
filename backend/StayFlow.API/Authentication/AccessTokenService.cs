using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StayFlow.Application.Authentication;
using StayFlow.API.Contracts.Authentication;

namespace StayFlow.API.Authentication;

public sealed class AccessTokenService(IOptions<JwtTokenOptions> options)
{
    public AuthenticationResponse CreateToken(AccountUser user)
    {
        var settings = options.Value;
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(settings.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("name", user.DisplayName)
        };
        claims.AddRange(user.Roles.Select(role => new Claim("role", role)));

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(settings.SigningKey));
        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);
        var serializedToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthenticationResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Roles,
            serializedToken,
            expiresAt);
    }
}
