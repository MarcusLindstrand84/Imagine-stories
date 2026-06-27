namespace ImagineStories.Domain.Enums;

/// <summary>
/// Status för ett bakgrundsjobb — inkluderar dead-letter för permanent misslyckade jobb.
/// </summary>
public enum GenerationJobStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    DeadLetter = 4
}