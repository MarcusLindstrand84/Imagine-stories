using ImagineStories.Application.Common;
using ImagineStories.Application.Common.Exceptions;
using ImagineStories.Application.Options;
using ImagineStories.Domain.Entities;
using ImagineStories.Domain.Enums;
using ImagineStories.Domain.StateMachines;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ImagineStories.Application.Jobs;

public class GenerationJobService(
    IAppDbContext db,
    IOptions<GenerationOptions> options) : IGenerationJobService
{
    private readonly GenerationOptions _options = options.Value;

    public async Task<GenerationJob> EnqueueAsync(
        Guid storyId,
        GenerationJobType jobType,
        CancellationToken ct = default)
    {
        var storyExists = await db.Stories.AnyAsync(s => s.Id == storyId, ct);
        if (!storyExists)
        {
            throw new NotFoundException($"Story {storyId} hittades inte.");
        }

        var existing = await db.GenerationJobs
            .FirstOrDefaultAsync(j => j.StoryId == storyId && j.JobType == jobType, ct);

        if (existing is not null)
        {
            return existing.Status switch
            {
                GenerationJobStatus.Pending or GenerationJobStatus.Running => existing,
                GenerationJobStatus.Completed => throw new ConflictException(
                    $"Jobbet {jobType} för story {storyId} är redan slutfört."),
                GenerationJobStatus.Failed => await ResetJobAsync(existing, ct: ct),
                GenerationJobStatus.DeadLetter => await ResetJobAsync(existing, resetAttempts: true, ct: ct),
                _ => existing
            };
        }

        var job = new GenerationJob
        {
            Id = Guid.NewGuid(),
            StoryId = storyId,
            JobType = jobType,
            Status = GenerationJobStatus.Pending,
            AttemptCount = 0,
            CostEstimateUsd = 0m
        };

        db.GenerationJobs.Add(job);
        await db.SaveChangesAsync(ct);
        return job;
    }

    public async Task<GenerationJob?> TryStartAsync(Guid jobId, CancellationToken ct = default)
    {
        var job = await db.GenerationJobs.FirstOrDefaultAsync(j => j.Id == jobId, ct);
        if (job is null)
        {
            return null;
        }

        if (job.Status == GenerationJobStatus.Running)
        {
            return job;
        }

        if (job.Status != GenerationJobStatus.Pending)
        {
            return null;
        }

        Transition(job, GenerationJobStatus.Running);
        job.StartedAt = DateTimeOffset.UtcNow;
        job.AttemptCount++;
        await db.SaveChangesAsync(ct);
        return job;
    }

    public async Task<GenerationJob> MarkCompletedAsync(
        Guid jobId,
        decimal? additionalCostUsd = null,
        CancellationToken ct = default)
    {
        var job = await GetJobOrThrow(jobId, ct);

        if (job.Status == GenerationJobStatus.Completed)
        {
            return job;
        }

        Transition(job, GenerationJobStatus.Completed);
        job.CompletedAt = DateTimeOffset.UtcNow;
        job.LastError = null;

        if (additionalCostUsd.HasValue)
        {
            job.CostEstimateUsd += additionalCostUsd.Value;
        }

        await db.SaveChangesAsync(ct);
        return job;
    }

    public async Task<GenerationJob> MarkFailedAsync(
        Guid jobId,
        string error,
        CancellationToken ct = default)
    {
        var job = await GetJobOrThrow(jobId, ct);

        if (job.Status is GenerationJobStatus.Completed or GenerationJobStatus.DeadLetter)
        {
            return job;
        }

        job.LastError = Truncate(error, 4000);

        if (GenerationJobStatusTransitions.ShouldMoveToDeadLetter(job.AttemptCount, _options.MaxJobAttempts))
        {
            Transition(job, GenerationJobStatus.DeadLetter);
        }
        else
        {
            Transition(job, GenerationJobStatus.Failed);
        }

        await db.SaveChangesAsync(ct);
        return job;
    }

    public Task<GenerationJob?> GetByStoryAsync(
        Guid storyId,
        GenerationJobType jobType,
        CancellationToken ct = default) =>
        db.GenerationJobs.FirstOrDefaultAsync(j => j.StoryId == storyId && j.JobType == jobType, ct);

    public async Task<IReadOnlyList<GenerationJob>> GetByStoryAsync(
        Guid storyId,
        CancellationToken ct = default) =>
        await db.GenerationJobs
            .Where(j => j.StoryId == storyId)
            .OrderBy(j => j.JobType)
            .ToListAsync(ct);

    private async Task<GenerationJob> ResetJobAsync(
        GenerationJob job,
        bool resetAttempts = false,
        CancellationToken ct = default)
    {
        Transition(job, GenerationJobStatus.Pending);
        job.LastError = null;
        job.StartedAt = null;
        job.CompletedAt = null;
        job.ExternalJobId = null;

        if (resetAttempts)
        {
            job.AttemptCount = 0;
        }

        await db.SaveChangesAsync(ct);
        return job;
    }

    private async Task<GenerationJob> GetJobOrThrow(Guid jobId, CancellationToken ct)
    {
        var job = await db.GenerationJobs.FirstOrDefaultAsync(j => j.Id == jobId, ct);
        if (job is null)
        {
            throw new NotFoundException($"GenerationJob {jobId} hittades inte.");
        }

        return job;
    }

    private static void Transition(GenerationJob job, GenerationJobStatus to)
    {
        GenerationJobStatusTransitions.ValidateTransition(job.Status, to);
        job.Status = to;
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}