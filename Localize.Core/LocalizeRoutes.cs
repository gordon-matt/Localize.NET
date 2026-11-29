namespace Localize;

/// <summary>Routes the admin pages and the culture endpoint share.</summary>
public static class LocalizeRoutes
{
    /// <summary>The language admin page. The value is <c>/localize/languages</c>.</summary>
    public const string Languages = "/localize/languages";

    /// <summary>The string editor, before a culture is added. The value is <c>/localize/strings</c>.</summary>
    public const string Strings = "/localize/strings";

    /// <summary>The language-pack download, before a culture is added. The value is <c>/localize/export</c>.</summary>
    public const string Export = "/localize/export";

    /// <summary>The culture switch, before a culture is added. The value is <c>/localize/culture</c>.</summary>
    public const string Culture = "/localize/culture";

    /// <summary>The string editor for one culture. A blank culture stays on <see cref="Strings"/>.</summary>
    /// <param name="cultureCode">The culture code. <see langword="null"/> or empty selects the default-text page.</param>
    /// <returns><see cref="Strings"/>, or that path with the culture appended. The code is not encoded.</returns>
    public static string StringsFor(string? cultureCode) =>
        string.IsNullOrEmpty(cultureCode) ? Strings : $"{Strings}/{cultureCode}";

    /// <summary>The external folder list. The value is <c>/localize/external</c>.</summary>
    public const string External = "/localize/external";

    /// <summary>The languages found in one external folder.</summary>
    /// <param name="folderId">The folder row id.</param>
    /// <returns><see cref="External"/> with the id appended.</returns>
    public static string ExternalFolder(int folderId) => $"{External}/{folderId}";

    /// <summary>The string editor for one language in an external folder. An empty culture uses <c>default</c>.</summary>
    /// <param name="folderId">The folder row id.</param>
    /// <param name="cultureCode">The culture code. <see langword="null"/> or empty selects the default file.</param>
    /// <returns>The editor path. The code is not encoded.</returns>
    public static string ExternalStringsFor(int folderId, string? cultureCode) =>
        string.IsNullOrEmpty(cultureCode)
            ? $"{External}/{folderId}/default"
            : $"{External}/{folderId}/{cultureCode}";
}