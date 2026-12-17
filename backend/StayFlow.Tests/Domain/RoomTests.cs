using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;
using StayFlow.Domain.Exceptions;

namespace StayFlow.Tests.Domain;

public class RoomTests
{
    [Fact]
    public void Constructor_CreatesActiveRoomWithTrimmedNumber()
    {
        var room = new Room(Guid.NewGuid(), "  204 ", RoomType.Double, 2, 145.50m);

        Assert.Equal("204", room.RoomNumber);
        Assert.Equal(2, room.Capacity);
        Assert.Equal(145.50m, room.PricePerNight);
        Assert.True(room.IsActive);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveCapacity(int capacity)
    {
        Assert.Throws<DomainException>(
            () => new Room(Guid.NewGuid(), "204", RoomType.Double, capacity, 145.50m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositivePrice(decimal pricePerNight)
    {
        Assert.Throws<DomainException>(
            () => new Room(Guid.NewGuid(), "204", RoomType.Double, 2, pricePerNight));
    }

    [Fact]
    public void Constructor_RejectsMissingHotelId()
    {
        Assert.Throws<DomainException>(
            () => new Room(Guid.Empty, "204", RoomType.Double, 2, 145.50m));
    }

    [Fact]
    public void Deactivate_MakesRoomInactive()
    {
        var room = new Room(Guid.NewGuid(), "204", RoomType.Double, 2, 145.50m);

        room.Deactivate();

        Assert.False(room.IsActive);
    }
}
