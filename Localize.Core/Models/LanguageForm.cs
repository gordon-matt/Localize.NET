namespace Localize.Models;

/// <summary>A language to insert or update in the current scope.</summary>
public sealed class LanguageForm
{
    /// <summary>Zero inserts a language. Any other id updates that row.</summary>
    public int Id { get; set; }

    /// <summary>The name shown in the list. Required, trimmed, and at most 255 characters.</summary>
    public string Name { get; set; } = "";

    /// <summary>Required when inserting. It must be a known culture and is ignored when updating.</summary>
    public string CultureCode { get; set; } = "";

    /// <summary><see langword="true"/> when the culture is written right to left.</summary>
    public bool IsRightToLeft { get; set; }

    /// <summary><see langword="false"/> hides the language from the culture switch. The default is <see langword="true"/>.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>The position in the language list. Lower comes first.</summary>
    public int SortOrder { get; set; }
}
