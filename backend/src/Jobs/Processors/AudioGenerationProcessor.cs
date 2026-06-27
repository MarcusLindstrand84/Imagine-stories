using Hangfire;
using ImagineStories.Application.Common;
using ImagineStories.Application.Generation;
using ImagineStories.Application.Jobs;
using ImagineStories.Domain.Entities;
using ImagineStories.Domain.Enums;
using ImagineStories.Domain.StateMachines;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ImagineStories.Jobs.Processors;

/// <summary>
/// Bakgrundsjobb: genererar ljud per kapitel via ElevenLabs och lagrar filer.
/// </summary>
public class AudioGenerationProcessor(
    IAppDbContext db,
    IGenerationJobService jobService,
    ITtsService tts,
    IAudioStorageService storage,
    ILogger<AudioGenerationProcessor> logger)
{
    [AutomaticRetry(Attempts = 0)]
    public async Task ProcessAsync(Guid jobId, Guid voiceProfileId)
    {
        var job = await jobService.TryStartAsync(jobId);
        if (job is null)
        {
            logger.LogInformation("Ljudjobb {JobId} hoppades över (redan körs/klart).", jobId);
            return;
        }

        var story = await db.Stories.FirstOrDefaultAsync(s => s.Id == job.StoryId);
        if (story is null)
        {
            await jobService.MarkFailedAsync(jobId, "Story hittades inte.");
            return;
        }

        var voice = await db.VoiceProfiles.FirstOrDefaultAsync(v => v.Id == voiceProfileId && v.IsActive);
        if (voice is null)
        {
            await jobService.MarkFailedAsync(jobId, "Röstprofil hittades inte.");
            await FailStoryAsync(story);
            return;
        }

        try
        {
            var chapters = await db.Chapters
                .Where(c => c.StoryId == story.Id)
                .OrderBy(c => c.ChapterNumber)
                .ToListAsync();

            if (chapters.Count == 0)
            {
                throw new InvalidOperationException("Inga kapitel att generera ljud för.");
            }

            var existingAssets = await db.AudioAssets
                .Where(a => a.StoryId == story.Id)
                .ToListAsync();

            decimal totalCost = 0m;
            var startTime = 0;

            foreach (var chapter in chapters)
            {
                var existing = existingAssets.FirstOrDefault(a => a.ChapterId == chapter.Id);
                if (existing is not null)
                {
                    startTime += existing.DurationSeconds;
                    continue;
                }

                var ttsResult = await tts.SynthesizeChapterAsync(voice.VoiceId, chapter.TextContent);
                var stored = await storage.StoreAsync(story.Id, chapter.Id, ttsResult.AudioData);

                db.AudioAssets.Add(new AudioAsset
                {
                    Id = Guid.NewGuid(),
                    ChapterId = chapter.Id,
                    StoryId = story.Id,
                    StorageProvider = stored.Provider,
                    StorageKey = stored.StorageKey,
                    PublicUrl = stored.PublicUrl,
                    DurationSeconds = ttsResult.DurationSeconds,
                    FileSizeBytes = stored.FileSizeBytes,
                    VoiceIdUsed = voice.VoiceId,
                    GeneratedAt = DateTimeOffset.UtcNow
                });

                chapter.StartTimeSeconds = startTime;
                chapter.DurationSeconds = ttsResult.DurationSeconds;
                startTime += ttsResult.DurationSeconds;
                totalCost += ttsResult.EstimatedCostUsd;
            }

            story.TotalDurationSeconds = startTime;
            TransitionStory(story, StoryStatus.Completed);
            await db.SaveChangesAsync();

            await jobService.MarkCompletedAsync(jobId, totalCost);
            logger.LogInformation("Ljudgenerering klar för story {StoryId}, kostnad ~{Cost:F4} USD",
                story.Id, totalCost);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ljudgenerering misslyckades för jobb {JobId}", jobId);
            await jobService.MarkFailedAsync(jobId, ex.Message);
            await FailStoryAsync(story);
        }
    }

    private async Task FailStoryAsync(Story story)
    {
        if (StoryStatusTransitions.CanTransition(story.Status, StoryStatus.Failed))
        {
            story.Status = StoryStatus.Failed;
            story.UpdatedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync();
        }
    }

    private static void TransitionStory(Story story, StoryStatus to)
    {
        StoryStatusTransitions.ValidateTransition(story.Status, to);
        story.Status = to;
        story.UpdatedAt = DateTimeOffset.UtcNow;
    }
}