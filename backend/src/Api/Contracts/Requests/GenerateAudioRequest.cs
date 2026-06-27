namespace ImagineStories.Api.Contracts.Requests;

/// <summary>
/// Begäran om att starta ljudgenerering med vald röst.
/// </summary>
public record GenerateAudioRequest(Guid VoiceProfileId);