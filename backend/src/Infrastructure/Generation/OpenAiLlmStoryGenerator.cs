using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ImagineStories.Application.Generation;
using ImagineStories.Application.Generation.Models;
using ImagineStories.Application.Options;
using ImagineStories.Domain.Constants;
using ImagineStories.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImagineStories.Infrastructure.Generation;

/// <summary>
/// OpenAI-kompatibel LLM med structured JSON output.
/// </summary>
public class OpenAiLlmStoryGenerator(
    HttpClient httpClient,
    IOptions<LlmOptions> options,
    ILogger<OpenAiLlmStoryGenerator> logger) : ILlmStoryGenerator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<GeneratedStoryResult> GenerateAsync(
        StoryGenre genre,
        string userPrompt,
        int targetLengthMinutes,
        CancellationToken ct = default)
    {
        var llm = options.Value;
        var systemPrompt = $"""
            {GenreSystemPrompts.Get(genre)}
            Skriv en kort ljudbok på svenska, ca {targetLengthMinutes} minuter vid uppläsning.
            Dela upp i 3–6 kapitel. Svara ENDAST med giltig JSON enligt schema.
            """;

        var request = new
        {
            model = llm.Model,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            response_format = new
            {
                type = "json_schema",
                json_schema = new
                {
                    name = "story_response",
                    strict = true,
                    schema = new
                    {
                        type = "object",
                        additionalProperties = false,
                        properties = new
                        {
                            title = new { type = "string" },
                            chapters = new
                            {
                                type = "array",
                                items = new
                                {
                                    type = "object",
                                    additionalProperties = false,
                                    properties = new
                                    {
                                        chapterNumber = new { type = "integer" },
                                        title = new { type = "string" },
                                        textContent = new { type = "string" }
                                    },
                                    required = new[] { "chapterNumber", "title", "textContent" }
                                }
                            }
                        },
                        required = new[] { "title", "chapters" }
                    }
                }
            }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{llm.BaseUrl.TrimEnd('/')}/chat/completions")
        {
            Content = JsonContent.Create(request)
        };
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", llm.ApiKey);

        var response = await httpClient.SendAsync(httpRequest, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("LLM API fel {Status}: {Body}", response.StatusCode, body);
            throw new InvalidOperationException($"LLM API returnerade {(int)response.StatusCode}");
        }

        var completion = JsonSerializer.Deserialize<ChatCompletionResponse>(body, JsonOptions)
            ?? throw new InvalidOperationException("Kunde inte tolka LLM-svar.");

        var content = completion.Choices?.FirstOrDefault()?.Message?.Content
            ?? throw new InvalidOperationException("LLM returnerade tomt svar.");

        var parsed = JsonSerializer.Deserialize<LlmStoryPayload>(content, JsonOptions)
            ?? throw new InvalidOperationException("Kunde inte tolka LLM JSON.");

        if (parsed.Chapters.Count == 0)
        {
            throw new InvalidOperationException("LLM returnerade inga kapitel.");
        }

        var chapters = parsed.Chapters
            .OrderBy(c => c.ChapterNumber)
            .Select(c => new GeneratedChapter(c.ChapterNumber, c.Title, c.TextContent))
            .ToList();

        return new GeneratedStoryResult(parsed.Title, chapters, llm.EstimatedCostPerGenerationUsd);
    }

    private sealed class ChatCompletionResponse
    {
        public List<Choice>? Choices { get; set; }
    }

    private sealed class Choice
    {
        public Message? Message { get; set; }
    }

    private sealed class Message
    {
        public string? Content { get; set; }
    }

    private sealed class LlmStoryPayload
    {
        public string Title { get; set; } = string.Empty;

        public List<LlmChapterPayload> Chapters { get; set; } = [];
    }

    private sealed class LlmChapterPayload
    {
        [JsonPropertyName("chapterNumber")]
        public int ChapterNumber { get; set; }

        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("textContent")]
        public string TextContent { get; set; } = string.Empty;
    }
}