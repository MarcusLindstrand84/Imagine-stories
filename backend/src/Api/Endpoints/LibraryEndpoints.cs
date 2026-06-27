using System.Security.Claims;
using ImagineStories.Api.Extensions;
using ImagineStories.Api.Mapping;
using ImagineStories.Application.Stories;

namespace ImagineStories.Api.Endpoints;

public static class LibraryEndpoints
{
    public static IEndpointRouteBuilder MapLibraryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/library")
            .WithTags("Library")
            .RequireAuthorization();

        group.MapGet("/", async (
            ClaimsPrincipal user,
            IStoryService stories,
            CancellationToken ct) =>
        {
            var items = await stories.ListLibraryAsync(user.GetUserId(), ct);
            return Results.Ok(items.Select(i => i.ToResponse()));
        })
        .WithName("ListLibrary");

        group.MapDelete("/{storyId:guid}", async (
            Guid storyId,
            ClaimsPrincipal user,
            IStoryService stories,
            CancellationToken ct) =>
        {
            await stories.DeleteAsync(user.GetUserId(), storyId, ct);
            return Results.NoContent();
        })
        .WithName("DeleteFromLibrary");

        return app;
    }
}