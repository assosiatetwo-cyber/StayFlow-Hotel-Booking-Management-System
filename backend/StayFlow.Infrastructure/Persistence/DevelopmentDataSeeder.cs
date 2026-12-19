using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StayFlow.Domain.Entities;
using StayFlow.Domain.Enums;
using StayFlow.Application.Authentication;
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
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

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

        await SeedDevelopmentManagerAsync(
            scope.ServiceProvider.GetRequiredService<UserManager<StayFlowUser>>(),
            configuration,
            logger,
            cancellationToken);
    }

    private static async Task SeedDevelopmentManagerAsync(
        UserManager<StayFlowUser> userManager,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var email = configuration["DevelopmentManagement:Email"];
        var password = configuration["DevelopmentManagement:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation(
                "No Development Manager account configured. Set DevelopmentManagement:Email and DevelopmentManagement:Password in User Secrets to enable management endpoints.");
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Both DevelopmentManagement:Email and DevelopmentManagement:Password must be configured together.");
        }

        cancellationToken.ThrowIfCancellationRequested();
        email = email.Trim();
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new StayFlowUser
            {
                DisplayName = "StayFlow Development Manager",
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errorCodes = string.Join(
                    ", ",
                    createResult.Errors.Select(error => error.Code));
                throw new InvalidOperationException(
                    $"The Development Manager account could not be created. Identity error codes: {errorCodes}.");
            }
        }

        if (!await userManager.IsInRoleAsync(user, UserRoles.Manager))
        {
            var roleResult = await userManager.AddToRoleAsync(user, UserRoles.Manager);
            if (!roleResult.Succeeded)
            {
                var errorCodes = string.Join(
                    ", ",
                    roleResult.Errors.Select(error => error.Code));
                throw new InvalidOperationException(
                    $"The Development Manager role could not be assigned. Identity error codes: {errorCodes}.");
            }
        }

        logger.LogInformation(
            "Development Manager account is ready with UserId={UserId}.",
            user.Id);
    }
}
