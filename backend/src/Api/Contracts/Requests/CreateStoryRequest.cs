using ImagineStories.Domain.Enums;

namespace ImagineStories.Api.Contracts.Requests;

/// <summary>
/// Begäran om att skapa en ny berättelse från prompt.
/// </summary>
public record CreateStoryRequest(
    string Title,
    StoryGenre Genre,
    string Prompt,
    int TargetLengthMinutes);