using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImagineStories.Infrastructure.Persistence.Configurations;

public class GenerationJobConfiguration : IEntityTypeConfiguration<GenerationJob>
{
    public void Configure(EntityTypeBuilder<GenerationJob> builder)
    {
        builder.ToTable("generation_jobs");

        builder.HasKey(j => j.Id);

        builder.Property(j => j.JobType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(j => j.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(j => j.AttemptCount)
            .HasDefaultValue(0);

        builder.Property(j => j.LastError)
            .HasMaxLength(4000);

        builder.Property(j => j.CostEstimateUsd)
            .HasPrecision(10, 4)
            .HasDefaultValue(0m);

        builder.Property(j => j.ExternalJobId)
            .HasMaxLength(256);

        // Idempotens: ett jobb per story + typ (uppdateras vid retry istället för duplicering)
        builder.HasIndex(j => new { j.StoryId, j.JobType })
            .IsUnique();

        builder.HasIndex(j => new { j.Status, j.StartedAt });
    }
}