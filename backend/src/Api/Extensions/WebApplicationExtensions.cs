using ImagineStories.Api.Endpoints;

namespace ImagineStories.Api.Extensions;

/// <summary>
/// Central registrering av alla API-endpoint-grupper.
/// </summary>
public static class WebApplicationExtensions
{
    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapHealthEndpoints();
        app.MapAuthEndpoints();
        app.MapGenreEndpoints();
        app.MapStoryEndpoints();
        app.MapVoiceEndpoints();
        app.MapLibraryEndpoints();

        return app;
    }
}