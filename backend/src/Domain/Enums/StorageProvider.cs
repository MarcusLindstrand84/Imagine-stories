namespace ImagineStories.Domain.Enums;

/// <summary>
/// Lagringsleverantör för genererade ljudfiler.
/// </summary>
public enum StorageProvider
{
    CloudflareR2 = 0,
    AzureBlob = 1,
    Local = 2
}