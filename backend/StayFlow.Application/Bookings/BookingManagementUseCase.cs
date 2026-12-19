using FluentValidation;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Common;
using StayFlow.Application.Exceptions;
using StayFlow.Domain.Entities;

namespace StayFlow.Application.Bookings;

public sealed class BookingManagementUseCase(
    IBookingRepository bookingRepository,
    IValidator<BookingSearchCriteria> searchCriteriaValidator,
    TimeProvider timeProvider)
{
    public async Task<PagedResult<Booking>> SearchAsync(
        BookingSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        await searchCriteriaValidator.ValidateAndThrowAsync(criteria, cancellationToken);
        return await bookingRepository.SearchAsync(criteria, cancellationToken);
    }

    public async Task<Booking?> ConfirmAsync(
        int bookingId,
        CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetForUpdateAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return null;
        }

        booking.Confirm();
        await bookingRepository.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task<Booking?> CancelAsync(
        int bookingId,
        int requestingUserId,
        bool canCancelAnyBooking,
        CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetForUpdateAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return null;
        }

        if (!canCancelAnyBooking && booking.GuestId != requestingUserId)
        {
            return null;
        }

        if (!canCancelAnyBooking)
        {
            var utcToday = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
            if (booking.CheckIn <= utcToday)
            {
                throw new BookingCancellationWindowException();
            }
        }

        booking.Cancel();
        await bookingRepository.SaveChangesAsync(cancellationToken);
        return booking;
    }
}
