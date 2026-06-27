using ImagineStories.Domain.Enums;

namespace ImagineStories.Api.Contracts.Responses;

public record StoryDetailResponse(
    Guid Id,
    string Title,
    StoryGenre Genre,
    string PromptUsed,
    StoryStatus Status,
    int TargetLengthMinutes,
    int TotalDurationSeconds,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<ChapterResponse> Chapters,
    IReadOnlyList<AudioAssetResponse> AudioAssets,
    IReadOnlyList<GenerationJobResponse> Jobs);

public record ChapterResponse(
    Guid Id,
    int ChapterNumber,
    string Title,
    string TextContent,
    int StartTimeSeconds,
    int DurationSeconds);

public record AudioAssetResponse(
    Guid Id,
    Guid ChapterId,
    string PublicUrl,
    int DurationSeconds,
    string VoiceIdUsed);

public record GenerationJobResponse(
    Guid Id,
    GenerationJobType JobType,
    GenerationJobStatus Status,
    int AttemptCount,
    string? LastError,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    decimal CostEstimateUsd);