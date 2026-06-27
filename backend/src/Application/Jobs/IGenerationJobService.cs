using ImagineStories.Domain.Entities;
using ImagineStories.Domain.Enums;

namespace ImagineStories.Application.Jobs;

/// <summary>
/// Hanterar bakgrundsjobb med idempotens, retry och dead-letter.
/// </summary>
public interface IGenerationJobService
{
    Task<GenerationJob> EnqueueAsync(Guid storyId, GenerationJobType jobType, CancellationToken ct = default);

    Task<GenerationJob?> TryStartAsync(Guid jobId, CancellationToken ct = default);

    Task<GenerationJob> MarkCompletedAsync(Guid jobId, decimal? additionalCostUsd = null, CancellationToken ct = default);

    Task<GenerationJob> MarkFailedAsync(Guid jobId, string error, CancellationToken ct = default);

    Task<GenerationJob?> GetByStoryAsync(Guid storyId, GenerationJobType jobType, CancellationToken ct = default);

    Task<IReadOnlyList<GenerationJob>> GetByStoryAsync(Guid storyId, CancellationToken ct = default);
}