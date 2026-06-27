namespace ImagineStories.Domain.Enums;

/// <summary>
/// Livscykelstatus för en berättelse — styr vilket steg i genereringsflödet användaren befinner sig i.
/// </summary>
public enum StoryStatus
{
    Draft = 0,
    TextGenerating = 1,
    TextReady = 2,
    TextEditing = 3,
    VoiceSelection = 4,
    AudioGenerating = 5,
    Completed = 6,
    Failed = 7
}