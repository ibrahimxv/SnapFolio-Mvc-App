using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnapFolio.Domain.Entities;

namespace SnapFolio.Infrastructure.Persistence.Configurations;

public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Intro)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.AboutText)
            .IsRequired();

        builder.Property(p => p.ProfileImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(p => p.Phone)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Location)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Website)
            .HasMaxLength(300);

        builder.HasMany(p => p.SocialLinks)
            .WithOne(s => s.Profile)
            .HasForeignKey(s => s.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

