using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Bookings;
using StayFlow.Application.Exceptions;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;

namespace StayFlow.Tests.Application.Bookings;

public class CreateBookingUseCaseTests
{
    private const int RoomId = 1;
    private const int GuestId = 2;

    [Fact]
    public async Task ExecuteAsync_CreatesBookingAtCurrentRoomPrice()
    {
        var room = CreateRoom();
        var bookingRepository = new InMemoryBookingRepository();
        var useCase = CreateUseCase(room, bookingRepository);
        var request = CreateRequest(RoomId);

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
        var request = CreateRequest(999);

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
            () => useCase.ExecuteAsync(CreateRequest(RoomId)));

        Assert.Null(bookingRepository.Booking);
    }

    [Fact]
    public async Task ExecuteAsync_ReportsAvailabilityConflictWhenRepositoryCannotSave()
    {
        var room = CreateRoom();
        var bookingRepository = new InMemoryBookingRepository { IsAvailable = false };
        var useCase = CreateUseCase(room, bookingRepository);

        await Assert.ThrowsAsync<RoomUnavailableException>(
            () => useCase.ExecuteAsync(CreateRequest(RoomId)));

        Assert.Null(bookingRepository.Booking);
    }

    [Fact]
    public async Task GetBookingByIdUseCase_ReturnsBookingFromRepository()
    {
        var room = CreateRoom();
        var bookingRepository = new InMemoryBookingRepository();
        var createdBooking = await CreateUseCase(room, bookingRepository)
            .ExecuteAsync(CreateRequest(RoomId));
        var useCase = new GetBookingByIdUseCase(bookingRepository);

        var result = await useCase.ExecuteAsync(createdBooking.Id);

        Assert.Same(createdBooking, result);
    }

    private static CreateBookingUseCase CreateUseCase(
        Room? room,
        InMemoryBookingRepository bookingRepository) =>
        new(
            new InMemoryRoomRepository(room),
            bookingRepository,
            new CreateBookingRequestValidator());

    private static Room CreateRoom() =>
        new(3, "204", RoomType.Double, 2, 150m);

    private static CreateBookingRequest CreateRequest(int roomId) =>
        new(
            roomId,
            GuestId,
            new DateOnly(2027, 1, 10),
            new DateOnly(2027, 1, 13));

    private sealed class InMemoryRoomRepository(Room? room) : IRoomRepository
    {
        public Task<Room?> GetByIdAsync(int roomId, CancellationToken cancellationToken) =>
            Task.FromResult(roomId == RoomId ? room : null);
    }

    private sealed class InMemoryBookingRepository : IBookingRepository
    {
        public bool IsAvailable { get; init; } = true;

        public Booking? Booking { get; private set; }

        public Task<Booking?> GetByIdAsync(
            int bookingId,
            CancellationToken cancellationToken) =>
            Task.FromResult(Booking?.Id == bookingId ? Booking : null);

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
