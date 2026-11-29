using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;

namespace Localize;

/// <summary>
/// Registers <see cref="LanguagePackLocalizer"/> for a library.
/// <c>AddLocalize(isLibrary: false)</c> registers the host catalog when Localize.Services is referenced.
/// </summary>
public static class LanguagePackServiceCollectionExtensions
{
    /// <summary>Set by Localize.Services when that assembly loads. Connects <c>isLibrary: false</c> to the catalog registration.</summary>
    internal static Func<IServiceCollection, Action<LocalizeOptions>?, IServiceCollection>? RegisterCatalog { get; set; }

    /// <summary>
    /// Registers localization for a host or for a library.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="isLibrary">
    /// <see langword="true"/> registers <see cref="LanguagePackLocalizer"/> and leaves an <see cref="IStringLocalizer"/> that is already registered.
    /// <see langword="false"/> registers the string catalog and replaces <see cref="IStringLocalizer"/>.
    /// That registration is supplied by Localize.Services.
    /// </param>
    /// <param name="configure">
    /// Sets host options when <paramref name="isLibrary"/> is <see langword="false"/>.
    /// A library call does not use it.
    /// </param>
    /// <returns>The same service collection.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="services"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// <paramref name="isLibrary"/> is <see langword="false"/> and Localize.Services is not referenced.
    /// </exception>
    public static IServiceCollection AddLocalize(
        this IServiceCollection services,
        bool isLibrary,
        Action<LocalizeOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        if (isLibrary)
        {
            services.TryAddScoped<IStringLocalizer>(static provider =>
                new LanguagePackLocalizer(provider.GetServices<ILanguagePack>()));
            services.TryAddScoped(typeof(IStringLocalizer<>), typeof(LanguagePackLocalizer<>));
            return services;
        }

        if (RegisterCatalog is null)
        {
            TryLoadServices();
        }

        if (RegisterCatalog is null)
        {
            throw new InvalidOperationException(
                "AddLocalize(isLibrary: false) registers the string catalog. Add a reference to Localize.Services.");
        }

        return RegisterCatalog(services, configure);
    }

    private static void TryLoadServices()
    {
        try
        {
            var assembly = Assembly.Load(new AssemblyName("Localize.Services"));
            var registration = assembly.GetType("Localize.ServiceCollectionExtensions");
            if (registration is not null)
            {
                RuntimeHelpers.RunClassConstructor(registration.TypeHandle);
            }
        }
        catch (Exception exception) when (exception is FileNotFoundException or FileLoadException)
        {
        }
    }
}