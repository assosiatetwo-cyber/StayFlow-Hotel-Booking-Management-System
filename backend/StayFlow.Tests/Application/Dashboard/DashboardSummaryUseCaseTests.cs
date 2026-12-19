using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Dashboard;

namespace StayFlow.Tests.Application.Dashboard;

public sealed class DashboardSummaryUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_UsesUtcDateAndMonthAndCalculatesOccupancy()
    {
        var repository = new InMemoryDashboardRepository(
            new DashboardMetrics(12, 3, 7, 1, 850m, []));
        var useCase = new DashboardSummaryUseCase(
            repository,
            new FixedTimeProvider(
                new DateTimeOffset(2027, 1, 1, 1, 0, 0, TimeSpan.FromHours(2))));

        var summary = await useCase.ExecuteAsync(CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 12, 31), summary.AsOfUtcDate);
        Assert.Equal(new DateOnly(2026, 12, 1), summary.RevenueMonth);
        Assert.Equal(new DateOnly(2026, 12, 31), repository.UtcToday);
        Assert.Equal(new DateOnly(2027, 1, 1), repository.NextUtcMonthStart);
        Assert.Equal(14.29m, summary.OccupancyRatePercent);
        Assert.Equal(850m, summary.ConfirmedBookingValueThisMonth);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsZeroOccupancyWhenThereAreNoActiveRooms()
    {
        var repository = new InMemoryDashboardRepository(
            new DashboardMetrics(0, 0, 0, 0, 0m, []));
        var useCase = new DashboardSummaryUseCase(
            repository,
            new FixedTimeProvider(
                new DateTimeOffset(2026, 12, 19, 12, 0, 0, TimeSpan.Zero)));

        var summary = await useCase.ExecuteAsync(CancellationToken.None);

        Assert.Equal(0m, summary.OccupancyRatePercent);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class InMemoryDashboardRepository(DashboardMetrics metrics)
        : IDashboardRepository
    {
        public DateOnly? UtcToday { get; private set; }

        public DateOnly? NextUtcMonthStart { get; private set; }

        public Task<DashboardMetrics> GetMetricsAsync(
            DateOnly utcToday,
            DateOnly utcMonthStart,
            DateOnly nextUtcMonthStart,
            CancellationToken cancellationToken)
        {
            UtcToday = utcToday;
            NextUtcMonthStart = nextUtcMonthStart;
            return Task.FromResult(metrics);
        }
    }
}
