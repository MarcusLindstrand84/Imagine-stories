using ImagineStories.Application.Auth;
using ImagineStories.Application.Common;
using ImagineStories.Application.Generation;
using ImagineStories.Application.Options;
using ImagineStories.Infrastructure.Auth;
using ImagineStories.Infrastructure.Generation;
using ImagineStories.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ImagineStories.Infrastructure;

/// <summary>
/// Registrerar infrastrukturtjänster (databas, externa API:er m.m.).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration.GetValue<string>("Database:Provider") ?? "Sqlite";
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=imagine-stories.db";

        services.AddDbContext<AppDbContext>(options =>
        {
            if (string.Equals(provider, "PostgreSQL", StringComparison.OrdinalIgnoreCase))
            {
                options.UseNpgsql(connectionString, npgsql =>
                {
                    npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                });
            }
            else
            {
                options.UseSqlite(connectionString, sqlite =>
                {
                    sqlite.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                });
            }
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.Configure<LlmOptions>(configuration.GetSection(LlmOptions.SectionName));
        services.Configure<ElevenLabsOptions>(configuration.GetSection(ElevenLabsOptions.SectionName));
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));

        services.AddHttpClient<OpenAiLlmStoryGenerator>();
        services.AddHttpClient<ElevenLabsTtsService>();

        services.AddScoped<ILlmStoryGenerator>(sp =>
        {
            var llm = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<LlmOptions>>().Value;
            return string.IsNullOrWhiteSpace(llm.ApiKey)
                ? sp.GetRequiredService<DevLlmStoryGenerator>()
                : sp.GetRequiredService<OpenAiLlmStoryGenerator>();
        });
        services.AddScoped<DevLlmStoryGenerator>();
        services.AddScoped<OpenAiLlmStoryGenerator>();

        services.AddScoped<ITtsService>(sp =>
        {
            var tts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ElevenLabsOptions>>().Value;
            return string.IsNullOrWhiteSpace(tts.ApiKey)
                ? sp.GetRequiredService<DevTtsService>()
                : sp.GetRequiredService<ElevenLabsTtsService>();
        });
        services.AddScoped<DevTtsService>();
        services.AddScoped<ElevenLabsTtsService>();

        services.AddScoped<IAudioStorageService, LocalAudioStorageService>();

        return services;
    }
}