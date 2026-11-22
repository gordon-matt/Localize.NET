namespace Localize;

/// <summary>
/// Splits languages and strings per tenant. Return null for a single-tenant site.
/// Register it before <c>AddLocalize</c>, or call <c>AddLocalize&lt;TScope&gt;()</c>.
/// </summary>
public interface ILocalizationScope
{
    /// <summary>The tenant key for the current request, or <see langword="null"/> for the single-tenant scope.</summary>
    /// <returns>The scope id. Blank and <see langword="null"/> are stored as an empty string.</returns>
    string? GetScopeId();
}
