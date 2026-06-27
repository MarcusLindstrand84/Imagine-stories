using ImagineStories.Domain.Enums;

namespace ImagineStories.Domain.Entities;

/// <summary>
/// Registrerad användare med kreditbalans och prenumerationsnivå.
/// </summary>
public class User
{
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public SubscriptionTier SubscriptionTier { get; set; }

    public int CreditsRemaining { get; set; }

    public ICollection<Story> Stories { get; set; } = [];
}