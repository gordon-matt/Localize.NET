using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;

namespace Localize;

/// <summary>Registers the pack localizer a library uses when the host has not called <c>AddLocalize</c>.</summary>
public static class LanguagePackServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="LanguagePackLocalizer"/> when the host has not already registered <see cref="IStringLocalizer"/>.
    /// <c>AddLocalize</c> replaces that registration with the catalog localizer, which still reads the same packs.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddLanguagePackLocalizer(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IStringLocalizer>(static provider =>
            new LanguagePackLocalizer(provider.GetServices<ILanguagePack>()));
        services.TryAddScoped(typeof(IStringLocalizer<>), typeof(LanguagePackLocalizer<>));
        return services;
    }
}