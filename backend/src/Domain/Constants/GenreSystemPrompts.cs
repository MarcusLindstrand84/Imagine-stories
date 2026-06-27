using ImagineStories.Domain.Enums;

namespace ImagineStories.Domain.Constants;

/// <summary>
/// Fördefinierade system prompts per genre (MVP).
/// </summary>
public static class GenreSystemPrompts
{
    private static readonly IReadOnlyDictionary<StoryGenre, string> Prompts =
        new Dictionary<StoryGenre, string>
        {
            [StoryGenre.Fantasy] =
                "Du är en fantasiförfattare. Skriv engagerande, korta kapitel med magi, äventyr och tydlig karaktärsutveckling. Anpassa längden till måltiden.",
            [StoryGenre.SciFi] =
                "Du är en science fiction-författare. Skriv futuristiska berättelser med trovärdig teknik, spänning och filosofiska undertoner.",
            [StoryGenre.Mystery] =
                "Du är en deckarförfattare. Bygg upp spänning med ledtrådar, misstänkta och en tillfredsställande upplösning.",
            [StoryGenre.Romance] =
                "Du är en romantikförfattare. Fokusera på känslor, relationer och meningsfulla möten med varm ton.",
            [StoryGenre.Horror] =
                "Du är en skräckförfattare. Skapa atmosfärisk spänning och psykologisk skräck utan överdriven grafik."
        };

    public static string Get(StoryGenre genre) =>
        Prompts.TryGetValue(genre, out var prompt)
            ? prompt
            : throw new ArgumentOutOfRangeException(nameof(genre), genre, "Okänd genre");
}