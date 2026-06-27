namespace ImagineStories.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", () => Results.Ok(new
        {
            service = "imagine-stories-api",
            status = "running",
            health = "/health",
            openapi = "/openapi/v1.json"
        }))
            .WithName("Root")
            .WithTags("Health")
            .AllowAnonymous();

        app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "imagine-stories-api" }))
            .WithName("HealthCheck")
            .WithTags("Health")
            .AllowAnonymous();

        return app;
    }
}