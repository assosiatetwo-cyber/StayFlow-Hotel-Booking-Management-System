using StayFlow.Domain.Enums;
using StayFlow.Domain.Exceptions;

namespace StayFlow.Domain.Entities;

public sealed class Room
{
    private const int RoomNumberMaxLength = 20;

    private Room()
    {
    }

    public Room(
        Guid hotelId,
        string roomNumber,
        RoomType type,
        int capacity,
        decimal pricePerNight)
    {
        if (hotelId == Guid.Empty)
        {
            throw new DomainException("A room must belong to a hotel.");
        }

        Id = Guid.NewGuid();
        HotelId = hotelId;
        UpdateDetails(roomNumber, type, capacity, pricePerNight);
    }

    public Guid Id { get; private set; }

    public Guid HotelId { get; private set; }

    public string RoomNumber { get; private set; } = string.Empty;

    public RoomType Type { get; private set; }

    public int Capacity { get; private set; }

    public decimal PricePerNight { get; private set; }

    public bool IsActive { get; private set; } = true;

    public void UpdateDetails(
        string roomNumber,
        RoomType type,
        int capacity,
        decimal pricePerNight)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException("Room type is invalid.");
        }

        if (capacity <= 0)
        {
            throw new DomainException("Room capacity must be greater than zero.");
        }

        ValidatePrice(pricePerNight);
        RoomNumber = ValidateRoomNumber(roomNumber);
        Type = type;
        Capacity = capacity;
        PricePerNight = pricePerNight;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static string ValidateRoomNumber(string roomNumber)
    {
        if (string.IsNullOrWhiteSpace(roomNumber))
        {
            throw new DomainException("Room number is required.");
        }

        var trimmedRoomNumber = roomNumber.Trim();
        if (trimmedRoomNumber.Length > RoomNumberMaxLength)
        {
            throw new DomainException($"Room number cannot exceed {RoomNumberMaxLength} characters.");
        }

        return trimmedRoomNumber;
    }

    private static void ValidatePrice(decimal pricePerNight)
    {
        if (pricePerNight <= 0)
        {
            throw new DomainException("Room price per night must be greater than zero.");
        }
    }
}
