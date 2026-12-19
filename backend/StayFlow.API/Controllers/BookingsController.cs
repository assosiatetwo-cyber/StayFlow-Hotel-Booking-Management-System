using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayFlow.API.Contracts.Bookings;
using StayFlow.Application.Authentication;
using StayFlow.Application.Bookings;

namespace StayFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/bookings")]
[Produces("application/json")]
public sealed class BookingsController(
    CreateBookingUseCase createBooking,
    GetBookingByIdUseCase getBookingById) : ControllerBase
{
    /// <summary>Gets a booking by its identifier.</summary>
    [HttpGet("{id:int}", Name = "GetBookingById")]
    [EndpointSummary("Get a booking")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var booking = await getBookingById.ExecuteAsync(id, cancellationToken);
        if (booking is null)
        {
            return NotFound();
        }

        var userIdValue = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        if (booking.GuestId != userId &&
            !User.IsInRole(UserRoles.Admin) &&
            !User.IsInRole(UserRoles.Manager))
        {
            return NotFound();
        }

        return Ok(BookingResponse.From(booking));
    }

    /// <summary>Creates a booking if the room is available for the requested dates.</summary>
    [HttpPost]
    [Authorize(Roles = UserRoles.Customer)]
    [EndpointSummary("Create a booking")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BookingResponse>> Create(
        CreateBookingApiRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!int.TryParse(userIdValue, out var guestId))
        {
            return Unauthorized();
        }

        var booking = await createBooking.ExecuteAsync(
            new StayFlow.Application.Bookings.CreateBookingRequest(
                request.RoomId,
                guestId,
                request.CheckIn,
                request.CheckOut),
            cancellationToken);

        var response = BookingResponse.From(booking);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }
}
