using FluentValidation;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Common;
using StayFlow.Application.Exceptions;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;

namespace StayFlow.Application.Rooms;

public sealed class RoomManagementUseCase(
    IRoomRepository roomRepository,
    IValidator<RoomSearchCriteria> searchCriteriaValidator)
{
    public async Task<PagedResult<Room>> SearchByHotelAsync(
        RoomSearchCriteria criteria,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        await searchCriteriaValidator.ValidateAndThrowAsync(criteria, cancellationToken);
        if (!await roomRepository.HotelExistsAsync(
                criteria.HotelId,
                includeInactive,
                cancellationToken))
        {
            throw new HotelNotFoundException(criteria.HotelId);
        }

        return await roomRepository.SearchByHotelAsync(
            criteria,
            includeInactive,
            cancellationToken);
    }

    public async Task<Room?> GetByIdAsync(
        int roomId,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetForManagementAsync(roomId, cancellationToken);
        if (room is null || (!includeInactive && !room.IsActive))
        {
            return null;
        }

        return await roomRepository.HotelExistsAsync(
            room.HotelId,
            includeInactive,
            cancellationToken)
            ? room
            : null;
    }

    public async Task<Room> CreateAsync(
        int hotelId,
        string roomNumber,
        RoomType type,
        int capacity,
        decimal pricePerNight,
        CancellationToken cancellationToken)
    {
        if (!await roomRepository.HotelExistsAsync(
                hotelId,
                includeInactive: false,
                cancellationToken))
        {
            throw new HotelNotFoundException(hotelId);
        }

        if (await roomRepository.RoomNumberExistsAsync(
                hotelId,
                roomNumber.Trim(),
                exceptRoomId: null,
                cancellationToken))
        {
            throw new RoomNumberAlreadyExistsException();
        }

        var room = new Room(hotelId, roomNumber, type, capacity, pricePerNight);
        await roomRepository.AddAsync(room, cancellationToken);
        return room;
    }

    public async Task<Room?> UpdateAsync(
        int roomId,
        string roomNumber,
        RoomType type,
        int capacity,
        decimal pricePerNight,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetForManagementAsync(roomId, cancellationToken);
        if (room is null)
        {
            return null;
        }

        if (await roomRepository.RoomNumberExistsAsync(
                room.HotelId,
                roomNumber.Trim(),
                roomId,
                cancellationToken))
        {
            throw new RoomNumberAlreadyExistsException();
        }

        room.UpdateDetails(roomNumber, type, capacity, pricePerNight);
        if (isActive)
        {
            room.Activate();
        }
        else
        {
            room.Deactivate();
        }

        await roomRepository.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task<bool> DeactivateAsync(
        int roomId,
        CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetForManagementAsync(roomId, cancellationToken);
        if (room is null)
        {
            return false;
        }

        room.Deactivate();
        await roomRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
