namespace Localize.Components;

/// <summary>The languages the culture switch offers.</summary>
public static class LanguageChoices
{
    /// <summary>
    /// Enabled database languages when that list can be read.
    /// Shipped language packs when there is no database, or the list cannot be read.
    /// An empty database list is left empty, so a scope with every language turned off has no switch.
    /// </summary>
    /// <param name="services">The request services.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The languages, ordered as the database stored them, or by display name for packs.</returns>
    public static async Task<IReadOnlyList<CultureChoice>> ListAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);
        var source = services.GetService<IEnabledLanguageSource>();
        if (source is not null)
        {
            var enabled = await source.ListEnabledAsync(cancellationToken);
            if (enabled is not null)
            {
                return enabled;
            }
        }

        return LanguagePackCatalog.Cultures(services.GetServices<ILanguagePack>());
    }
}