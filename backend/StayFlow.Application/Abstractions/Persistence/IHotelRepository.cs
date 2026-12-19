using StayFlow.Application.Common;
using StayFlow.Application.Hotels;
using StayFlow.Domain.Entities;

namespace StayFlow.Application.Abstractions.Persistence;

public interface IHotelRepository
{
    Task<PagedResult<Hotel>> SearchAsync(
        HotelSearchCriteria criteria,
        bool includeInactive,
        CancellationToken cancellationToken);

    Task<Hotel?> GetByIdAsync(
        int hotelId,
        bool includeInactive,
        CancellationToken cancellationToken);

    Task<Hotel?> GetForUpdateAsync(int hotelId, CancellationToken cancellationToken);

    Task AddAsync(Hotel hotel, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
