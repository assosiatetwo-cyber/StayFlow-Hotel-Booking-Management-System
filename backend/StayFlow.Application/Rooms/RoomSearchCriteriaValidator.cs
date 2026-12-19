using FluentValidation;

namespace StayFlow.Application.Rooms;

public sealed class RoomSearchCriteriaValidator : AbstractValidator<RoomSearchCriteria>
{
    public RoomSearchCriteriaValidator()
    {
        RuleFor(criteria => criteria.Page)
            .GreaterThan(0);

        RuleFor(criteria => criteria.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(criteria => criteria.MinimumCapacity)
            .GreaterThan(0)
            .When(criteria => criteria.MinimumCapacity.HasValue);

        RuleFor(criteria => criteria.MaximumCapacity)
            .GreaterThan(0)
            .When(criteria => criteria.MaximumCapacity.HasValue);

        RuleFor(criteria => criteria)
            .Must(criteria =>
                !criteria.MinimumCapacity.HasValue ||
                !criteria.MaximumCapacity.HasValue ||
                criteria.MaximumCapacity >= criteria.MinimumCapacity)
            .WithName(nameof(RoomSearchCriteria.MaximumCapacity))
            .WithMessage("Maximum capacity must be greater than or equal to minimum capacity.");

        RuleFor(criteria => criteria.MinimumPrice)
            .GreaterThanOrEqualTo(0)
            .When(criteria => criteria.MinimumPrice.HasValue);

        RuleFor(criteria => criteria.MaximumPrice)
            .GreaterThanOrEqualTo(0)
            .When(criteria => criteria.MaximumPrice.HasValue);

        RuleFor(criteria => criteria)
            .Must(criteria =>
                !criteria.MinimumPrice.HasValue ||
                !criteria.MaximumPrice.HasValue ||
                criteria.MaximumPrice >= criteria.MinimumPrice)
            .WithName(nameof(RoomSearchCriteria.MaximumPrice))
            .WithMessage("Maximum price must be greater than or equal to minimum price.");

        RuleFor(criteria => criteria)
            .Must(criteria => criteria.CheckIn.HasValue == criteria.CheckOut.HasValue)
            .WithName(nameof(RoomSearchCriteria.CheckIn))
            .WithMessage("Provide both check-in and check-out dates to filter availability.");

        RuleFor(criteria => criteria)
            .Must(criteria =>
                !criteria.CheckIn.HasValue ||
                !criteria.CheckOut.HasValue ||
                criteria.CheckOut > criteria.CheckIn)
            .WithName(nameof(RoomSearchCriteria.CheckOut))
            .WithMessage("Check-out must be after check-in.");
    }
}
