namespace ImagineStories.Application.Options;

public class CreditsOptions
{
    public const string SectionName = "Credits";

    public int TextGenerationCost { get; set; } = 1;

    public int AudioGenerationCostPerMinute { get; set; } = 2;

    public int FreeTierInitialCredits { get; set; } = 10;
}