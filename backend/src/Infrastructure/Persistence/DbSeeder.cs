using ImagineStories.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ImagineStories.Infrastructure.Persistence;

/// <summary>
/// Seedar utvecklingsdata (röstprofiler) vid första start.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        if (await db.VoiceProfiles.AnyAsync())
        {
            return;
        }

        var voices = new[]
        {
            new VoiceProfile
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                Name = "Erik — Berättarröst",
                Provider = "ElevenLabs",
                VoiceId = "placeholder-erik-sv",
                Language = "sv-SE",
                IsActive = true
            },
            new VoiceProfile
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                Name = "Anna — Varm & lugn",
                Provider = "ElevenLabs",
                VoiceId = "placeholder-anna-sv",
                Language = "sv-SE",
                IsActive = true
            },
            new VoiceProfile
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111103"),
                Name = "Marcus — Dramatisk",
                Provider = "ElevenLabs",
                VoiceId = "placeholder-marcus-sv",
                Language = "sv-SE",
                IsActive = true
            }
        };

        db.VoiceProfiles.AddRange(voices);
        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} voice profiles.", voices.Length);
    }
}