using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ImagineStories.Infrastructure.Persistence;

/// <summary>
/// Fabrik för EF Core CLI (migrations) utan att starta API:t.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite("Data Source=imagine-stories.dev.db");

        return new AppDbContext(optionsBuilder.Options);
    }
}