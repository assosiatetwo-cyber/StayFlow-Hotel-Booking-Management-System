using Microsoft.EntityFrameworkCore;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Common;
using StayFlow.Application.Hotels;
using StayFlow.Domain.Entities;

namespace StayFlow.Infrastructure.Persistence.Repositories;

public sealed class HotelRepository(StayFlowDbContext dbContext) : IHotelRepository
{
    public async Task<PagedResult<Hotel>> SearchAsync(
        HotelSearchCriteria criteria,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Hotels.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(hotel => hotel.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var search = $"%{criteria.Search.Trim()}%";
            query = query.Where(hotel =>
                EF.Functions.ILike(hotel.Name, search) ||
                EF.Functions.ILike(hotel.Location, search) ||
                (hotel.Description != null && EF.Functions.ILike(hotel.Description, search)));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Location))
        {
            var location = $"%{criteria.Location.Trim()}%";
            query = query.Where(hotel => EF.Functions.ILike(hotel.Location, location));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var orderedQuery = (criteria.SortBy, criteria.Descending) switch
        {
            (HotelSortBy.Location, true) =>
                query.OrderByDescending(hotel => hotel.Location).ThenBy(hotel => hotel.Id),
            (HotelSortBy.Location, false) =>
                query.OrderBy(hotel => hotel.Location).ThenBy(hotel => hotel.Id),
            (HotelSortBy.Name, true) =>
                query.OrderByDescending(hotel => hotel.Name).ThenBy(hotel => hotel.Id),
            _ => query.OrderBy(hotel => hotel.Name).ThenBy(hotel => hotel.Id)
        };

        var hotels = await orderedQuery
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<Hotel>(
            hotels,
            criteria.Page,
            criteria.PageSize,
            totalCount);
    }

    public Task<Hotel?> GetByIdAsync(
        int hotelId,
        bool includeInactive,
        CancellationToken cancellationToken) =>
        dbContext.Hotels
            .AsNoTracking()
            .SingleOrDefaultAsync(
                hotel => hotel.Id == hotelId &&
                    (includeInactive || hotel.IsActive),
                cancellationToken);

    public Task<Hotel?> GetForUpdateAsync(
        int hotelId,
        CancellationToken cancellationToken) =>
        dbContext.Hotels.SingleOrDefaultAsync(
            hotel => hotel.Id == hotelId,
            cancellationToken);

    public async Task AddAsync(Hotel hotel, CancellationToken cancellationToken)
    {
        dbContext.Hotels.Add(hotel);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
