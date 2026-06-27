namespace ImagineStories.Domain.Entities;

/// <summary>
/// Ett kapitel i en berättelse — innehåller redigerbar text och tidsstämplar för uppspelning.
/// </summary>
public class Chapter
{
    public Guid Id { get; set; }

    public Guid StoryId { get; set; }

    public int ChapterNumber { get; set; }

    public required string Title { get; set; }

    public required string TextContent { get; set; }

    public int StartTimeSeconds { get; set; }

    public int DurationSeconds { get; set; }

    public Story Story { get; set; } = null!;

    public AudioAsset? AudioAsset { get; set; }
}