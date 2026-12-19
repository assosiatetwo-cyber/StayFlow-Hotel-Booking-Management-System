using FluentValidation;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Exceptions;
using StayFlow.Domain.Entities;

namespace StayFlow.Application.Bookings;

public sealed class CreateBookingUseCase(
    IRoomRepository roomRepository,
    IBookingRepository bookingRepository,
    IValidator<CreateBookingRequest> validator)
{
    public async Task<Booking> ExecuteAsync(
        CreateBookingRequest request,
        CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var room = await roomRepository.GetByIdAsync(request.RoomId, cancellationToken);
        if (room is null)
        {
            throw new RoomNotFoundException(request.RoomId);
        }

        if (!room.IsActive)
        {
            throw new RoomUnavailableException(request.RoomId);
        }

        var booking = new Booking(
            request.RoomId,
            request.GuestId,
            request.CheckIn,
            request.CheckOut,
            room.PricePerNight);

        var wasCreated = await bookingRepository.TryAddIfAvailableAsync(
            booking,
            cancellationToken);

        if (!wasCreated)
        {
            throw new RoomUnavailableException(request.RoomId);
        }

        return booking;
    }
}
