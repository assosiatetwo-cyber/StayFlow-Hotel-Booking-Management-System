using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StayFlow.Domain.Entities;
using StayFlow.Infrastructure.Identity;

namespace StayFlow.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings", table =>
        {
            table.HasCheckConstraint(
                "CK_Bookings_CheckOutAfterCheckIn",
                "\"CheckOut\" > \"CheckIn\"");
            table.HasCheckConstraint(
                "CK_Bookings_PricePerNight_Positive",
                "\"PricePerNight\" > 0");
            table.HasCheckConstraint(
                "CK_Bookings_Status_Valid",
                "\"Status\" IN ('Pending', 'Confirmed', 'Cancelled')");
        });

        builder.HasKey(booking => booking.Id);

        builder.Property(booking => booking.CheckIn)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(booking => booking.CheckOut)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(booking => booking.PricePerNight)
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(booking => booking.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Ignore(booking => booking.Nights);
        builder.Ignore(booking => booking.TotalPrice);

        builder.HasIndex(booking => new { booking.GuestId, booking.CheckIn })
            .HasDatabaseName("IX_Bookings_GuestId_CheckIn");

        builder.HasOne<Room>()
            .WithMany()
            .HasForeignKey(booking => booking.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<StayFlowUser>()
            .WithMany()
            .HasForeignKey(booking => booking.GuestId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
