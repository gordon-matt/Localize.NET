namespace Localize.Models;

/// <summary>A culture translated by registered language packs and not yet stored for the current scope.</summary>
/// <param name="CultureCode">The culture code, in the form Localize stores.</param>
/// <param name="Name">The culture's display name.</param>
/// <param name="IsRightToLeft"><see langword="true"/> when the culture is written right to left.</param>
/// <param name="KeyCount">How many distinct keys those packs translate for this culture.</param>
/// <param name="Libraries">Assembly names that contributed a pack, without versions, in display order.</param>
public sealed record PackLanguage(
    string CultureCode,
    string Name,
    bool IsRightToLeft,
    int KeyCount,
    IReadOnlyList<string> Libraries);
