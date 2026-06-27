using ImagineStories.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace ImagineStories.Application.Voices;

public class VoiceService(IAppDbContext db) : IVoiceService
{
    public async Task<IReadOnlyList<VoiceProfileDto>> ListActiveAsync(CancellationToken ct = default) =>
        await db.VoiceProfiles
            .AsNoTracking()
            .Where(v => v.IsActive)
            .OrderBy(v => v.Name)
            .Select(v => new VoiceProfileDto(v.Id, v.Name, v.Provider, v.Language))
            .ToListAsync(ct);
}