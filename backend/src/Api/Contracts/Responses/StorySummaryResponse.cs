using ImagineStories.Domain.Enums;

namespace ImagineStories.Api.Contracts.Responses;

public record StorySummaryResponse(
    Guid Id,
    string Title,
    StoryGenre Genre,
    StoryStatus Status,
    int TargetLengthMinutes,
    int TotalDurationSeconds,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);