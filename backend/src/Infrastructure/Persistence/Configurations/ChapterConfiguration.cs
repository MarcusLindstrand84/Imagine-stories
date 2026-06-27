using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImagineStories.Infrastructure.Persistence.Configurations;

public class ChapterConfiguration : IEntityTypeConfiguration<Chapter>
{
    public void Configure(EntityTypeBuilder<Chapter> builder)
    {
        builder.ToTable("chapters");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.ChapterNumber)
            .IsRequired();

        builder.Property(c => c.Title)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(c => c.TextContent)
            .IsRequired();

        builder.Property(c => c.StartTimeSeconds)
            .HasDefaultValue(0);

        builder.Property(c => c.DurationSeconds)
            .HasDefaultValue(0);

        builder.HasIndex(c => new { c.StoryId, c.ChapterNumber })
            .IsUnique();

        builder.HasOne(c => c.AudioAsset)
            .WithOne(a => a.Chapter)
            .HasForeignKey<AudioAsset>(a => a.ChapterId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}