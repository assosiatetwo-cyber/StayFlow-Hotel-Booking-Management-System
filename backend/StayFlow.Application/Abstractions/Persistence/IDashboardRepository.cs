using StayFlow.Application.Dashboard;

namespace StayFlow.Application.Abstractions.Persistence;

public interface IDashboardRepository
{
    Task<DashboardMetrics> GetMetricsAsync(
        DateOnly utcToday,
        DateOnly utcMonthStart,
        DateOnly nextUtcMonthStart,
        CancellationToken cancellationToken);
}
