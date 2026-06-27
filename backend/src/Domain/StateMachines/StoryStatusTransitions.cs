using ImagineStories.Domain.Enums;

namespace ImagineStories.Domain.StateMachines;

/// <summary>
/// Tillåtna övergångar i berättelsens livscykel.
/// Flöde: Draft → TextGenerating → TextReady → TextEditing → VoiceSelection → AudioGenerating → Completed
/// </summary>
public static class StoryStatusTransitions
{
    private static readonly IReadOnlyDictionary<StoryStatus, HashSet<StoryStatus>> AllowedTransitions =
        new Dictionary<StoryStatus, HashSet<StoryStatus>>
        {
            [StoryStatus.Draft] = [StoryStatus.TextGenerating, StoryStatus.Failed],
            [StoryStatus.TextGenerating] = [StoryStatus.TextReady, StoryStatus.Failed],
            [StoryStatus.TextReady] = [StoryStatus.TextEditing, StoryStatus.VoiceSelection, StoryStatus.Failed],
            [StoryStatus.TextEditing] = [StoryStatus.VoiceSelection, StoryStatus.TextReady, StoryStatus.Failed],
            [StoryStatus.VoiceSelection] = [StoryStatus.AudioGenerating, StoryStatus.TextEditing, StoryStatus.Failed],
            [StoryStatus.AudioGenerating] = [StoryStatus.Completed, StoryStatus.Failed],
            [StoryStatus.Completed] = [],
            [StoryStatus.Failed] = [StoryStatus.Draft, StoryStatus.TextGenerating, StoryStatus.AudioGenerating]
        };

    public static bool CanTransition(StoryStatus from, StoryStatus to) =>
        AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void ValidateTransition(StoryStatus from, StoryStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new InvalidOperationException(
                $"Ogiltig statusövergång för Story: {from} → {to}");
        }
    }
}