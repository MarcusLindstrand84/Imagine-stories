using ImagineStories.Application.Stories.Models;

namespace ImagineStories.Application.Stories;

public interface IStoryService
{
    Task<(StoryDetailDto Story, Guid TextJobId)> CreateAsync(CreateStoryCommand command, CancellationToken ct = default);

    Task<StoryDetailDto> GetAsync(Guid userId, Guid storyId, CancellationToken ct = default);

    Task<StoryStatusDto> GetStatusAsync(Guid userId, Guid storyId, CancellationToken ct = default);

    Task<StoryDetailDto> UpdateChaptersAsync(UpdateChaptersCommand command, CancellationToken ct = default);

    Task<(StoryDetailDto Story, Guid AudioJobId)> StartAudioGenerationAsync(
        GenerateAudioCommand command,
        CancellationToken ct = default);

    Task<IReadOnlyList<StorySummaryDto>> ListLibraryAsync(Guid userId, CancellationToken ct = default);

    Task DeleteAsync(Guid userId, Guid storyId, CancellationToken ct = default);
}