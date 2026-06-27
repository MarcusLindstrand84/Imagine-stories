using ImagineStories.Domain.Enums;

namespace ImagineStories.Application.Generation.Models;

public record StoredAudioResult(
    StorageProvider Provider,
    string StorageKey,
    string PublicUrl,
    long FileSizeBytes);