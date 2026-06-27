namespace ImagineStories.Application.Options;

public class StorageOptions
{
    public const string SectionName = "Storage";

    public string Provider { get; set; } = "Local";

    public string LocalPath { get; set; } = "wwwroot/audio";

    public string PublicBaseUrl { get; set; } = "http://127.0.0.1:5080/audio";
}