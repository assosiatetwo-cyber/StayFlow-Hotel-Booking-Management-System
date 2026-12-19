using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;
using StayFlow.Domain.Exceptions;

namespace StayFlow.Tests.Domain;

public class BookingTests
{
    private static readonly DateOnly CheckIn = new(2026, 12, 20);
    private static readonly DateOnly CheckOut = new(2026, 12, 23);

    [Fact]
    public void Constructor_CalculatesNightsAndSnapshotsTotalPrice()
    {
        var booking = CreateBooking();

        Assert.Equal(3, booking.Nights);
        Assert.Equal(436.50m, booking.TotalPrice);
        Assert.Equal(BookingStatus.Pending, booking.Status);
    }

    [Fact]
    public void Constructor_RejectsCheckoutOnOrBeforeCheckin()
    {
        Assert.Throws<DomainException>(
            () => new Booking(1, 2, CheckIn, CheckIn, 145.50m));
    }

    [Fact]
    public void Constructor_RejectsMissingRoomId()
    {
        Assert.Throws<DomainException>(
            () => new Booking(0, 2, CheckIn, CheckOut, 145.50m));
    }

    [Fact]
    public void Constructor_RejectsMissingGuestId()
    {
        Assert.Throws<DomainException>(
            () => new Booking(1, 0, CheckIn, CheckOut, 145.50m));
    }

    [Fact]
    public void Confirm_ChangesPendingBookingToConfirmed()
    {
        var booking = CreateBooking();

        booking.Confirm();

        Assert.Equal(BookingStatus.Confirmed, booking.Status);
    }

    [Fact]
    public void Confirm_RejectsCancelledBooking()
    {
        var booking = CreateBooking();
        booking.Cancel();

        Assert.Throws<BookingStateException>(booking.Confirm);
    }

    [Fact]
    public void Confirm_RejectsAlreadyConfirmedBooking()
    {
        var booking = CreateBooking();
        booking.Confirm();

        Assert.Throws<BookingStateException>(booking.Confirm);
    }

    [Fact]
    public void Cancel_ChangesConfirmedBookingToCancelled()
    {
        var booking = CreateBooking();
        booking.Confirm();

        booking.Cancel();

        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    public void Cancel_RejectsAlreadyCancelledBooking()
    {
        var booking = CreateBooking();
        booking.Cancel();

        Assert.Throws<BookingStateException>(booking.Cancel);
    }

    private static Booking CreateBooking() =>
        new(1, 2, CheckIn, CheckOut, 145.50m);
}
