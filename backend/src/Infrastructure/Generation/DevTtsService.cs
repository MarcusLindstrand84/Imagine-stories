using System.Text;
using ImagineStories.Application.Generation;
using ImagineStories.Application.Generation.Models;
using ImagineStories.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImagineStories.Infrastructure.Generation;

/// <summary>
/// Utvecklingsfallback — genererar minimal giltig MP3 utan extern TTS.
/// </summary>
public class DevTtsService(
    IOptions<ElevenLabsOptions> options,
    ILogger<DevTtsService> logger) : ITtsService
{
    // Minimal MP3 frame (stille/tyst) för uppspelning i dev.
    private static readonly byte[] SilentMp3 =
    [
        0xFF, 0xFB, 0x90, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
    ];

    public Task<TtsResult> SynthesizeChapterAsync(
        string voiceId,
        string text,
        CancellationToken ct = default)
    {
        logger.LogWarning("Använder DevTtsService — sätt ElevenLabs:ApiKey för riktig TTS.");

        var durationSeconds = Math.Max(5, text.Length / 12);
        var cost = text.Length / 1000m * options.Value.EstimatedCostPerThousandCharsUsd;

        // Upprepa minimal MP3 så filen inte är tom
        var repetitions = Math.Clamp(durationSeconds, 1, 30);
        using var ms = new MemoryStream();
        for (var i = 0; i < repetitions; i++)
        {
            ms.Write(SilentMp3);
            ms.Write(Encoding.UTF8.GetBytes($"DEV-{voiceId}"));
        }

        return Task.FromResult(new TtsResult(ms.ToArray(), durationSeconds, cost * 0.1m));
    }
}