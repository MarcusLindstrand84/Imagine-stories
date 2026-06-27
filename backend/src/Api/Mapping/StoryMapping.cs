using ImagineStories.Api.Contracts.Responses;
using ImagineStories.Application.Stories.Models;

namespace ImagineStories.Api.Mapping;

public static class StoryMapping
{
    public static StorySummaryResponse ToResponse(this StorySummaryDto dto) =>
        new(dto.Id, dto.Title, dto.Genre, dto.Status, dto.TargetLengthMinutes,
            dto.TotalDurationSeconds, dto.CreatedAt, dto.UpdatedAt);

    public static StoryDetailResponse ToResponse(this StoryDetailDto dto) =>
        new(
            dto.Id,
            dto.Title,
            dto.Genre,
            dto.PromptUsed,
            dto.Status,
            dto.TargetLengthMinutes,
            dto.TotalDurationSeconds,
            dto.CreatedAt,
            dto.UpdatedAt,
            dto.Chapters.Select(c => new ChapterResponse(
                c.Id, c.ChapterNumber, c.Title, c.TextContent, c.StartTimeSeconds, c.DurationSeconds)).ToList(),
            dto.AudioAssets.Select(a => new AudioAssetResponse(
                a.Id, a.ChapterId, a.PublicUrl, a.DurationSeconds, a.VoiceIdUsed)).ToList(),
            dto.Jobs.Select(j => new GenerationJobResponse(
                j.Id, j.JobType, j.Status, j.AttemptCount, j.LastError,
                j.StartedAt, j.CompletedAt, j.CostEstimateUsd)).ToList());

    public static StoryStatusResponse ToResponse(this StoryStatusDto dto) =>
        new(dto.StoryId, dto.Status, dto.Jobs.Select(j => new GenerationJobResponse(
            j.Id, j.JobType, j.Status, j.AttemptCount, j.LastError,
            j.StartedAt, j.CompletedAt, j.CostEstimateUsd)).ToList());
}