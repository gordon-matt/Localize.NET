namespace Localize.Models;

/// <summary>One external folder and the languages found in it.</summary>
/// <param name="Id">The row id.</param>
/// <param name="Name">The name shown in the admin.</param>
/// <param name="Path">The stored path.</param>
/// <param name="OnDisk"><see langword="false"/> when the folder is no longer on disk. Reset recreates its files.</param>
/// <param name="Languages">The cultures in the saved copy and in the files now, ordered for the admin.</param>
public sealed record ExternalFolderDetail(
    int Id,
    string Name,
    string Path,
    bool OnDisk,
    IReadOnlyList<ExternalLanguageModel> Languages);
