namespace ImagineStories.Api.Contracts.Responses;

public record AuthResponse(
    Guid UserId,
    string Email,
    string AccessToken,
    int CreditsRemaining);