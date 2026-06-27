namespace ImagineStories.Application.Voices;

public record VoiceProfileDto(Guid Id, string Name, string Provider, string Language);

public interface IVoiceService
{
    Task<IReadOnlyList<VoiceProfileDto>> ListActiveAsync(CancellationToken ct = default);
}