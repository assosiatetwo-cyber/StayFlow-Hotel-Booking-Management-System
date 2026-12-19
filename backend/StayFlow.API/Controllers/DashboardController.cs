using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayFlow.API.Contracts.Dashboard;
using StayFlow.Application.Authentication;
using StayFlow.Application.Dashboard;

namespace StayFlow.API.Controllers;

[ApiController]
[Authorize(Roles = UserRoles.Management)]
[Route("api/dashboard")]
[Produces("application/json")]
public sealed class DashboardController(DashboardSummaryUseCase dashboardSummary) : ControllerBase
{
    /// <summary>Gets hotel inventory, occupancy, booking value, and recent bookings.</summary>
    [HttpGet("summary")]
    [EndpointSummary("Get dashboard summary")]
    [ProducesResponseType<DashboardSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummary(
        CancellationToken cancellationToken)
    {
        var summary = await dashboardSummary.ExecuteAsync(cancellationToken);
        var response = new DashboardSummaryResponse(
            summary.AsOfUtcDate,
            summary.RevenueMonth,
            summary.TotalBookings,
            summary.ActiveHotels,
            summary.ActiveRooms,
            summary.OccupiedRoomsToday,
            summary.OccupancyRatePercent,
            summary.ConfirmedBookingValueThisMonth,
            summary.RecentBookings.Select(RecentBookingResponse.From).ToArray());

        return Ok(response);
    }
}
