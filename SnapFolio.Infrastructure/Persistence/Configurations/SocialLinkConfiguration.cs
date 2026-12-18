using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnapFolio.Domain.Entities;

namespace SnapFolio.Infrastructure.Persistence.Configurations;

public class SocialLinkConfiguration : IEntityTypeConfiguration<SocialLink>
{
    public void Configure(EntityTypeBuilder<SocialLink> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Platform)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Url)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.Icon)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(s => s.Profile)
            .WithMany(p => p.SocialLinks)
            .HasForeignKey(s => s.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

