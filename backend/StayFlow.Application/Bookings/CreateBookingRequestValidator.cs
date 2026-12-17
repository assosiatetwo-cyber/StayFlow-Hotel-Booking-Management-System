using FluentValidation;

namespace StayFlow.Application.Bookings;

public sealed class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(request => request.RoomId)
            .NotEmpty();

        RuleFor(request => request.GuestId)
            .NotEmpty();

        RuleFor(request => request.CheckIn)
            .Must(checkIn => checkIn != default)
            .WithMessage("Check-in date is required.");

        RuleFor(request => request.CheckOut)
            .Must(checkOut => checkOut != default)
            .WithMessage("Check-out date is required.")
            .GreaterThan(request => request.CheckIn)
            .WithMessage("Check-out date must be after check-in date.");
    }
}
