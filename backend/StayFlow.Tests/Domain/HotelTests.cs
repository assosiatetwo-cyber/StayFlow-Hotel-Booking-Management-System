using StayFlow.Domain.Entities;
using StayFlow.Domain.Exceptions;

namespace StayFlow.Tests.Domain;

public class HotelTests
{
    [Fact]
    public void Constructor_TrimsRequiredDetailsAndNormalizesBlankDescription()
    {
        var hotel = new Hotel("  Seaside Hotel ", "  Sousse, Tunisia  ", "  ");

        Assert.Equal("Seaside Hotel", hotel.Name);
        Assert.Equal("Sousse, Tunisia", hotel.Location);
        Assert.Null(hotel.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_RejectsMissingName(string name)
    {
        Assert.Throws<DomainException>(() => new Hotel(name, "Sousse"));
    }

    [Fact]
    public void UpdateDetails_RejectsNameLongerThanMaximum()
    {
        var hotel = new Hotel("Seaside Hotel", "Sousse");
        var longName = new string('H', 201);

        Assert.Throws<DomainException>(() => hotel.UpdateDetails(longName, "Sousse"));
    }

    [Fact]
    public void DeactivateAndActivate_ToggleHotelAvailability()
    {
        var hotel = new Hotel("Seaside Hotel", "Sousse");

        hotel.Deactivate();
        Assert.False(hotel.IsActive);

        hotel.Activate();
        Assert.True(hotel.IsActive);
    }
}
