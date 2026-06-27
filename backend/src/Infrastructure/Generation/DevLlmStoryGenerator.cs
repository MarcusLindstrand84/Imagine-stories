using ImagineStories.Application.Generation;
using ImagineStories.Application.Generation.Models;
using ImagineStories.Application.Options;
using ImagineStories.Domain.Constants;
using ImagineStories.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImagineStories.Infrastructure.Generation;

/// <summary>
/// Utvecklingsfallback när ingen LLM API-nyckel är konfigurerad.
/// </summary>
public class DevLlmStoryGenerator(
    IOptions<LlmOptions> options,
    ILogger<DevLlmStoryGenerator> logger) : ILlmStoryGenerator
{
    public Task<GeneratedStoryResult> GenerateAsync(
        StoryGenre genre,
        string userPrompt,
        int targetLengthMinutes,
        CancellationToken ct = default)
    {
        logger.LogWarning("Använder DevLlmStoryGenerator — sätt Llm:ApiKey för riktig generering.");

        var chapterCount = Math.Clamp(targetLengthMinutes / 5, 2, 6);
        var genreName = genre.ToString();
        var systemHint = GenreSystemPrompts.Get(genre);

        var chapters = Enumerable.Range(1, chapterCount)
            .Select(n => new GeneratedChapter(
                n,
                $"Kapitel {n}",
                $"[{genreName}-DEV] {systemHint[..Math.Min(80, systemHint.Length)]}... " +
                $"Baserat på prompten \"{Truncate(userPrompt, 120)}\" fortsätter berättelsen i kapitel {n} " +
                $"med spänning och tydlig prosa anpassad för ca {targetLengthMinutes} minuters uppläsning."))
            .ToList();

        return Task.FromResult(new GeneratedStoryResult(
            $"Berättelse ({genreName})",
            chapters,
            options.Value.EstimatedCostPerGenerationUsd * 0.1m));
    }

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..max] + "...";
}