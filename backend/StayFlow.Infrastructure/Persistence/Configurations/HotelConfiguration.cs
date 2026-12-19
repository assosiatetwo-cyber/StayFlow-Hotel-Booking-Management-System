using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StayFlow.Domain.Entities;

namespace StayFlow.Infrastructure.Persistence.Configurations;

public sealed class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hotels");
        builder.HasKey(hotel => hotel.Id);

        builder.Property(hotel => hotel.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(hotel => hotel.Location)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(hotel => hotel.Description)
            .HasMaxLength(2000);

        builder.Property(hotel => hotel.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(hotel => hotel.Location);
    }
}
