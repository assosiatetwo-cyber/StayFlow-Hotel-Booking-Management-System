using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayFlow.API.Authentication;
using StayFlow.API.Contracts.Authentication;
using StayFlow.Application.Authentication;

namespace StayFlow.API.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthenticationController(
    IAccountService accountService,
    AccessTokenService accessTokenService) : ControllerBase
{
    /// <summary>Creates a customer account and returns an access token.</summary>
    [HttpPost("register")]
    [EndpointSummary("Register a customer")]
    [ProducesResponseType<AuthenticationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthenticationResponse>> Register(
        RegisterCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await accountService.RegisterCustomerAsync(
            new RegisterCustomerCommand(
                request.Email,
                request.DisplayName,
                request.Password),
            cancellationToken);

        if (result.EmailAlreadyRegistered)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Email already registered",
                Detail = "An account already exists for this email address."
            });
        }

        if (result.User is null)
        {
            var errors = result.Errors.ToDictionary(
                entry => entry.Key,
                entry => entry.Value,
                StringComparer.OrdinalIgnoreCase);
            return BadRequest(new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Registration validation failed."
            });
        }

        var response = accessTokenService.CreateToken(result.User);
        return CreatedAtAction(
            nameof(GetCurrentUser),
            routeValues: null,
            value: response);
    }

    /// <summary>Authenticates an account and returns a bearer access token.</summary>
    [HttpPost("login")]
    [EndpointSummary("Log in")]
    [ProducesResponseType<AuthenticationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthenticationResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await accountService.AuthenticateAsync(
            new LoginCommand(request.Email, request.Password),
            cancellationToken);

        if (user is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid credentials",
                Detail = "The email or password is incorrect, or the account is temporarily locked."
            });
        }

        return Ok(accessTokenService.CreateToken(user));
    }

    /// <summary>Returns the account represented by the current bearer token.</summary>
    [Authorize]
    [HttpGet("me", Name = nameof(GetCurrentUser))]
    [EndpointSummary("Get the current account")]
    [ProducesResponseType<CurrentUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public ActionResult<CurrentUserResponse> GetCurrentUser()
    {
        var userIdValue = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var email = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
        var displayName = User.FindFirst("name")?.Value;
        if (!int.TryParse(userIdValue, out var userId) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(displayName))
        {
            return Unauthorized();
        }

        var roles = User.FindAll("role")
            .Select(claim => claim.Value)
            .ToArray();

        return Ok(new CurrentUserResponse(userId, email, displayName, roles));
    }
}
