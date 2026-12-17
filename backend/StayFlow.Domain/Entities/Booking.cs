using StayFlow.Domain.Enums;
using StayFlow.Domain.Exceptions;

namespace StayFlow.Domain.Entities;

public sealed class Booking
{
    private Booking()
    {
    }

    public Booking(
        Guid roomId,
        Guid guestId,
        DateOnly checkIn,
        DateOnly checkOut,
        decimal pricePerNight)
    {
        if (roomId == Guid.Empty)
        {
            throw new DomainException("A booking must reference a room.");
        }

        if (guestId == Guid.Empty)
        {
            throw new DomainException("A booking must reference a guest.");
        }

        if (checkOut <= checkIn)
        {
            throw new DomainException("Check-out date must be after check-in date.");
        }

        if (pricePerNight <= 0)
        {
            throw new DomainException("Booking price per night must be greater than zero.");
        }

        Id = Guid.NewGuid();
        RoomId = roomId;
        GuestId = guestId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        PricePerNight = pricePerNight;
        Status = BookingStatus.Pending;
    }

    public Guid Id { get; private set; }

    public Guid RoomId { get; private set; }

    public Guid GuestId { get; private set; }

    public DateOnly CheckIn { get; private set; }

    public DateOnly CheckOut { get; private set; }

    public decimal PricePerNight { get; private set; }

    public int Nights => CheckOut.DayNumber - CheckIn.DayNumber;

    public decimal TotalPrice => PricePerNight * Nights;

    public BookingStatus Status { get; private set; }

    public void Confirm()
    {
        if (Status != BookingStatus.Pending)
        {
            throw new DomainException("Only a pending booking can be confirmed.");
        }

        Status = BookingStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
        {
            throw new DomainException("Booking is already cancelled.");
        }

        Status = BookingStatus.Cancelled;
    }
}
