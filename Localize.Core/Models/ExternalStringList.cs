namespace Localize.Models;

/// <summary>The keys for one language in an external folder.</summary>
/// <param name="FolderId">The folder row id.</param>
/// <param name="FolderName">The name shown in the admin.</param>
/// <param name="CultureCode">The culture being edited. Empty is the default file.</param>
/// <param name="ReferenceCulture">The culture whose current text is shown beside the editor. A chosen default is used when that file is still in the folder. Otherwise <c>en</c>, then <c>en-US</c>, then the default file, then the culture with the most keys.</param>
/// <param name="Strings">Every key in the folder. A missing value is <see langword="null"/>.</param>
public sealed record ExternalStringList(
    int FolderId,
    string FolderName,
    string CultureCode,
    string ReferenceCulture,
    IReadOnlyList<ExternalStringModel> Strings);
