using Microsoft.Extensions.Hosting;

namespace Localize.Hosting;

internal sealed class LocalizeRuntimeInitializer(
    IServiceProvider services,
    IOptions<LocalizeOptions> options,
    ILogger<LocalizeRuntimeInitializer> logger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        LocalizeRuntime.Services = services;
        if (LibraryPackDiscovery.Discover(options.Value.DiscoverLibraryPacks) && LocalizePacks.Count > 0)
        {
            logger.LogInformation(
                "Registered {Count} language packs from referenced libraries.",
                LocalizePacks.Count);
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}