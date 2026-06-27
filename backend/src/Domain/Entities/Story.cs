using ImagineStories.Domain.Enums;

namespace ImagineStories.Domain.Entities;

/// <summary>
/// En användares ljudbok — spårar hela genereringsflödet från prompt till färdigt ljud.
/// </summary>
public class Story
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public required string Title { get; set; }

    public StoryGenre Genre { get; set; }

    public required string PromptUsed { get; set; }

    public int TargetLengthMinutes { get; set; }

    public StoryStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public int TotalDurationSeconds { get; set; }

    public User User { get; set; } = null!;

    public ICollection<Chapter> Chapters { get; set; } = [];

    public ICollection<AudioAsset> AudioAssets { get; set; } = [];

    public ICollection<GenerationJob> GenerationJobs { get; set; } = [];
}