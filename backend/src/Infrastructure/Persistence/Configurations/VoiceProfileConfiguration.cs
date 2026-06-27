using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImagineStories.Infrastructure.Persistence.Configurations;

public class VoiceProfileConfiguration : IEntityTypeConfiguration<VoiceProfile>
{
    public void Configure(EntityTypeBuilder<VoiceProfile> builder)
    {
        builder.ToTable("voice_profiles");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(v => v.Provider)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(v => v.VoiceId)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(v => v.Language)
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(v => v.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(v => new { v.Provider, v.VoiceId })
            .IsUnique();
    }
}