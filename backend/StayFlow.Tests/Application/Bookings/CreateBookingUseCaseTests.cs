using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Bookings;
using StayFlow.Application.Exceptions;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;

namespace StayFlow.Tests.Application.Bookings;

public class CreateBookingUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_CreatesBookingAtCurrentRoomPrice()
    {
        var room = CreateRoom();
        var bookingRepository = new InMemoryBookingRepository();
        var useCase = CreateUseCase(room, bookingRepository);
        var request = CreateRequest(room.Id);

        var booking = await useCase.ExecuteAsync(request);

        Assert.Equal(room.PricePerNight, booking.PricePerNight);
        Assert.Equal(3, booking.Nights);
        Assert.Equal(450m, booking.TotalPrice);
        Assert.Same(booking, bookingRepository.Booking);
    }

    [Fact]
    public async Task ExecuteAsync_ThrowsWhenRoomDoesNotExist()
    {
        var useCase = CreateUseCase(room: null, new InMemoryBookingRepository());
        var request = CreateRequest(Guid.NewGuid());

        await Assert.ThrowsAsync<RoomNotFoundException>(
            () => useCase.ExecuteAsync(request));
    }

    [Fact]
    public async Task ExecuteAsync_RejectsInactiveRoomWithoutSaving()
    {
        var room = CreateRoom();
        room.Deactivate();
        var bookingRepository = new InMemoryBookingRepository();
        var useCase = CreateUseCase(room, bookingRepository);

        await Assert.ThrowsAsync<RoomUnavailableException>(
            () => useCase.ExecuteAsync(CreateRequest(room.Id)));

        Assert.Null(bookingRepository.Booking);
    }

    [Fact]
    public async Task ExecuteAsync_ReportsAvailabilityConflictWhenRepositoryCannotSave()
    {
        var room = CreateRoom();
        var bookingRepository = new InMemoryBookingRepository { IsAvailable = false };
        var useCase = CreateUseCase(room, bookingRepository);

        await Assert.ThrowsAsync<RoomUnavailableException>(
            () => useCase.ExecuteAsync(CreateRequest(room.Id)));

        Assert.Null(bookingRepository.Booking);
    }

    private static CreateBookingUseCase CreateUseCase(
        Room? room,
        InMemoryBookingRepository bookingRepository) =>
        new(
            new InMemoryRoomRepository(room),
            bookingRepository,
            new CreateBookingRequestValidator());

    private static Room CreateRoom() =>
        new(Guid.NewGuid(), "204", RoomType.Double, 2, 150m);

    private static CreateBookingRequest CreateRequest(Guid roomId) =>
        new(
            roomId,
            Guid.NewGuid(),
            new DateOnly(2027, 1, 10),
            new DateOnly(2027, 1, 13));

    private sealed class InMemoryRoomRepository(Room? room) : IRoomRepository
    {
        public Task<Room?> GetByIdAsync(Guid roomId, CancellationToken cancellationToken) =>
            Task.FromResult(room?.Id == roomId ? room : null);
    }

    private sealed class InMemoryBookingRepository : IBookingRepository
    {
        public bool IsAvailable { get; init; } = true;

        public Booking? Booking { get; private set; }

        public Task<bool> TryAddIfAvailableAsync(
            Booking booking,
            CancellationToken cancellationToken)
        {
            if (!IsAvailable)
            {
                return Task.FromResult(false);
            }

            Booking = booking;
            return Task.FromResult(true);
        }
    }
}
