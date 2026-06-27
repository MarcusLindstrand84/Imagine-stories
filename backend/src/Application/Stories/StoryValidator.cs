using ImagineStories.Application.Common.Exceptions;
using ImagineStories.Application.Options;

namespace ImagineStories.Application.Stories;

public static class StoryValidator
{
    public static void ValidateCreate(string title, string prompt, int targetLengthMinutes, GenerationOptions options)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationException("Titel krävs.");
        }

        if (title.Length > 256)
        {
            throw new ValidationException("Titel får max vara 256 tecken.");
        }

        if (string.IsNullOrWhiteSpace(prompt))
        {
            throw new ValidationException("Prompt krävs.");
        }

        if (prompt.Length > options.MaxPromptLength)
        {
            throw new ValidationException($"Prompt får max vara {options.MaxPromptLength} tecken.");
        }

        if (targetLengthMinutes < options.MinTargetLengthMinutes ||
            targetLengthMinutes > options.MaxTargetLengthMinutes)
        {
            throw new ValidationException(
                $"Mållängd måste vara mellan {options.MinTargetLengthMinutes} och {options.MaxTargetLengthMinutes} minuter.");
        }
    }

    public static void ValidateChapterUpdate(string title, string textContent)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationException("Kapiteltitel krävs.");
        }

        if (string.IsNullOrWhiteSpace(textContent))
        {
            throw new ValidationException("Kapiteltext krävs.");
        }

        if (textContent.Length > 50_000)
        {
            throw new ValidationException("Kapiteltext är för lång.");
        }
    }
}