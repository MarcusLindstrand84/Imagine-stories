using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ImagineStories.Application.Common;

/// <summary>
/// Abstraktion över databaskontexten — används av Application-lagret.
/// </summary>
public interface IAppDbContext
{
    DbSet<User> Users { get; }

    DbSet<Story> Stories { get; }

    DbSet<Chapter> Chapters { get; }

    DbSet<AudioAsset> AudioAssets { get; }

    DbSet<GenerationJob> GenerationJobs { get; }

    DbSet<VoiceProfile> VoiceProfiles { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}