using StayFlow.Application.Bookings;
using StayFlow.Application.Common;
using StayFlow.Domain.Entities;

namespace StayFlow.Application.Abstractions.Persistence;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int bookingId, CancellationToken cancellationToken);

    Task<PagedResult<Booking>> SearchAsync(
        BookingSearchCriteria criteria,
        CancellationToken cancellationToken);

    Task<Booking?> GetForUpdateAsync(int bookingId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Persists the booking only if no active reservation overlaps its room and stay dates.
    /// The implementation must enforce this atomically in the database.
    /// </summary>
    /// <returns>False when another active booking already occupies the room for any night.</returns>
    Task<bool> TryAddIfAvailableAsync(Booking booking, CancellationToken cancellationToken);
}
