namespace ImagineStories.Application.Options;

public class GenerationOptions
{
    public const string SectionName = "Generation";

    public int MaxJobAttempts { get; set; } = 3;

    public int MinTargetLengthMinutes { get; set; } = 10;

    public int MaxTargetLengthMinutes { get; set; } = 40;

    public int MaxPromptLength { get; set; } = 2000;
}