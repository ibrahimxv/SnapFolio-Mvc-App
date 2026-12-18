using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnapFolio.Domain.Entities;

namespace SnapFolio.Infrastructure.Persistence.Configurations;

public class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.ClientName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(t => t.ClientJobTitle)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(t => t.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(t => t.PhotoUrl)
            .HasMaxLength(500);
    }
}

