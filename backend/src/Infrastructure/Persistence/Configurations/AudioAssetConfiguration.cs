using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImagineStories.Infrastructure.Persistence.Configurations;

public class AudioAssetConfiguration : IEntityTypeConfiguration<AudioAsset>
{
    public void Configure(EntityTypeBuilder<AudioAsset> builder)
    {
        builder.ToTable("audio_assets");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.StorageProvider)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(a => a.StorageKey)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(a => a.PublicUrl)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(a => a.VoiceIdUsed)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(a => a.GeneratedAt)
            .IsRequired();

        builder.HasIndex(a => a.ChapterId)
            .IsUnique();

        builder.HasIndex(a => a.StoryId);
    }
}