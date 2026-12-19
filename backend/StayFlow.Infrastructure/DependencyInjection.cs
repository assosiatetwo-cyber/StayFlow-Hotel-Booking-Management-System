using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StayFlow.Application.Abstractions.Persistence;
using StayFlow.Application.Authentication;
using StayFlow.Infrastructure.Identity;
using StayFlow.Infrastructure.Persistence;
using StayFlow.Infrastructure.Persistence.Repositories;

namespace StayFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("StayFlow");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'StayFlow' is missing. Configure ConnectionStrings:StayFlow.");
        }

        services.AddDbContext<StayFlowDbContext>(
            options => options.UseNpgsql(connectionString));
        services.AddIdentityCore<StayFlowUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddRoles<IdentityRole<int>>()
            .AddEntityFrameworkStores<StayFlowDbContext>()
            .AddSignInManager();
        services.AddScoped<IAccountService, IdentityAccountService>();
        services.AddScoped<IHotelRepository, HotelRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();

        return services;
    }
}
