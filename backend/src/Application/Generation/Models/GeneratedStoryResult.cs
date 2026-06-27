namespace ImagineStories.Application.Generation.Models;

public record GeneratedChapter(
    int ChapterNumber,
    string Title,
    string TextContent);

public record GeneratedStoryResult(
    string Title,
    IReadOnlyList<GeneratedChapter> Chapters,
    decimal EstimatedCostUsd);