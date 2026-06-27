using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImagineStories.Infrastructure.Persistence.Configurations;

public class StoryConfiguration : IEntityTypeConfiguration<Story>
{
    public void Configure(EntityTypeBuilder<Story> builder)
    {
        builder.ToTable("stories");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(s => s.Genre)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(s => s.PromptUsed)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(s => s.TargetLengthMinutes)
            .IsRequired();

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.Property(s => s.UpdatedAt)
            .IsRequired();

        builder.Property(s => s.TotalDurationSeconds)
            .HasDefaultValue(0);

        builder.HasIndex(s => new { s.UserId, s.CreatedAt });

        builder.HasMany(s => s.Chapters)
            .WithOne(c => c.Story)
            .HasForeignKey(c => c.StoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.AudioAssets)
            .WithOne(a => a.Story)
            .HasForeignKey(a => a.StoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.GenerationJobs)
            .WithOne(j => j.Story)
            .HasForeignKey(j => j.StoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}