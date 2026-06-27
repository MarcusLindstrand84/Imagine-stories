using ImagineStories.Domain.Enums;

namespace ImagineStories.Domain.Entities;

/// <summary>
/// Bakgrundsjobb för text- eller ljudgenerering — idempotent per StoryId + JobType.
/// </summary>
public class GenerationJob
{
    public Guid Id { get; set; }

    public Guid StoryId { get; set; }

    public GenerationJobType JobType { get; set; }

    public GenerationJobStatus Status { get; set; }

    public int AttemptCount { get; set; }

    public string? LastError { get; set; }

    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public decimal CostEstimateUsd { get; set; }

    public string? ExternalJobId { get; set; }

    public Story Story { get; set; } = null!;
}