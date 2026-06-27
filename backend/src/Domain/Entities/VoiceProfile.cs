namespace ImagineStories.Domain.Entities;

/// <summary>
/// Tillgänglig TTS-röst som användaren kan välja vid ljudgenerering.
/// </summary>
public class VoiceProfile
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Provider { get; set; }

    public required string VoiceId { get; set; }

    public required string Language { get; set; }

    public bool IsActive { get; set; }
}