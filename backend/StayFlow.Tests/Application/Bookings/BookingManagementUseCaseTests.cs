using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Bookings;
using StayFlow.Application.Common;
using StayFlow.Application.Exceptions;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;
using StayFlow.Domain.Exceptions;

namespace StayFlow.Tests.Application.Bookings;

public sealed class BookingManagementUseCaseTests
{
    private const int BookingId = 15;
    private const int GuestId = 42;
    private static readonly DateOnly CheckIn = new(2027, 1, 10);

    [Fact]
    public async Task CancelAsync_AllowsCustomerToCancelBeforeUtcCheckInDate()
    {
        var booking = CreateBooking();
        var useCase = CreateUseCase(
            booking,
            new DateTimeOffset(2027, 1, 10, 1, 0, 0, TimeSpan.FromHours(2)));

        var result = await useCase.CancelAsync(BookingId, GuestId, false, CancellationToken.None);

        Assert.Same(booking, result);
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    public async Task CancelAsync_RejectsCustomerCancellationOnUtcCheckInDate()
    {
        var booking = CreateBooking();
        var useCase = CreateUseCase(
            booking,
            new DateTimeOffset(2027, 1, 10, 0, 0, 0, TimeSpan.Zero));

        await Assert.ThrowsAsync<BookingCancellationWindowException>(
            () => useCase.CancelAsync(BookingId, GuestId, false, CancellationToken.None));

        Assert.Equal(BookingStatus.Pending, booking.Status);
    }

    [Fact]
    public async Task CancelAsync_HidesAnotherCustomersBooking()
    {
        var booking = CreateBooking();
        var useCase = CreateUseCase(
            booking,
            new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));

        var result = await useCase.CancelAsync(BookingId, GuestId + 1, false, CancellationToken.None);

        Assert.Null(result);
        Assert.Equal(BookingStatus.Pending, booking.Status);
    }

    [Fact]
    public async Task CancelAsync_AllowsManagerToCancelAfterCheckInDate()
    {
        var booking = CreateBooking();
        var useCase = CreateUseCase(
            booking,
            new DateTimeOffset(2027, 1, 10, 0, 0, 0, TimeSpan.Zero));

        await useCase.CancelAsync(BookingId, GuestId + 1, true, CancellationToken.None);

        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    public async Task ConfirmAsync_RejectsBookingThatIsNoLongerPending()
    {
        var booking = CreateBooking();
        booking.Confirm();
        var useCase = CreateUseCase(
            booking,
            new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));

        await Assert.ThrowsAsync<BookingStateException>(
            () => useCase.ConfirmAsync(BookingId, CancellationToken.None));
    }

    private static BookingManagementUseCase CreateUseCase(
        Booking booking,
        DateTimeOffset now) =>
        new(
            new InMemoryBookingRepository(booking),
            new BookingSearchCriteriaValidator(),
            new FixedTimeProvider(now));

    private static Booking CreateBooking() =>
        new(1, GuestId, CheckIn, CheckIn.AddDays(2), 150m);

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class InMemoryBookingRepository(Booking booking) : IBookingRepository
    {
        public Task<Booking?> GetByIdAsync(
            int bookingId,
            CancellationToken cancellationToken) =>
            Task.FromResult<Booking?>(bookingId == BookingId ? booking : null);

        public Task<PagedResult<Booking>> SearchAsync(
            BookingSearchCriteria criteria,
            CancellationToken cancellationToken) =>
            Task.FromResult(new PagedResult<Booking>([], criteria.Page, criteria.PageSize, 0));

        public Task<Booking?> GetForUpdateAsync(
            int bookingId,
            CancellationToken cancellationToken) =>
            Task.FromResult<Booking?>(bookingId == BookingId ? booking : null);

        public Task SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<bool> TryAddIfAvailableAsync(
            Booking newBooking,
            CancellationToken cancellationToken) =>
            Task.FromResult(false);
    }
}
