using ImagineStories.Application.Generation.Models;
using ImagineStories.Domain.Enums;

namespace ImagineStories.Application.Generation;

public interface ILlmStoryGenerator
{
    Task<GeneratedStoryResult> GenerateAsync(
        StoryGenre genre,
        string userPrompt,
        int targetLengthMinutes,
        CancellationToken ct = default);
}