using ImagineStories.Application.Generation.Models;

namespace ImagineStories.Application.Generation;

public interface IAudioStorageService
{
    Task<StoredAudioResult> StoreAsync(
        Guid storyId,
        Guid chapterId,
        byte[] audioData,
        CancellationToken ct = default);
}