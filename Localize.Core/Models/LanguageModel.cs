namespace Localize.Models;

/// <summary>A language stored for one scope.</summary>
/// <param name="Id">The row id.</param>
/// <param name="Name">The name shown in the admin and the culture switch.</param>
/// <param name="CultureCode">The culture code. It is unique within the scope and is not changed by a later save.</param>
/// <param name="IsRightToLeft"><see langword="true"/> when the culture is written right to left.</param>
/// <param name="IsEnabled"><see langword="false"/> hides the language from the culture switch. Stored strings for that culture are still resolved.</param>
/// <param name="SortOrder">The position in the language list. Lower comes first.</param>
public sealed record LanguageModel(
    int Id,
    string Name,
    string CultureCode,
    bool IsRightToLeft,
    bool IsEnabled,
    int SortOrder);
