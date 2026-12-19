using StayFlow.Domain.Entities;

namespace StayFlow.Application.Abstractions.Persistence;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(int roomId, CancellationToken cancellationToken);
}
