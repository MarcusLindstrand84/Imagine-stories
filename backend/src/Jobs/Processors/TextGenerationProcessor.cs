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
/// Bakgrundsjobb: genererar kapitel via LLM och uppdaterar story-status.
/// </summary>
public class TextGenerationProcessor(
    IAppDbContext db,
    IGenerationJobService jobService,
    ILlmStoryGenerator llm,
    ILogger<TextGenerationProcessor> logger)
{
    [AutomaticRetry(Attempts = 0)]
    public async Task ProcessAsync(Guid jobId)
    {
        var job = await jobService.TryStartAsync(jobId);
        if (job is null)
        {
            logger.LogInformation("Textjobb {JobId} hoppades över (redan körs/klart).", jobId);
            return;
        }

        var story = await db.Stories
            .Include(s => s.Chapters)
            .FirstOrDefaultAsync(s => s.Id == job.StoryId);

        if (story is null)
        {
            await jobService.MarkFailedAsync(jobId, "Story hittades inte.");
            return;
        }

        try
        {
            if (story.Chapters.Count > 0)
            {
                logger.LogInformation("Story {StoryId} har redan kapitel — markerar jobb klart.", story.Id);
                await CompleteAsync(jobId, story);
                return;
            }

            var result = await llm.GenerateAsync(story.Genre, story.PromptUsed, story.TargetLengthMinutes);

            var startTime = 0;
            foreach (var chapter in result.Chapters.OrderBy(c => c.ChapterNumber))
            {
                var duration = EstimateDurationSeconds(chapter.TextContent);
                db.Chapters.Add(new Chapter
                {
                    Id = Guid.NewGuid(),
                    StoryId = story.Id,
                    ChapterNumber = chapter.ChapterNumber,
                    Title = chapter.Title,
                    TextContent = chapter.TextContent,
                    StartTimeSeconds = startTime,
                    DurationSeconds = duration
                });
                startTime += duration;
            }

            if (!string.IsNullOrWhiteSpace(result.Title))
            {
                story.Title = result.Title;
            }

            story.TotalDurationSeconds = startTime;
            TransitionStory(story, StoryStatus.TextReady);
            await db.SaveChangesAsync();

            await jobService.MarkCompletedAsync(jobId, result.EstimatedCostUsd);
            logger.LogInformation("Textgenerering klar för story {StoryId}, kostnad ~{Cost:F4} USD",
                story.Id, result.EstimatedCostUsd);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Textgenerering misslyckades för jobb {JobId}", jobId);
            await jobService.MarkFailedAsync(jobId, ex.Message);
            await FailStoryAsync(story);
        }
    }

    private async Task CompleteAsync(Guid jobId, Story story)
    {
        TransitionStory(story, StoryStatus.TextReady);
        await db.SaveChangesAsync();
        await jobService.MarkCompletedAsync(jobId);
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

    private static int EstimateDurationSeconds(string text) =>
        Math.Max(10, (int)Math.Ceiling(text.Length / 12.0));
}