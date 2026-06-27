namespace ImagineStories.Api.Contracts.Requests;

/// <summary>
/// Begäran om att uppdatera kapiteltext efter granskning.
/// </summary>
public record UpdateChaptersRequest(
    IReadOnlyList<ChapterUpdateDto> Chapters);

public record ChapterUpdateDto(
    Guid ChapterId,
    string Title,
    string TextContent);