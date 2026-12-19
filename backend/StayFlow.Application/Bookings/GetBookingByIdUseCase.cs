using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Domain.Entities;

namespace StayFlow.Application.Bookings;

public sealed class GetBookingByIdUseCase(IBookingRepository bookingRepository)
{
    public Task<Booking?> ExecuteAsync(
        int bookingId,
        CancellationToken cancellationToken = default) =>
        bookingRepository.GetByIdAsync(bookingId, cancellationToken);
}
