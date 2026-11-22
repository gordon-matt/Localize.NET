namespace Localize.Sources;

/// <summary>Reads <see cref="ILanguagePack"/> registrations. A new scope is created per load so transient packs work.</summary>
public sealed class LanguagePackSource(IServiceScopeFactory scopes) : ILocalizationSource
{
    /// <summary>The source name. The value is <c>LanguagePack</c>.</summary>
    public string Name => "LanguagePack";

    /// <summary>Language packs lose to every other source. The value is <see cref="SourcePriority.LanguagePack"/>.</summary>
    public int Priority => SourcePriority.LanguagePack;

    /// <summary>Packs for this culture. The scope is ignored. A later pack replaces the same key. A null value is skipped.</summary>
    /// <param name="scopeId">Ignored. Packs are not split by tenant.</param>
    /// <param name="cultureCode">Already normalized. Empty is the invariant culture. The comparison is case-sensitive.</param>
    /// <returns>The merged pack text for that culture.</returns>
    public IReadOnlyDictionary<string, string> GetAll(string scopeId, string cultureCode)
    {
        var merged = new Dictionary<string, string>(StringComparer.Ordinal);

        using var scope = scopes.CreateScope();
        foreach (var pack in scope.ServiceProvider.GetServices<ILanguagePack>())
        {
            if (pack.LocalizedStrings is null)
            {
                continue;
            }

            if (!string.Equals(CultureCodes.Normalize(pack.CultureCode), cultureCode, StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var (key, value) in pack.LocalizedStrings)
            {
                if (!string.IsNullOrEmpty(key) && value is not null)
                {
                    merged[key] = value;
                }
            }
        }

        return merged;
    }
}
