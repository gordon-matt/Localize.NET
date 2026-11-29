using Microsoft.Extensions.Caching.Memory;

namespace Localize;

/// <summary>Merges the registered sources and caches one dictionary per scope and culture.</summary>
/// <remarks>
/// Each dictionary is kept for <see cref="LocalizeOptions.CacheMinutes"/>, and at least one minute.
/// <see cref="ILocalizationCache.Invalidate"/> changes the cache key, so the next read rebuilds.
/// A library pack registered after startup changes <c>LocalizePacks.Version</c>, which is part of the same key.
/// </remarks>
public sealed class LocalizationCatalog(
    IMemoryCache memory,
    ILocalizationCache cache,
    IOptions<LocalizeOptions> options,
    IEnumerable<ILocalizationSource> sources) : ILocalizationCatalog
{
    private static readonly IReadOnlyDictionary<string, string> Empty = new Dictionary<string, string>();

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, string> GetCulture(string? scopeId, string? cultureCode)
    {
        EnsureLibraryPacks();
        string scope = CultureCodes.NormalizeScope(scopeId);
        string culture = CultureCodes.Normalize(cultureCode);
        string key = $"{cache.Version}|{LocalizePacks.Version}|{scope}|exact|{culture}";

        return memory.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(Math.Max(1, options.Value.CacheMinutes));
            var merged = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var source in sources.OrderBy(item => item.Priority))
            {
                foreach (var (entryKey, value) in source.GetAll(scope, culture))
                {
                    if (!string.IsNullOrEmpty(entryKey))
                    {
                        merged[entryKey] = value;
                    }
                }
            }

            return merged;
        }) ?? Empty;
    }

    /// <inheritdoc/>
    public string? GetString(string? scopeId, string? cultureCode, string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }

        var all = GetAll(scopeId, cultureCode, options.Value.UseParentCultureFallback);
        return all.TryGetValue(key, out string? value) ? value : null;
    }

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, string> GetAll(string? scopeId, string? cultureCode, bool includeParents)
    {
        EnsureLibraryPacks();
        string scope = CultureCodes.NormalizeScope(scopeId);
        string culture = CultureCodes.Normalize(cultureCode);
        string key = $"{cache.Version}|{LocalizePacks.Version}|{scope}|{culture}|{(includeParents ? 1 : 0)}";

        return memory.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(Math.Max(1, options.Value.CacheMinutes));
            return Merge(scope, culture, includeParents);
        }) ?? Empty;
    }

    private void EnsureLibraryPacks() =>
        LibraryPackDiscovery.Discover(options.Value.DiscoverLibraryPacks);

    private Dictionary<string, string> Merge(string scope, string culture, bool includeParents)
    {
        var merged = new Dictionary<string, string>(StringComparer.Ordinal);
        var chain = CultureCodes.FallbackChain(culture, includeParents);
        var ordered = sources.OrderBy(source => source.Priority).ToArray();

        for (int index = chain.Count - 1; index >= 0; index--)
        {
            string step = chain[index];
            foreach (var source in ordered)
            {
                foreach (var (entryKey, value) in source.GetAll(scope, step))
                {
                    if (!string.IsNullOrEmpty(entryKey))
                    {
                        merged[entryKey] = value;
                    }
                }
            }
        }

        return merged;
    }
}