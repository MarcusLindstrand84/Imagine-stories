namespace ImagineStories.Application.Jobs;

/// <summary>
/// Schemalägger Hangfire-bakgrundsjobb efter att GenerationJob skapats.
/// </summary>
public interface IBackgroundJobScheduler
{
    void ScheduleTextGeneration(Guid jobId);

    void ScheduleAudioGeneration(Guid jobId, Guid voiceProfileId);
}