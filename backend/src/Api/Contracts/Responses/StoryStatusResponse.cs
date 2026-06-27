using ImagineStories.Domain.Enums;

namespace ImagineStories.Api.Contracts.Responses;

public record StoryStatusResponse(
    Guid StoryId,
    StoryStatus Status,
    IReadOnlyList<GenerationJobResponse> Jobs);