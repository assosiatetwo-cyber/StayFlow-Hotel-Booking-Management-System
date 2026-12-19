using StayFlow.Application.Abstractions.Persistence;

namespace StayFlow.Application.Dashboard;

public sealed class DashboardSummaryUseCase(
    IDashboardRepository dashboardRepository,
    TimeProvider timeProvider)
{
    public async Task<DashboardSummary> ExecuteAsync(CancellationToken cancellationToken)
    {
        var utcToday = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var utcMonthStart = new DateOnly(utcToday.Year, utcToday.Month, 1);
        var nextUtcMonthStart = utcMonthStart.AddMonths(1);
        var metrics = await dashboardRepository.GetMetricsAsync(
            utcToday,
            utcMonthStart,
            nextUtcMonthStart,
            cancellationToken);

        var occupancyRatePercent = metrics.ActiveRooms == 0
            ? 0m
            : decimal.Round(
                metrics.OccupiedRoomsToday * 100m / metrics.ActiveRooms,
                2,
                MidpointRounding.AwayFromZero);

        return new DashboardSummary(
            utcToday,
            utcMonthStart,
            metrics.TotalBookings,
            metrics.ActiveHotels,
            metrics.ActiveRooms,
            metrics.OccupiedRoomsToday,
            occupancyRatePercent,
            metrics.ConfirmedBookingValueThisMonth,
            metrics.RecentBookings);
    }
}
