namespace Localize;

/// <summary>Cultures that shipped language packs already translate.</summary>
public static class LanguagePackCatalog
{
    /// <summary>
    /// Cultures with a language pack, not including the invariant culture.
    /// A culture .NET does not know is omitted. Names follow the current UI culture.
    /// </summary>
    /// <param name="registered">Packs the host registered in dependency injection. Marked packs are included as well.</param>
    /// <returns>The cultures, ordered by display name. Empty when every pack is invariant or unknown.</returns>
    public static IReadOnlyList<CultureChoice> Cultures(IEnumerable<ILanguagePack>? registered = null)
    {
        PackAssembly.DiscoverLoaded();
        var codes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var pack in LanguagePackLookup.Merge(registered))
        {
            string culture = CultureCodes.Normalize(pack.CultureCode);
            if (culture.Length > 0 && CultureCodes.IsKnown(culture))
            {
                codes.Add(culture);
            }
        }

        return codes
            .Select(code => new CultureChoice(code, CultureCodes.DisplayName(code)))
            .OrderBy(choice => choice.DisplayName, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }
}