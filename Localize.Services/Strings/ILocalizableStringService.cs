namespace Localize.Strings;

/// <summary>Database overrides for UI strings in the current scope. Files and packs stay in place until a row exists.</summary>
public interface ILocalizableStringService
{
    /// <summary>
    /// One row per key known to the invariant catalog, this culture's catalog, or a stored row for this culture.
    /// This culture's text has no parent fallback.
    /// </summary>
    /// <param name="cultureCode">The culture to compare. <see langword="null"/>, blank, or invariant lists the default text and leaves the localized value empty.</param>
    /// <param name="search">Matched against the key and either text, ignoring case. <see langword="null"/> or blank returns every key.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The keys, ordered by key ignoring case.</returns>
    Task<Result<IReadOnlyList<ComparativeString>>> ListComparativeAsync(
        string? cultureCode,
        string? search,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes a database row for the current scope. A blank value on a specific culture deletes the row, so a file can supply the text again.
    /// A blank invariant value is rejected: the message is "The default text can't be empty. Delete the key instead."
    /// </summary>
    /// <param name="cultureCode">The culture to write. <see langword="null"/>, blank, or invariant is the default text.</param>
    /// <param name="key">The catalog key. It is trimmed. Blank is invalid, and a key longer than 400 characters is invalid.</param>
    /// <param name="value">The text. <see langword="null"/> or whitespace deletes a culture-specific row.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>Success, or invalid when the key or the invariant text fails validation. The string cache is cleared when a row changes.</returns>
    Task<Result> SaveAsync(
        string? cultureCode,
        string key,
        string? value,
        CancellationToken cancellationToken = default);

    /// <summary>Removes the stored row. A file or pack for the same key is used again.</summary>
    /// <param name="cultureCode">The culture of the row. <see langword="null"/>, blank, or invariant is the default text.</param>
    /// <param name="key">The catalog key. It is trimmed.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>Success, or not found with the message "That string is not stored." The string cache is cleared on success.</returns>
    Task<Result> DeleteAsync(
        string? cultureCode,
        string key,
        CancellationToken cancellationToken = default);

    /// <summary>The stored rows for one culture whose text is not null. File and pack text that was never saved is left out.</summary>
    /// <param name="cultureCode">The culture to export. <see langword="null"/>, blank, or invariant exports the default text, and the document culture is then <see langword="null"/>.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>A language-pack document of the stored rows, ordered by key.</returns>
    Task<Result<LanguagePackDocument>> ExportAsync(
        string? cultureCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes a flat dictionary, nested objects, or a language-pack document into the current scope.
    /// The culture inside the file wins. <paramref name="cultureCode"/> is used when the file does not name one.
    /// A culture that is new to the scope is added switched off when at least one row was added or updated.
    /// </summary>
    /// <param name="json">The file text.</param>
    /// <param name="cultureCode">Used when the file does not name a culture. <see langword="null"/> then imports the invariant culture.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>
    /// The counts. Invalid when the file cannot be read or the culture is not known.
    /// When <see cref="LocalizeOptions.ImportOnlyKnownKeys"/> is set, a key with no invariant database row is skipped.
    /// </returns>
    Task<Result<ImportResult>> ImportAsync(
        string json,
        string? cultureCode = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes every stored string in the current scope and inserts the registered language packs again.
    /// Files and RESX stay on disk. The new rows then win over them. A later pack replaces an earlier one for the same culture and key.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>How many pack rows were inserted. The string cache is cleared.</returns>
    Task<Result<int>> ResetToPacksAsync(CancellationToken cancellationToken = default);
}
