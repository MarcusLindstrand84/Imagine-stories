namespace ImagineStories.Application.Options;

public class LlmOptions
{
    public const string SectionName = "Llm";

    public string ApiKey { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = "https://api.openai.com/v1";

    public string Model { get; set; } = "gpt-4o-mini";

    public decimal EstimatedCostPerGenerationUsd { get; set; } = 0.05m;
}