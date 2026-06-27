using ImagineStories.Application.Common;
using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ImagineStories.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext för Imagine-stories.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Story> Stories => Set<Story>();

    public DbSet<Chapter> Chapters => Set<Chapter>();

    public DbSet<AudioAsset> AudioAssets => Set<AudioAsset>();

    public DbSet<GenerationJob> GenerationJobs => Set<GenerationJob>();

    public DbSet<VoiceProfile> VoiceProfiles => Set<VoiceProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}