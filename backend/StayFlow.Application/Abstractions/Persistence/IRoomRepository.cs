using StayFlow.Application.Common;
using StayFlow.Application.Rooms;
using StayFlow.Domain.Entities;

namespace StayFlow.Application.Abstractions.Persistence;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(int roomId, CancellationToken cancellationToken);

    Task<PagedResult<Room>> SearchByHotelAsync(
        RoomSearchCriteria criteria,
        bool includeInactive,
        CancellationToken cancellationToken);

    Task<Room?> GetForManagementAsync(int roomId, CancellationToken cancellationToken);

    Task<bool> HotelExistsAsync(
        int hotelId,
        bool includeInactive,
        CancellationToken cancellationToken);

    Task<bool> RoomNumberExistsAsync(
        int hotelId,
        string roomNumber,
        int? exceptRoomId,
        CancellationToken cancellationToken);

    Task AddAsync(Room room, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
