using ImagineStories.Domain.Enums;

namespace ImagineStories.Domain.StateMachines;

/// <summary>
/// Tillåtna övergångar för bakgrundsjobb — stödjer retry och dead-letter.
/// </summary>
public static class GenerationJobStatusTransitions
{
    private static readonly IReadOnlyDictionary<GenerationJobStatus, HashSet<GenerationJobStatus>> AllowedTransitions =
        new Dictionary<GenerationJobStatus, HashSet<GenerationJobStatus>>
        {
            [GenerationJobStatus.Pending] = [GenerationJobStatus.Running, GenerationJobStatus.DeadLetter],
            [GenerationJobStatus.Running] = [GenerationJobStatus.Completed, GenerationJobStatus.Failed],
            [GenerationJobStatus.Failed] = [GenerationJobStatus.Pending, GenerationJobStatus.Running, GenerationJobStatus.DeadLetter],
            [GenerationJobStatus.Completed] = [],
            [GenerationJobStatus.DeadLetter] = [GenerationJobStatus.Pending]
        };

    public static bool CanTransition(GenerationJobStatus from, GenerationJobStatus to) =>
        AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void ValidateTransition(GenerationJobStatus from, GenerationJobStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new InvalidOperationException(
                $"Ogiltig statusövergång för GenerationJob: {from} → {to}");
        }
    }

    /// <summary>
    /// Avgör om ett misslyckat jobb ska flyttas till dead-letter baserat på antal försök.
    /// </summary>
    public static bool ShouldMoveToDeadLetter(int attemptCount, int maxAttempts) =>
        attemptCount >= maxAttempts;
}