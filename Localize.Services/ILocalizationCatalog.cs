namespace Localize;

/// <summary>Merged view of every <see cref="ILocalizationSource"/>, with culture fallback.</summary>
public interface ILocalizationCatalog
{
    /// <summary>
    /// Merges every source for the culture, then each parent when <paramref name="includeParents"/> is set, then the invariant strings.
    /// A higher <see cref="ILocalizationSource.Priority"/> replaces the same key. Keys are compared case-sensitively.
    /// </summary>
    /// <param name="scopeId">The scope. <see langword="null"/> or blank is the single-tenant scope.</param>
    /// <param name="cultureCode">The culture. <see langword="null"/>, blank, or invariant is the invariant culture.</param>
    /// <param name="includeParents"><see langword="false"/> returns this culture and still includes the invariant strings.</param>
    /// <returns>The merged strings. Empty when nothing matched.</returns>
    IReadOnlyDictionary<string, string> GetAll(string? scopeId, string? cultureCode, bool includeParents);

    /// <summary>Strings written for this culture only. No parent and no invariant fallback.</summary>
    /// <param name="scopeId">The scope. <see langword="null"/> or blank is the single-tenant scope.</param>
    /// <param name="cultureCode">The culture. <see langword="null"/>, blank, or invariant is the invariant culture.</param>
    /// <returns>The merged strings for that one culture. A higher priority replaces the same key.</returns>
    IReadOnlyDictionary<string, string> GetCulture(string? scopeId, string? cultureCode);

    /// <summary>One key after culture fallback, using <see cref="LocalizeOptions.UseParentCultureFallback"/>.</summary>
    /// <param name="scopeId">The scope. <see langword="null"/> or blank is the single-tenant scope.</param>
    /// <param name="cultureCode">The culture. <see langword="null"/>, blank, or invariant is the invariant culture.</param>
    /// <param name="key">The catalog key. The comparison is case-sensitive.</param>
    /// <returns>The text, or <see langword="null"/> when the key is missing or empty.</returns>
    string? GetString(string? scopeId, string? cultureCode, string key);
}
