using ImagineStories.Application.Auth;
using ImagineStories.Application.Jobs;
using ImagineStories.Application.Options;
using ImagineStories.Application.Stories;
using ImagineStories.Application.Voices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ImagineStories.Application;

/// <summary>
/// Registrerar applikationstjänster (use cases, validators m.m.).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<GenerationOptions>(configuration.GetSection(GenerationOptions.SectionName));
        services.Configure<CreditsOptions>(configuration.GetSection(CreditsOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddScoped<IGenerationJobService, GenerationJobService>();
        services.AddScoped<IStoryService, StoryService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IVoiceService, VoiceService>();

        return services;
    }
}