using Hangfire;
using Hangfire.Storage.SQLite;
using ImagineStories.Application.Jobs;
using ImagineStories.Jobs.Processors;
using ImagineStories.Jobs.Scheduling;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ImagineStories.Jobs;

/// <summary>
/// Registrerar Hangfire-jobb och bakgrundsbearbetare.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddJobs(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var hangfireDb = configuration.GetValue<string>("Hangfire:ConnectionString")
            ?? "Data Source=hangfire.db";

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSQLiteStorage(hangfireDb));

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = configuration.GetValue("Hangfire:WorkerCount", 2);
        });

        services.AddScoped<TextGenerationProcessor>();
        services.AddScoped<AudioGenerationProcessor>();
        services.AddSingleton<IBackgroundJobScheduler, HangfireJobScheduler>();

        return services;
    }

    public static WebApplication UseImagineStoriesJobs(this WebApplication app)
    {
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = [new HangfireDevAuthorizationFilter(app.Environment)]
        });

        return app;
    }

    private sealed class HangfireDevAuthorizationFilter(IHostEnvironment env) : Hangfire.Dashboard.IDashboardAuthorizationFilter
    {
        public bool Authorize(Hangfire.Dashboard.DashboardContext context) => env.IsDevelopment();
    }
}