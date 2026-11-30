namespace Localize.Languages;

/// <summary>Languages for the current scope. A language in another scope is not visible here.</summary>
public interface ILanguageService
{
    /// <summary>Every language in the current scope, ordered by sort order and then by name.</summary>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The languages. The list is empty when the scope has none.</returns>
    Task<Result<IReadOnlyList<LanguageModel>>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>The enabled languages from <see cref="ListAsync"/>. These are the ones the culture switch offers.</summary>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The enabled languages, in the same order as <see cref="ListAsync"/>.</returns>
    Task<Result<IReadOnlyList<LanguageModel>>> ListEnabledAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Cultures that registered language packs already translate, and that this scope has not added.
    /// The invariant culture is omitted. A culture .NET does not know is omitted, because it cannot be saved.
    /// Libraries are the contributing assembly names, without versions.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The cultures, ordered by display name. The list is empty when every shipped culture is already stored.</returns>
    Task<Result<IReadOnlyList<PackLanguage>>> ListPackLanguagesAsync(CancellationToken cancellationToken = default);

    /// <summary>The language with this id in the current scope.</summary>
    /// <param name="id">The row id.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The language, or not found with the message "That language is not in the list."</returns>
    Task<Result<LanguageModel>> GetAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts a language when <see cref="LanguageForm.Id"/> is zero, and updates one otherwise.
    /// A new culture must be known, not blank, and not already used in the scope.
    /// An update changes the name, direction, enabled flag, and sort order, and leaves the culture code as it was.
    /// </summary>
    /// <param name="form">The language to write.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>
    /// The saved language. Invalid when the name or a new culture fails validation, including
    /// "Choose a culture.", "That is not a known culture code.", and "{name} is already in the list."
    /// Not found when the id is outside the current scope.
    /// </returns>
    Task<Result<LanguageModel>> SaveAsync(LanguageForm form, CancellationToken cancellationToken = default);

    /// <summary>Removes the language and every stored string for that culture in the current scope.</summary>
    /// <param name="id">The row id.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>Success, or not found with the message "That language is not in the list." The string cache is cleared on success.</returns>
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts <see cref="LocalizeOptions.DefaultCulture"/> for the current scope when that culture is missing.
    /// The startup seed only covers the global scope, so call this when a tenant is created.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>
    /// The existing or inserted language. The inserted one is enabled.
    /// Invalid when the configured default is not a known culture.
    /// </returns>
    Task<Result<LanguageModel>> EnsureDefaultAsync(CancellationToken cancellationToken = default);
}