using ImagineStories.Domain.Enums;

namespace ImagineStories.Domain.Entities;

/// <summary>
/// Genererad ljudfil för ett kapitel — lagrad i extern blob-lagring med CDN-URL.
/// </summary>
public class AudioAsset
{
    public Guid Id { get; set; }

    public Guid ChapterId { get; set; }

    public Guid StoryId { get; set; }

    public StorageProvider StorageProvider { get; set; }

    public required string StorageKey { get; set; }

    public required string PublicUrl { get; set; }

    public int DurationSeconds { get; set; }

    public long FileSizeBytes { get; set; }

    public required string VoiceIdUsed { get; set; }

    public DateTimeOffset GeneratedAt { get; set; }

    public Chapter Chapter { get; set; } = null!;

    public Story Story { get; set; } = null!;
}