namespace Localize.Models;

/// <summary>JSON language pack. <c>cultureCode</c> plus <c>localizedStrings</c>.</summary>
public sealed class LanguagePackDocument
{
    /// <summary>The culture these strings belong to. <see langword="null"/> is the invariant culture.</summary>
    public string? CultureCode { get; set; }

    /// <summary>Catalog keys and their text. Keys are compared case-sensitively.</summary>
    public Dictionary<string, string> LocalizedStrings { get; set; } = new(StringComparer.Ordinal);
}
