using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnapFolio.Domain.Entities;

namespace SnapFolio.Infrastructure.Persistence.Configurations;

public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Position)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Company)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.StartDate)
            .IsRequired();

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(2000);
    }
}

