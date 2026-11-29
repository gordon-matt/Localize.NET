namespace Localize.Models;

/// <summary>One external folder and the languages found in it.</summary>
/// <param name="Id">The row id.</param>
/// <param name="Name">The name shown in the admin.</param>
/// <param name="Path">The stored path.</param>
/// <param name="OnDisk"><see langword="false"/> when the folder is no longer on disk. Reset recreates its files.</param>
/// <param name="DefaultCulture">The culture chosen as the comparison language. <see langword="null"/> when none has been chosen. Empty is the default file.</param>
/// <param name="ReferenceCulture">The culture the editor compares other languages with. This is <paramref name="DefaultCulture"/> when that file is still in the folder.</param>
/// <param name="Languages">The cultures in the saved copy and in the files now, ordered for the admin.</param>
public sealed record ExternalFolderDetail(
    int Id,
    string Name,
    string Path,
    bool OnDisk,
    string? DefaultCulture,
    string ReferenceCulture,
    IReadOnlyList<ExternalLanguageModel> Languages);
