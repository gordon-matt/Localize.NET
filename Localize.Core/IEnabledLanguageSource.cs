namespace Localize;

/// <summary>
/// Enabled languages for the current scope. Registered when a Localize database is present.
/// A missing source, or a list that cannot be read, means the culture switch uses language packs.
/// </summary>
public interface IEnabledLanguageSource
{
    /// <summary>
    /// The enabled languages. Null when the list cannot be read.
    /// An empty list means the scope has no enabled language, and the culture switch stays hidden.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The enabled languages, an empty list, or null when the caller should use language packs.</returns>
    Task<IReadOnlyList<CultureChoice>?> ListEnabledAsync(CancellationToken cancellationToken = default);
}