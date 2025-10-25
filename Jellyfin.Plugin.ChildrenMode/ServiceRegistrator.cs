using Jellyfin.Plugin.ChildrenMode.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.ChildrenMode;

/// <summary>
/// Service registrator for dependency injection.
/// </summary>
public static class ServiceRegistrator
{
    /// <summary>
    /// Registers the services for the plugin.
    /// </summary>
    /// <param name="services">The service collection.</param>
    public static void RegisterServices(IServiceCollection services)
    {
        services.AddScoped<PlaybackMonitor>();
        services.AddScoped<TimerManager>();
        services.AddScoped<UnlockValidator>();
    }
}
