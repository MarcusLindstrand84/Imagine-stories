using Hangfire;
using ImagineStories.Application.Jobs;
using ImagineStories.Jobs.Processors;

namespace ImagineStories.Jobs.Scheduling;

public class HangfireJobScheduler : IBackgroundJobScheduler
{
    public void ScheduleTextGeneration(Guid jobId) =>
        BackgroundJob.Enqueue<TextGenerationProcessor>(p => p.ProcessAsync(jobId));

    public void ScheduleAudioGeneration(Guid jobId, Guid voiceProfileId) =>
        BackgroundJob.Enqueue<AudioGenerationProcessor>(p => p.ProcessAsync(jobId, voiceProfileId));
}