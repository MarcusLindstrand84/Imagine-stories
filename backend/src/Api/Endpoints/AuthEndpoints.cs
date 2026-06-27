using ImagineStories.Api.Contracts.Requests;
using ImagineStories.Api.Contracts.Responses;
using ImagineStories.Application.Auth;
using ImagineStories.Application.Auth.Models;

namespace ImagineStories.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Auth");

        group.MapPost("/register", async (RegisterRequest request, IAuthService auth, CancellationToken ct) =>
        {
            var result = await auth.RegisterAsync(
                new RegisterCommand(request.Email, request.Password), ct);
            return Results.Ok(ToResponse(result));
        })
        .WithName("Register")
        .AllowAnonymous();

        group.MapPost("/login", async (LoginRequest request, IAuthService auth, CancellationToken ct) =>
        {
            var result = await auth.LoginAsync(
                new LoginCommand(request.Email, request.Password), ct);
            return Results.Ok(ToResponse(result));
        })
        .WithName("Login")
        .AllowAnonymous();

        group.MapPost("/refresh", () => Results.StatusCode(StatusCodes.Status501NotImplemented))
            .WithName("RefreshToken")
            .AllowAnonymous();

        return app;
    }

    private static AuthResponse ToResponse(AuthResultDto dto) =>
        new(dto.UserId, dto.Email, dto.AccessToken, dto.CreditsRemaining);
}