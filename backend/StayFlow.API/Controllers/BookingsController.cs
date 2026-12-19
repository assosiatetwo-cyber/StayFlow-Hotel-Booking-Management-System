using Microsoft.AspNetCore.Mvc;
using StayFlow.API.Contracts.Bookings;
using StayFlow.Application.Bookings;

namespace StayFlow.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Produces("application/json")]
public sealed class BookingsController(
    CreateBookingUseCase createBooking,
    GetBookingByIdUseCase getBookingById) : ControllerBase
{
    /// <summary>Gets a booking by its identifier.</summary>
    [HttpGet("{id:int}", Name = nameof(GetById))]
    [EndpointSummary("Get a booking")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var booking = await getBookingById.ExecuteAsync(id, cancellationToken);
        return booking is null
            ? NotFound()
            : Ok(BookingResponse.From(booking));
    }

    /// <summary>Creates a booking if the room is available for the requested dates.</summary>
    [HttpPost]
    [EndpointSummary("Create a booking")]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingResponse>> Create(
        CreateBookingApiRequest request,
        CancellationToken cancellationToken)
    {
        var booking = await createBooking.ExecuteAsync(
            new StayFlow.Application.Bookings.CreateBookingRequest(
                request.RoomId,
                request.GuestId,
                request.CheckIn,
                request.CheckOut),
            cancellationToken);

        var response = BookingResponse.From(booking);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }
}
