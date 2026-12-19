using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StayFlow.Domain.Entities;
using StayFlow.Infrastructure.Identity;

namespace StayFlow.Infrastructure.Persistence;

public sealed class StayFlowDbContext(
    DbContextOptions<StayFlowDbContext> options)
    : IdentityDbContext<StayFlowUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Hotel> Hotels => Set<Hotel>();

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StayFlowDbContext).Assembly);

        modelBuilder.Entity<StayFlowUser>(user =>
        {
            user.Property(entity => entity.DisplayName)
                .HasMaxLength(150)
                .IsRequired();

            user.HasIndex(entity => entity.NormalizedEmail)
                .IsUnique()
                .HasDatabaseName("EmailIndex");
        });
    }
}
