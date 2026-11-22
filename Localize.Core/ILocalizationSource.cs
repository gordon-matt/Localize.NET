namespace Localize;

/// <summary>
/// One place strings are read from: a language pack, a RESX set, a JSON folder, or the database.
/// Sources are merged by <see cref="Priority"/>. They do not fall back across cultures; the catalog does that.
/// </summary>
public interface ILocalizationSource
{
    /// <summary>A short name for diagnostics, such as Json or Database.</summary>
    string Name { get; }

    /// <summary>Higher wins for the same key in the same culture.</summary>
    int Priority { get; }

    /// <summary>Every string this source has for one scope and one culture. No parent culture is included.</summary>
    /// <param name="scopeId">Already normalized. File sources ignore it. The database source filters on it.</param>
    /// <param name="cultureCode">Already normalized. Empty is the invariant culture.</param>
    /// <returns>Keys and text for that culture. An empty dictionary when the source has nothing. Keys are compared case-sensitively.</returns>
    IReadOnlyDictionary<string, string> GetAll(string scopeId, string cultureCode);
}
