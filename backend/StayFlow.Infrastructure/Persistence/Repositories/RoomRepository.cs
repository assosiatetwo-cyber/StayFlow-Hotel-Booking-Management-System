using Microsoft.EntityFrameworkCore;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Domain.Entities;

namespace StayFlow.Infrastructure.Persistence.Repositories;

public sealed class RoomRepository(StayFlowDbContext dbContext) : IRoomRepository
{
    public Task<Room?> GetByIdAsync(Guid roomId, CancellationToken cancellationToken) =>
        dbContext.Rooms
            .AsNoTracking()
            .SingleOrDefaultAsync(room => room.Id == roomId, cancellationToken);
}
