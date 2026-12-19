using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;
using StayFlow.Infrastructure.Identity;

namespace StayFlow.Infrastructure.Persistence;

public static class DevelopmentDataSeeder
{
    private const string DemoGuestEmail = "demo.guest@stayflow.local";

    public static async Task SeedAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<StayFlowDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<StayFlowDbContext>>();

        var hotel = await dbContext.Hotels
            .OrderBy(entity => entity.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (hotel is null)
        {
            hotel = new Hotel(
                "StayFlow Demo Hotel",
                "Tunis, Tunisia",
                "Development sample property.");
            dbContext.Hotels.Add(hotel);
        }

        var guest = await dbContext.Users
            .SingleOrDefaultAsync(
                user => user.NormalizedEmail == DemoGuestEmail.ToUpperInvariant(),
                cancellationToken);

        if (guest is null)
        {
            guest = new StayFlowUser
            {
                DisplayName = "StayFlow Demo Guest",
                Email = DemoGuestEmail,
                NormalizedEmail = DemoGuestEmail.ToUpperInvariant(),
                UserName = DemoGuestEmail,
                NormalizedUserName = DemoGuestEmail.ToUpperInvariant(),
                EmailConfirmed = true
            };
            dbContext.Users.Add(guest);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var roomExists = await dbContext.Rooms.AnyAsync(
            room => room.HotelId == hotel.Id && room.RoomNumber == "101",
            cancellationToken);

        if (!roomExists)
        {
            dbContext.Rooms.Add(new Room(
                hotel.Id,
                "101",
                RoomType.Double,
                capacity: 2,
                pricePerNight: 149m));
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var roomId = await dbContext.Rooms
            .Where(room => room.HotelId == hotel.Id && room.RoomNumber == "101")
            .Select(room => room.Id)
            .SingleAsync(cancellationToken);

        logger.LogInformation(
            "Development sample data: HotelId={HotelId}, RoomId={RoomId}, GuestId={GuestId}.",
            hotel.Id,
            roomId,
            guest.Id);
    }
}
