using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StayFlow.Domain.Entities;
using StayFlow.Infrastructure.Persistence;

namespace StayFlow.Infrastructure.Persistence.Configurations;

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms", table =>
        {
            table.HasCheckConstraint("CK_Rooms_Capacity_Positive", "\"Capacity\" > 0");
            table.HasCheckConstraint("CK_Rooms_PricePerNight_Positive", "\"PricePerNight\" > 0");
        });

        builder.HasKey(room => room.Id);

        builder.Property(room => room.RoomNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(room => room.Type)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(room => room.PricePerNight)
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(room => room.IsActive)
            .IsRequired();

        builder.HasIndex(room => new { room.HotelId, room.RoomNumber })
            .IsUnique()
            .HasDatabaseName(RoomDatabaseConstraints.RoomNumber);

        builder.HasOne<Hotel>()
            .WithMany()
            .HasForeignKey(room => room.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
