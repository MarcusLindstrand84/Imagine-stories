namespace ImagineStories.Application.Auth.Models;

public record RegisterCommand(string Email, string Password);

public record LoginCommand(string Email, string Password);

public record AuthResultDto(
    Guid UserId,
    string Email,
    string AccessToken,
    int CreditsRemaining);