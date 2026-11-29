namespace Localize;

/// <summary>Reads a key from language packs, using the request culture and then its parents.</summary>
internal static class LanguagePackLookup
{
    public static string? Find(IEnumerable<ILanguagePack>? registered, string? cultureCode, string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }

        PackAssembly.DiscoverLoaded();
        var packs = Merge(registered);
        foreach (string culture in CultureCodes.FallbackChain(cultureCode, includeParents: true))
        {
            string? found = null;
            foreach (var pack in packs)
            {
                if (!string.Equals(CultureCodes.Normalize(pack.CultureCode), culture, StringComparison.Ordinal))
                {
                    continue;
                }

                if (pack.LocalizedStrings is not null
                    && pack.LocalizedStrings.TryGetValue(key, out string? value)
                    && value is not null)
                {
                    found = value;
                }
            }

            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    internal static ILanguagePack[] Merge(IEnumerable<ILanguagePack>? registered)
    {
        var fromHost = new List<ILanguagePack>();
        var hostTypes = new HashSet<Type>();
        if (registered is not null)
        {
            foreach (var pack in registered)
            {
                if (pack is null)
                {
                    continue;
                }

                hostTypes.Add(pack.GetType());
                fromHost.Add(pack);
            }
        }

        var merged = new List<ILanguagePack>();
        foreach (var pack in LocalizePacks.Snapshot())
        {
            if (!hostTypes.Contains(pack.GetType()))
            {
                merged.Add(pack);
            }
        }

        merged.AddRange(fromHost);
        return merged.ToArray();
    }
}