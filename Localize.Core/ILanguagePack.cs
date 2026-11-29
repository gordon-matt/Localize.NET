namespace Localize;

/// <summary>
/// Default strings shipped with the application or with a referenced library.
/// Register the pack in dependency injection, mark the class with <see cref="LocalizePackAttribute"/>,
/// or pass it to <see cref="LocalizePacks.Add(ILanguagePack)"/>.
/// Leave <see cref="CultureCode"/> null for the invariant culture.
/// </summary>
public interface ILanguagePack
{
    /// <summary>Null or empty for the invariant culture.</summary>
    string? CultureCode { get; }

    /// <summary>Catalog keys and their text. A <see langword="null"/> dictionary is skipped. A <see langword="null"/> value is skipped.</summary>
    IDictionary<string, string> LocalizedStrings { get; }
}