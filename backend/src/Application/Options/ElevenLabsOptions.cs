namespace ImagineStories.Application.Options;

public class ElevenLabsOptions
{
    public const string SectionName = "ElevenLabs";

    public string ApiKey { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = "https://api.elevenlabs.io/v1";

    public string ModelId { get; set; } = "eleven_multilingual_v2";

    public decimal EstimatedCostPerThousandCharsUsd { get; set; } = 0.30m;
}