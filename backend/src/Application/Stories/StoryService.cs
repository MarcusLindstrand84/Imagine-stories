using ImagineStories.Application.Common;
using ImagineStories.Application.Common.Exceptions;
using ImagineStories.Application.Jobs;
using ImagineStories.Application.Options;
using ImagineStories.Application.Stories.Models;
using ImagineStories.Domain.Entities;
using ImagineStories.Domain.Enums;
using ImagineStories.Domain.StateMachines;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ImagineStories.Application.Stories;

public class StoryService(
    IAppDbContext db,
    IGenerationJobService jobService,
    IBackgroundJobScheduler jobScheduler,
    IOptions<GenerationOptions> generationOptions,
    IOptions<CreditsOptions> creditsOptions) : IStoryService
{
    private readonly GenerationOptions _generationOptions = generationOptions.Value;
    private readonly CreditsOptions _creditsOptions = creditsOptions.Value;

    public async Task<(StoryDetailDto Story, Guid TextJobId)> CreateAsync(
        CreateStoryCommand command,
        CancellationToken ct = default)
    {
        StoryValidator.ValidateCreate(command.Title, command.Prompt, command.TargetLengthMinutes, _generationOptions);

        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == command.UserId, ct)
            ?? throw new NotFoundException("Användaren hittades inte.");

        if (user.CreditsRemaining < _creditsOptions.TextGenerationCost)
        {
            throw new ValidationException("Otillräckliga krediter för textgenerering.");
        }

        var now = DateTimeOffset.UtcNow;
        var story = new Story
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            Title = command.Title.Trim(),
            Genre = command.Genre,
            PromptUsed = command.Prompt.Trim(),
            TargetLengthMinutes = command.TargetLengthMinutes,
            Status = StoryStatus.Draft,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Stories.Add(story);
        TransitionStory(story, StoryStatus.TextGenerating);
        user.CreditsRemaining -= _creditsOptions.TextGenerationCost;

        await db.SaveChangesAsync(ct);

        var job = await jobService.EnqueueAsync(story.Id, GenerationJobType.TextGeneration, ct);
        jobScheduler.ScheduleTextGeneration(job.Id);
        return (await MapDetailAsync(story.Id, ct), job.Id);
    }

    public async Task<StoryDetailDto> GetAsync(Guid userId, Guid storyId, CancellationToken ct = default)
    {
        await EnsureOwnershipAsync(userId, storyId, ct);
        return await MapDetailAsync(storyId, ct);
    }

    public async Task<StoryStatusDto> GetStatusAsync(Guid userId, Guid storyId, CancellationToken ct = default)
    {
        var story = await GetOwnedStoryAsync(userId, storyId, ct);
        var jobs = await jobService.GetByStoryAsync(storyId, ct);
        return new StoryStatusDto(story.Id, story.Status, jobs.Select(MapJob).ToList());
    }

    public async Task<StoryDetailDto> UpdateChaptersAsync(
        UpdateChaptersCommand command,
        CancellationToken ct = default)
    {
        var story = await GetOwnedStoryAsync(command.UserId, command.StoryId, ct);

        if (story.Status is not (StoryStatus.TextReady or StoryStatus.TextEditing))
        {
            throw new ConflictException("Kapitel kan bara redigeras när texten är klar eller under redigering.");
        }

        var chapters = await db.Chapters
            .Where(c => c.StoryId == command.StoryId)
            .ToListAsync(ct);

        foreach (var update in command.Chapters)
        {
            StoryValidator.ValidateChapterUpdate(update.Title, update.TextContent);

            var chapter = chapters.FirstOrDefault(c => c.Id == update.ChapterId)
                ?? throw new NotFoundException($"Kapitel {update.ChapterId} hittades inte.");

            chapter.Title = update.Title.Trim();
            chapter.TextContent = update.TextContent.Trim();
        }

        if (story.Status == StoryStatus.TextReady)
        {
            TransitionStory(story, StoryStatus.TextEditing);
        }

        story.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return await MapDetailAsync(story.Id, ct);
    }

    public async Task<(StoryDetailDto Story, Guid AudioJobId)> StartAudioGenerationAsync(
        GenerateAudioCommand command,
        CancellationToken ct = default)
    {
        var story = await GetOwnedStoryAsync(command.UserId, command.StoryId, ct);

        if (story.Status is not (StoryStatus.TextReady or StoryStatus.TextEditing or StoryStatus.VoiceSelection))
        {
            throw new ConflictException("Ljudgenerering kräver att texten är klar och granskad.");
        }

        if (!await db.Chapters.AnyAsync(c => c.StoryId == story.Id, ct))
        {
            throw new ConflictException("Berättelsen har inga kapitel att generera ljud för.");
        }

        var voice = await db.VoiceProfiles.FirstOrDefaultAsync(
            v => v.Id == command.VoiceProfileId && v.IsActive, ct)
            ?? throw new NotFoundException("Röstprofilen hittades inte eller är inaktiv.");

        var user = await db.Users.FirstAsync(u => u.Id == command.UserId, ct);
        var estimatedCost = story.TargetLengthMinutes * _creditsOptions.AudioGenerationCostPerMinute;

        if (user.CreditsRemaining < estimatedCost)
        {
            throw new ValidationException($"Otillräckliga krediter. Behöver ca {estimatedCost}, har {user.CreditsRemaining}.");
        }

        user.CreditsRemaining -= estimatedCost;

        if (story.Status != StoryStatus.VoiceSelection)
        {
            TransitionStory(story, StoryStatus.VoiceSelection);
        }

        TransitionStory(story, StoryStatus.AudioGenerating);
        story.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);

        var job = await jobService.EnqueueAsync(story.Id, GenerationJobType.AudioGeneration, ct);
        jobScheduler.ScheduleAudioGeneration(job.Id, command.VoiceProfileId);
        return (await MapDetailAsync(story.Id, ct), job.Id);
    }

    public async Task<IReadOnlyList<StorySummaryDto>> ListLibraryAsync(Guid userId, CancellationToken ct = default)
    {
        // SQLite stödjer inte ORDER BY på DateTimeOffset — sortera i minnet efter hämtning.
        var stories = await db.Stories
            .Where(s => s.UserId == userId)
            .Select(s => new StorySummaryDto(
                s.Id,
                s.Title,
                s.Genre,
                s.Status,
                s.TargetLengthMinutes,
                s.TotalDurationSeconds,
                s.CreatedAt,
                s.UpdatedAt))
            .ToListAsync(ct);

        return stories.OrderByDescending(s => s.UpdatedAt).ToList();
    }

    public async Task DeleteAsync(Guid userId, Guid storyId, CancellationToken ct = default)
    {
        var story = await GetOwnedStoryAsync(userId, storyId, ct);
        db.Stories.Remove(story);
        await db.SaveChangesAsync(ct);
    }

    private async Task EnsureOwnershipAsync(Guid userId, Guid storyId, CancellationToken ct)
    {
        _ = await GetOwnedStoryAsync(userId, storyId, ct);
    }

    private async Task<Story> GetOwnedStoryAsync(Guid userId, Guid storyId, CancellationToken ct)
    {
        var story = await db.Stories.FirstOrDefaultAsync(s => s.Id == storyId, ct);
        if (story is null)
        {
            throw new NotFoundException($"Story {storyId} hittades inte.");
        }

        if (story.UserId != userId)
        {
            throw new ForbiddenException("Du har inte åtkomst till denna berättelse.");
        }

        return story;
    }

    private async Task<StoryDetailDto> MapDetailAsync(Guid storyId, CancellationToken ct)
    {
        var story = await db.Stories
            .AsNoTracking()
            .FirstAsync(s => s.Id == storyId, ct);

        var chapters = await db.Chapters
            .AsNoTracking()
            .Where(c => c.StoryId == storyId)
            .OrderBy(c => c.ChapterNumber)
            .Select(c => new ChapterDto(
                c.Id, c.ChapterNumber, c.Title, c.TextContent, c.StartTimeSeconds, c.DurationSeconds))
            .ToListAsync(ct);

        var audioAssets = await db.AudioAssets
            .AsNoTracking()
            .Where(a => a.StoryId == storyId)
            .Select(a => new AudioAssetDto(a.Id, a.ChapterId, a.PublicUrl, a.DurationSeconds, a.VoiceIdUsed))
            .ToListAsync(ct);

        var jobs = (await jobService.GetByStoryAsync(storyId, ct)).Select(MapJob).ToList();

        return new StoryDetailDto(
            story.Id,
            story.Title,
            story.Genre,
            story.PromptUsed,
            story.Status,
            story.TargetLengthMinutes,
            story.TotalDurationSeconds,
            story.CreatedAt,
            story.UpdatedAt,
            chapters,
            audioAssets,
            jobs);
    }

    private static GenerationJobDto MapJob(GenerationJob job) =>
        new(
            job.Id,
            job.JobType,
            job.Status,
            job.AttemptCount,
            job.LastError,
            job.StartedAt,
            job.CompletedAt,
            job.CostEstimateUsd);

    private static void TransitionStory(Story story, StoryStatus to)
    {
        StoryStatusTransitions.ValidateTransition(story.Status, to);
        story.Status = to;
        story.UpdatedAt = DateTimeOffset.UtcNow;
    }
}