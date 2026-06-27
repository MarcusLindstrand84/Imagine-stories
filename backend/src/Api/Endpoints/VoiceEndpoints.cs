using ImagineStories.Api.Contracts.Responses;
using ImagineStories.Application.Voices;

namespace ImagineStories.Api.Endpoints;

public static class VoiceEndpoints
{
    public static IEndpointRouteBuilder MapVoiceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/voices")
            .WithTags("Voices")
            .RequireAuthorization();

        group.MapGet("/", async (IVoiceService voices, CancellationToken ct) =>
        {
            var items = await voices.ListActiveAsync(ct);
            return Results.Ok(items.Select(v => new VoiceProfileResponse(v.Id, v.Name, v.Provider, v.Language)));
        })
        .WithName("ListVoices");

        return app;
    }
}