namespace Localize.Sources;

/// <summary>Editor overrides. A null text value is skipped so the catalog can fall back.</summary>
public sealed class DatabaseLocalizationSource(IRepository<LocalizableString> strings) : ILocalizationSource
{
    /// <summary>The source name. The value is <c>Database</c>.</summary>
    public string Name => "Database";

    /// <summary>Stored strings override packs, RESX, and JSON. The value is <see cref="SourcePriority.Database"/>.</summary>
    public int Priority => SourcePriority.Database;

    /// <summary>Stored rows for this scope and culture. A null text value is skipped so a file can still supply the key.</summary>
    /// <param name="scopeId">Already normalized. Only rows for this scope are read.</param>
    /// <param name="cultureCode">Already normalized. Empty is the invariant culture.</param>
    /// <returns>The stored text. Keys are compared case-sensitively.</returns>
    public IReadOnlyDictionary<string, string> GetAll(string scopeId, string cultureCode)
    {
        var rows = strings.Find(new SearchOptions<LocalizableString>
        {
            Query = row => row.ScopeId == scopeId && row.CultureCode == cultureCode,
        });

        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            if (!string.IsNullOrEmpty(row.TextKey) && row.TextValue is not null)
            {
                map[row.TextKey] = row.TextValue;
            }
        }

        return map;
    }
}
