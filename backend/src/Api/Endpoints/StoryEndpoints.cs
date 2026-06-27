using System.Security.Claims;
using ImagineStories.Api.Contracts.Requests;
using ImagineStories.Api.Extensions;
using ImagineStories.Api.Mapping;
using ImagineStories.Application.Stories;
using ImagineStories.Application.Stories.Models;

namespace ImagineStories.Api.Endpoints;

public static class StoryEndpoints
{
    public static IEndpointRouteBuilder MapStoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stories")
            .WithTags("Stories")
            .RequireAuthorization();

        group.MapPost("/", async (
            CreateStoryRequest request,
            ClaimsPrincipal user,
            IStoryService stories,
            CancellationToken ct) =>
        {
            var (story, jobId) = await stories.CreateAsync(
                new CreateStoryCommand(
                    user.GetUserId(),
                    request.Title,
                    request.Genre,
                    request.Prompt,
                    request.TargetLengthMinutes), ct);

            return Results.Created($"/api/stories/{story.Id}", new
            {
                story = story.ToResponse(),
                textJobId = jobId
            });
        })
        .WithName("CreateStory");

        group.MapGet("/{storyId:guid}", async (
            Guid storyId,
            ClaimsPrincipal user,
            IStoryService stories,
            CancellationToken ct) =>
        {
            var story = await stories.GetAsync(user.GetUserId(), storyId, ct);
            return Results.Ok(story.ToResponse());
        })
        .WithName("GetStory");

        group.MapPut("/{storyId:guid}/chapters", async (
            Guid storyId,
            UpdateChaptersRequest request,
            ClaimsPrincipal user,
            IStoryService stories,
            CancellationToken ct) =>
        {
            var story = await stories.UpdateChaptersAsync(
                new UpdateChaptersCommand(
                    user.GetUserId(),
                    storyId,
                    request.Chapters.Select(c => new ChapterUpdateItem(c.ChapterId, c.Title, c.TextContent)).ToList()),
                ct);
            return Results.Ok(story.ToResponse());
        })
        .WithName("UpdateChapters");

        group.MapPost("/{storyId:guid}/generate-audio", async (
            Guid storyId,
            GenerateAudioRequest request,
            ClaimsPrincipal user,
            IStoryService stories,
            CancellationToken ct) =>
        {
            var (story, jobId) = await stories.StartAudioGenerationAsync(
                new GenerateAudioCommand(user.GetUserId(), storyId, request.VoiceProfileId), ct);

            return Results.Accepted($"/api/stories/{storyId}/status", new
            {
                story = story.ToResponse(),
                audioJobId = jobId
            });
        })
        .WithName("GenerateAudio");

        group.MapGet("/{storyId:guid}/status", async (
            Guid storyId,
            ClaimsPrincipal user,
            IStoryService stories,
            CancellationToken ct) =>
        {
            var status = await stories.GetStatusAsync(user.GetUserId(), storyId, ct);
            return Results.Ok(status.ToResponse());
        })
        .WithName("GetStoryStatus");

        return app;
    }
}