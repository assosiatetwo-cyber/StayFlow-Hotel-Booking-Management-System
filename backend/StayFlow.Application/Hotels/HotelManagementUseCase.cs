using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Common;
using StayFlow.Domain.Entities;

namespace StayFlow.Application.Hotels;

public sealed class HotelManagementUseCase(IHotelRepository hotelRepository)
{
    public Task<PagedResult<Hotel>> SearchAsync(
        HotelSearchCriteria criteria,
        bool includeInactive,
        CancellationToken cancellationToken) =>
        hotelRepository.SearchAsync(criteria, includeInactive, cancellationToken);

    public Task<Hotel?> GetByIdAsync(
        int hotelId,
        bool includeInactive,
        CancellationToken cancellationToken) =>
        hotelRepository.GetByIdAsync(hotelId, includeInactive, cancellationToken);

    public async Task<Hotel> CreateAsync(
        string name,
        string location,
        string? description,
        CancellationToken cancellationToken)
    {
        var hotel = new Hotel(name, location, description);
        await hotelRepository.AddAsync(hotel, cancellationToken);
        return hotel;
    }

    public async Task<Hotel?> UpdateAsync(
        int hotelId,
        string name,
        string location,
        string? description,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var hotel = await hotelRepository.GetForUpdateAsync(hotelId, cancellationToken);
        if (hotel is null)
        {
            return null;
        }

        hotel.UpdateDetails(name, location, description);
        if (isActive)
        {
            hotel.Activate();
        }
        else
        {
            hotel.Deactivate();
        }

        await hotelRepository.SaveChangesAsync(cancellationToken);
        return hotel;
    }

    public async Task<bool> DeactivateAsync(
        int hotelId,
        CancellationToken cancellationToken)
    {
        var hotel = await hotelRepository.GetForUpdateAsync(hotelId, cancellationToken);
        if (hotel is null)
        {
            return false;
        }

        hotel.Deactivate();
        await hotelRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
