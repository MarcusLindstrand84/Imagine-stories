using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ImagineStories.Application.Generation;
using ImagineStories.Application.Generation.Models;
using ImagineStories.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImagineStories.Infrastructure.Generation;

/// <summary>
/// ElevenLabs TTS — ett anrop per kapitel.
/// </summary>
public class ElevenLabsTtsService(
    HttpClient httpClient,
    IOptions<ElevenLabsOptions> options,
    ILogger<ElevenLabsTtsService> logger) : ITtsService
{
    public async Task<TtsResult> SynthesizeChapterAsync(
        string voiceId,
        string text,
        CancellationToken ct = default)
    {
        var cfg = options.Value;
        var url = $"{cfg.BaseUrl.TrimEnd('/')}/text-to-speech/{voiceId}";

        var request = new
        {
            text,
            model_id = cfg.ModelId,
            voice_settings = new { stability = 0.5, similarity_boost = 0.75 }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(request)
        };
        httpRequest.Headers.Add("xi-api-key", cfg.ApiKey);
        httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("audio/mpeg"));

        var response = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, ct);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(ct);
            logger.LogError("ElevenLabs fel {Status}: {Error}", response.StatusCode, error);
            throw new InvalidOperationException($"ElevenLabs returnerade {(int)response.StatusCode}");
        }

        var audio = await response.Content.ReadAsByteArrayAsync(ct);
        var durationSeconds = EstimateDurationSeconds(text);
        var cost = text.Length / 1000m * cfg.EstimatedCostPerThousandCharsUsd;

        return new TtsResult(audio, durationSeconds, cost);
    }

    private static int EstimateDurationSeconds(string text) =>
        Math.Max(5, (int)Math.Ceiling(text.Length / 12.0));
}