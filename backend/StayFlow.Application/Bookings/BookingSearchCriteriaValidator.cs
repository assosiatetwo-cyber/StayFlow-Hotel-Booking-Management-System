using FluentValidation;

namespace StayFlow.Application.Bookings;

public sealed class BookingSearchCriteriaValidator : AbstractValidator<BookingSearchCriteria>
{
    public BookingSearchCriteriaValidator()
    {
        RuleFor(criteria => criteria.Page)
            .InclusiveBetween(1, 1_000_000);

        RuleFor(criteria => criteria.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(criteria => criteria.GuestId)
            .GreaterThan(0)
            .When(criteria => criteria.GuestId.HasValue);

        RuleFor(criteria => criteria.RoomId)
            .GreaterThan(0)
            .When(criteria => criteria.RoomId.HasValue);

        RuleFor(criteria => criteria.Status)
            .IsInEnum()
            .When(criteria => criteria.Status.HasValue);

        RuleFor(criteria => criteria.SortBy)
            .IsInEnum();

        RuleFor(criteria => criteria)
            .Must(criteria =>
                !criteria.CheckInFrom.HasValue ||
                !criteria.CheckInTo.HasValue ||
                criteria.CheckInFrom.Value <= criteria.CheckInTo.Value)
            .WithName(nameof(BookingSearchCriteria.CheckInTo))
            .WithMessage("Check-in end date must be on or after the start date.");
    }
}
