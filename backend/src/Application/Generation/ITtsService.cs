using ImagineStories.Application.Generation.Models;

namespace ImagineStories.Application.Generation;

public interface ITtsService
{
    Task<TtsResult> SynthesizeChapterAsync(
        string voiceId,
        string text,
        CancellationToken ct = default);
}