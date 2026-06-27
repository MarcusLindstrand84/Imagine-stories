namespace ImagineStories.Api.Contracts.Responses;

public record VoiceProfileResponse(
    Guid Id,
    string Name,
    string Provider,
    string Language);