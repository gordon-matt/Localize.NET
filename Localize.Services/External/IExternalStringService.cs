namespace Localize.External;

/// <summary>
/// Edits JSON language files in place. Adding a folder copies the current text into
/// <c>ExternalStrings</c>. Reset writes that copy back. The catalog localizer does not read these files.
/// </summary>
public interface IExternalStringService
{
    /// <summary>The folders in the current scope, ordered by name.</summary>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The folders. Language and key counts come from the copy taken when each folder was added.</returns>
    Task<Result<IReadOnlyList<ExternalFolderModel>>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a folder and copies every string in its culture files.
    /// A culture file is one whose name or parent folder is a culture, such as <c>fr.json</c> or <c>fr/translations.json</c>.
    /// </summary>
    /// <param name="path">A full path, or a path relative to the content root.</param>
    /// <param name="name">The name shown in the admin. Blank uses the folder's own name.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>The folder, or invalid when the path is missing, already listed, or has no culture files.</returns>
    Task<Result<ExternalFolderModel>> AddAsync(string path, string? name, CancellationToken cancellationToken = default);

    /// <summary>Removes the folder and its saved originals. The files on disk are left as they are.</summary>
    /// <param name="folderId">The folder row id.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>Success, or not found when the folder is not in the current scope.</returns>
    Task<Result> RemoveAsync(int folderId, CancellationToken cancellationToken = default);

    /// <summary>The folder and its languages. A language with no text for a key counts that key as missing.</summary>
    /// <param name="folderId">The folder row id.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The folder, or not found when it is not in the current scope.</returns>
    Task<Result<ExternalFolderDetail>> GetAsync(int folderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Every key in the folder for one language. A key another language has, and this one does not, has a null value.
    /// </summary>
    /// <param name="folderId">The folder row id.</param>
    /// <param name="cultureCode">The culture. <c>default</c>, blank, or invariant is the default file.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The keys, or not found when the folder or the language is not in the current scope.</returns>
    Task<Result<ExternalStringList>> ListStringsAsync(
        int folderId,
        string? cultureCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes one string into the language file. A blank value removes the key.
    /// The saved original is not changed. The file name and folders stay as they are.
    /// </summary>
    /// <param name="folderId">The folder row id.</param>
    /// <param name="cultureCode">The culture. <c>default</c>, blank, or invariant is the default file.</param>
    /// <param name="template">The file pattern, with <c>{culture}</c> where the culture name sits.</param>
    /// <param name="keyPath">The JSON array of property names that identifies the key.</param>
    /// <param name="value">The text. Blank removes the key from the file.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>Success, not found when the folder, language, or key is unknown, or invalid when the file cannot be written.</returns>
    Task<Result> SaveAsync(
        int folderId,
        string? cultureCode,
        string template,
        string keyPath,
        string? value,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores the language other files in the folder are compared with.
    /// </summary>
    /// <param name="folderId">The folder row id.</param>
    /// <param name="cultureCode">A culture in the folder. <c>default</c>, blank, or invariant is the default file.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>Success, not found when the folder or the language is unknown, or invalid when the culture cannot be used.</returns>
    Task<Result> SetDefaultCultureAsync(int folderId, string? cultureCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the saved originals back over the files and deletes culture files that were not there when the folder was added.
    /// A file that already matches its original is left unchanged.
    /// </summary>
    /// <param name="folderId">The folder row id.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>Success, not found when the folder is unknown, or invalid when a file cannot be written.</returns>
    Task<Result> ResetAsync(int folderId, CancellationToken cancellationToken = default);
}
