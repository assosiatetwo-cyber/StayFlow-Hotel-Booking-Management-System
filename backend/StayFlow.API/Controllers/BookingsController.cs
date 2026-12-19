using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayFlow.API.Contracts.Catalog;
using StayFlow.API.Contracts.Bookings;
using StayFlow.Application.Authentication;
using StayFlow.Application.Bookings;
using StayFlow.Application.Common;
using StayFlow.Domain.Entities;

namespace StayFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/bookings")]
[Produces("application/json")]
public sealed class BookingsController(
    CreateBookingUseCase createBooking,
    GetBookingByIdUseCase getBookingById,
    BookingManagementUseCase bookingManagement) : ControllerBase
{
    /// <summary>Searches bookings across customers. Requires a Manager or Admin role.</summary>
    [HttpGet]
    [Authorize(Roles = UserRoles.Management)]
    [EndpointSummary("Search bookings")]
    [ProducesResponseType<PagedResponse<BookingResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResponse<BookingResponse>>> Search(
        [FromQuery] BookingSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await bookingManagement.SearchAsync(
            request.ToCriteria(),
            cancellationToken);

        return Ok(ToPagedResponse(result));
    }

    /// <summary>Gets the authenticated customer's booking history.</summary>
    [HttpGet("mine")]
    [Authorize(Roles = UserRoles.Customer)]
    [EndpointSummary("Get my bookings")]
    [ProducesResponseType<PagedResponse<BookingResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResponse<BookingResponse>>> GetMine(
        [FromQuery] BookingSearchRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await bookingManagement.SearchAsync(
            request.ToCriteria(userId),
            cancellationToken);

        return Ok(ToPagedResponse(result));
    }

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

        if (!TryGetCurrentUserId(out var userId))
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

    /// <summary>Confirms a pending booking. Requires a Manager or Admin role.</summary>
    [HttpPatch("{id:int}/confirm")]
    [Authorize(Roles = UserRoles.Management)]
    [EndpointSummary("Confirm a booking")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingResponse>> Confirm(
        int id,
        CancellationToken cancellationToken)
    {
        var booking = await bookingManagement.ConfirmAsync(id, cancellationToken);
        return booking is null
            ? NotFound()
            : Ok(BookingResponse.From(booking));
    }

    /// <summary>
    /// Cancels an owned booking, or any booking for a Manager or Admin.
    /// Customers must cancel before the UTC check-in date.
    /// </summary>
    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = UserRoles.Management + "," + UserRoles.Customer)]
    [EndpointSummary("Cancel a booking")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingResponse>> Cancel(
        int id,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var booking = await bookingManagement.CancelAsync(
            id,
            userId,
            CanManageBookings,
            cancellationToken);

        return booking is null
            ? NotFound()
            : Ok(BookingResponse.From(booking));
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
        if (!TryGetCurrentUserId(out var guestId))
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

    private bool CanManageBookings =>
        User.IsInRole(UserRoles.Admin) || User.IsInRole(UserRoles.Manager);

    private bool TryGetCurrentUserId(out int userId) =>
        int.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out userId);

    private static PagedResponse<BookingResponse> ToPagedResponse(
        PagedResult<Booking> result) =>
        new(
            result.Items.Select(BookingResponse.From).ToArray(),
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages);
}
