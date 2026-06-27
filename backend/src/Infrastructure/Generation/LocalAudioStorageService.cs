using ImagineStories.Application.Generation;
using ImagineStories.Application.Generation.Models;
using ImagineStories.Application.Options;
using ImagineStories.Domain.Enums;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace ImagineStories.Infrastructure.Generation;

/// <summary>
/// Lokal fillagring för utveckling — servas via /audio static files.
/// </summary>
public class LocalAudioStorageService(
    IOptions<StorageOptions> options,
    IHostEnvironment environment) : IAudioStorageService
{
    public async Task<StoredAudioResult> StoreAsync(
        Guid storyId,
        Guid chapterId,
        byte[] audioData,
        CancellationToken ct = default)
    {
        var cfg = options.Value;
        var root = Path.IsPathRooted(cfg.LocalPath)
            ? cfg.LocalPath
            : Path.Combine(environment.ContentRootPath, cfg.LocalPath);

        var relativeKey = $"{storyId}/{chapterId}.mp3";
        var fullPath = Path.Combine(root, relativeKey);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await File.WriteAllBytesAsync(fullPath, audioData, ct);

        var publicUrl = $"{cfg.PublicBaseUrl.TrimEnd('/')}/{relativeKey.Replace('\\', '/')}";

        return new StoredAudioResult(
            StorageProvider.Local,
            relativeKey,
            publicUrl,
            audioData.LongLength);
    }
}