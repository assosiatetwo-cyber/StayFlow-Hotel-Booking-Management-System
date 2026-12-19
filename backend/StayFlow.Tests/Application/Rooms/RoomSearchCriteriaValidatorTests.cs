using FluentValidation;
using StayFlow.Application.Rooms;

namespace StayFlow.Tests.Application.Rooms;

public sealed class RoomSearchCriteriaValidatorTests
{
    private readonly RoomSearchCriteriaValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_RejectsAvailabilitySearchWithOnlyOneDate()
    {
        var criteria = CreateCriteria() with { CheckIn = new DateOnly(2027, 5, 1) };

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _validator.ValidateAndThrowAsync(criteria));

        Assert.Equal(nameof(RoomSearchCriteria.CheckIn), exception.Errors.Single().PropertyName);
    }

    [Fact]
    public async Task ValidateAsync_RejectsCheckoutBeforeCheckin()
    {
        var criteria = CreateCriteria() with
        {
            CheckIn = new DateOnly(2027, 5, 2),
            CheckOut = new DateOnly(2027, 5, 1)
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _validator.ValidateAndThrowAsync(criteria));

        Assert.Equal(nameof(RoomSearchCriteria.CheckOut), exception.Errors.Single().PropertyName);
    }

    [Fact]
    public async Task ValidateAsync_AcceptsCompleteAvailabilityWindow()
    {
        var criteria = CreateCriteria() with
        {
            CheckIn = new DateOnly(2027, 5, 1),
            CheckOut = new DateOnly(2027, 5, 2)
        };

        await _validator.ValidateAndThrowAsync(criteria);
    }

    private static RoomSearchCriteria CreateCriteria() =>
        new(
            HotelId: 1,
            Type: null,
            MinimumCapacity: null,
            MaximumCapacity: null,
            MinimumPrice: null,
            MaximumPrice: null,
            CheckIn: null,
            CheckOut: null,
            Page: 1,
            PageSize: 20,
            SortBy: RoomSortBy.RoomNumber,
            Descending: false);
}
