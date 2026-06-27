using ImagineStories.Domain.Enums;

namespace ImagineStories.Application.Stories.Models;

public record CreateStoryCommand(
    Guid UserId,
    string Title,
    StoryGenre Genre,
    string Prompt,
    int TargetLengthMinutes);

public record StorySummaryDto(
    Guid Id,
    string Title,
    StoryGenre Genre,
    StoryStatus Status,
    int TargetLengthMinutes,
    int TotalDurationSeconds,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public record StoryDetailDto(
    Guid Id,
    string Title,
    StoryGenre Genre,
    string PromptUsed,
    StoryStatus Status,
    int TargetLengthMinutes,
    int TotalDurationSeconds,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<ChapterDto> Chapters,
    IReadOnlyList<AudioAssetDto> AudioAssets,
    IReadOnlyList<GenerationJobDto> Jobs);

public record ChapterDto(
    Guid Id,
    int ChapterNumber,
    string Title,
    string TextContent,
    int StartTimeSeconds,
    int DurationSeconds);

public record AudioAssetDto(
    Guid Id,
    Guid ChapterId,
    string PublicUrl,
    int DurationSeconds,
    string VoiceIdUsed);

public record GenerationJobDto(
    Guid Id,
    GenerationJobType JobType,
    GenerationJobStatus Status,
    int AttemptCount,
    string? LastError,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    decimal CostEstimateUsd);

public record StoryStatusDto(
    Guid StoryId,
    StoryStatus Status,
    IReadOnlyList<GenerationJobDto> Jobs);

public record UpdateChaptersCommand(
    Guid UserId,
    Guid StoryId,
    IReadOnlyList<ChapterUpdateItem> Chapters);

public record ChapterUpdateItem(
    Guid ChapterId,
    string Title,
    string TextContent);

public record GenerateAudioCommand(
    Guid UserId,
    Guid StoryId,
    Guid VoiceProfileId);