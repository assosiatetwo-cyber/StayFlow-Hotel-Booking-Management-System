using StayFlow.Domain.Entities;

namespace StayFlow.Application.Abstractions.Persistence;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(Guid roomId, CancellationToken cancellationToken);
}
