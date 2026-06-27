using ImagineStories.Api.Contracts.Responses;
using ImagineStories.Domain.Enums;

namespace ImagineStories.Api.Endpoints;

/// <summary>
/// Tillgängliga genrer med fördefinierade system prompts.
/// </summary>
public static class GenreEndpoints
{
    private static readonly IReadOnlyList<GenreResponse> Genres =
    [
        new("Fantasy", "Fantasy", "Magiska världar, äventyr och hjältemod"),
        new("SciFi", "Science Fiction", "Framtid, teknik och rymd"),
        new("Mystery", "Mystery", "Deckare, ledtrådar och upplösning"),
        new("Romance", "Romance", "Kärlek, relationer och känslor"),
        new("Horror", "Horror", "Spänning, skräck och atmosfär")
    ];

    public static IEndpointRouteBuilder MapGenreEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/genres")
            .WithTags("Genres")
            .RequireAuthorization();

        group.MapGet("/", () => Results.Ok(Genres))
            .WithName("ListGenres");

        group.MapGet("/{genre}", (StoryGenre genre) =>
        {
            var match = Genres.FirstOrDefault(g =>
                string.Equals(g.Id, genre.ToString(), StringComparison.OrdinalIgnoreCase));

            return match is null ? Results.NotFound() : Results.Ok(match);
        })
        .WithName("GetGenre");

        return app;
    }
}