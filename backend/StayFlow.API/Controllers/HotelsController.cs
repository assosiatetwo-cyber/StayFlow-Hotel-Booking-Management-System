using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayFlow.API.Contracts.Catalog;
using StayFlow.API.Contracts.Hotels;
using StayFlow.Application.Authentication;
using StayFlow.Application.Hotels;

namespace StayFlow.API.Controllers;

[ApiController]
[Route("api/hotels")]
[Produces("application/json")]
public sealed class HotelsController(HotelManagementUseCase hotelManagement) : ControllerBase
{
    /// <summary>Searches active hotels with pagination and sorting.</summary>
    [HttpGet]
    [EndpointSummary("Search hotels")]
    [ProducesResponseType<PagedResponse<HotelResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<HotelResponse>>> Search(
        [FromQuery] HotelSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await hotelManagement.SearchAsync(
            new HotelSearchCriteria(
                request.Search,
                request.Location,
                request.Page,
                request.PageSize,
                request.SortBy,
                request.Descending),
            CanManageProperties,
            cancellationToken);

        return Ok(new PagedResponse<HotelResponse>(
            result.Items.Select(HotelResponse.From).ToArray(),
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages));
    }

    /// <summary>Gets a hotel by its identifier.</summary>
    [HttpGet("{id:int}", Name = "GetHotelById")]
    [EndpointSummary("Get a hotel")]
    [ProducesResponseType<HotelResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HotelResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var hotel = await hotelManagement.GetByIdAsync(
            id,
            CanManageProperties,
            cancellationToken);

        return hotel is null
            ? NotFound()
            : Ok(HotelResponse.From(hotel));
    }

    /// <summary>Creates a hotel.</summary>
    [Authorize(Roles = UserRoles.Management)]
    [HttpPost]
    [EndpointSummary("Create a hotel")]
    [ProducesResponseType<HotelResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<HotelResponse>> Create(
        CreateHotelRequest request,
        CancellationToken cancellationToken)
    {
        var hotel = await hotelManagement.CreateAsync(
            request.Name,
            request.Location,
            request.Description,
            cancellationToken);
        var response = HotelResponse.From(hotel);

        return CreatedAtAction(
            nameof(GetById),
            new { id = hotel.Id },
            response);
    }

    /// <summary>Updates hotel details and active state.</summary>
    [Authorize(Roles = UserRoles.Management)]
    [HttpPut("{id:int}")]
    [EndpointSummary("Update a hotel")]
    [ProducesResponseType<HotelResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HotelResponse>> Update(
        int id,
        UpdateHotelRequest request,
        CancellationToken cancellationToken)
    {
        var hotel = await hotelManagement.UpdateAsync(
            id,
            request.Name,
            request.Location,
            request.Description,
            request.IsActive,
            cancellationToken);

        return hotel is null
            ? NotFound()
            : Ok(HotelResponse.From(hotel));
    }

    /// <summary>Deactivates a hotel without deleting its rooms or bookings.</summary>
    [Authorize(Roles = UserRoles.Management)]
    [HttpDelete("{id:int}")]
    [EndpointSummary("Deactivate a hotel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
        int id,
        CancellationToken cancellationToken)
    {
        var deactivated = await hotelManagement.DeactivateAsync(id, cancellationToken);
        return deactivated ? NoContent() : NotFound();
    }

    private bool CanManageProperties =>
        User.IsInRole(UserRoles.Admin) || User.IsInRole(UserRoles.Manager);
}
