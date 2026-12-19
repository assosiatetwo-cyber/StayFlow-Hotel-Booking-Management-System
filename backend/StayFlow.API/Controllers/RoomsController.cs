using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayFlow.API.Contracts.Catalog;
using StayFlow.API.Contracts.Rooms;
using StayFlow.Application.Authentication;
using StayFlow.Application.Rooms;

namespace StayFlow.API.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class RoomsController(RoomManagementUseCase roomManagement) : ControllerBase
{
    /// <summary>Searches rooms in a hotel, optionally filtering by dates and capacity.</summary>
    [HttpGet("hotels/{hotelId:int}/rooms")]
    [EndpointSummary("Search rooms in a hotel")]
    [ProducesResponseType<PagedResponse<RoomResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<RoomResponse>>> SearchByHotel(
        int hotelId,
        [FromQuery] RoomSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await roomManagement.SearchByHotelAsync(
            new RoomSearchCriteria(
                hotelId,
                request.Type,
                request.MinimumCapacity,
                request.MaximumCapacity,
                request.MinimumPrice,
                request.MaximumPrice,
                request.CheckIn,
                request.CheckOut,
                request.Page,
                request.PageSize,
                request.SortBy,
                request.Descending),
            CanManageProperties,
            cancellationToken);

        return Ok(new PagedResponse<RoomResponse>(
            result.Items.Select(RoomResponse.From).ToArray(),
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages));
    }

    /// <summary>Gets a room by its identifier.</summary>
    [HttpGet("rooms/{id:int}", Name = "GetRoomById")]
    [EndpointSummary("Get a room")]
    [ProducesResponseType<RoomResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var room = await roomManagement.GetByIdAsync(
            id,
            CanManageProperties,
            cancellationToken);

        return room is null
            ? NotFound()
            : Ok(RoomResponse.From(room));
    }

    /// <summary>Adds a room to an active hotel.</summary>
    [Authorize(Roles = UserRoles.Management)]
    [HttpPost("hotels/{hotelId:int}/rooms")]
    [EndpointSummary("Create a room")]
    [ProducesResponseType<RoomResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoomResponse>> Create(
        int hotelId,
        CreateRoomRequest request,
        CancellationToken cancellationToken)
    {
        var room = await roomManagement.CreateAsync(
            hotelId,
            request.RoomNumber,
            request.Type,
            request.Capacity,
            request.PricePerNight,
            cancellationToken);
        var response = RoomResponse.From(room);

        return CreatedAtAction(
            nameof(GetById),
            new { id = room.Id },
            response);
    }

    /// <summary>Updates a room's details and active state.</summary>
    [Authorize(Roles = UserRoles.Management)]
    [HttpPut("rooms/{id:int}")]
    [EndpointSummary("Update a room")]
    [ProducesResponseType<RoomResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoomResponse>> Update(
        int id,
        UpdateRoomRequest request,
        CancellationToken cancellationToken)
    {
        var room = await roomManagement.UpdateAsync(
            id,
            request.RoomNumber,
            request.Type,
            request.Capacity,
            request.PricePerNight,
            request.IsActive,
            cancellationToken);

        return room is null
            ? NotFound()
            : Ok(RoomResponse.From(room));
    }

    /// <summary>Deactivates a room without deleting its booking history.</summary>
    [Authorize(Roles = UserRoles.Management)]
    [HttpDelete("rooms/{id:int}")]
    [EndpointSummary("Deactivate a room")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
        int id,
        CancellationToken cancellationToken)
    {
        var deactivated = await roomManagement.DeactivateAsync(id, cancellationToken);
        return deactivated ? NoContent() : NotFound();
    }

    private bool CanManageProperties =>
        User.IsInRole(UserRoles.Admin) || User.IsInRole(UserRoles.Manager);
}
