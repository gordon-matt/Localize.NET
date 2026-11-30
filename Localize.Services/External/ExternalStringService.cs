using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Hosting;

namespace Localize.External;

/// <summary>Stores the original text of external JSON folders and writes edits back to those files.</summary>
public sealed class ExternalStringService(
    IRepository<ExternalFolder> folders,
    IRepository<ExternalString> strings,
    ILocalizationScope scope,
    IServiceProvider services,
    ILogger<ExternalStringService> logger,
    IStringLocalizer T) : IExternalStringService
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Gates = new(StringComparer.OrdinalIgnoreCase);

    private static readonly ExternalJsonFolder EmptyDisk = new([], []);

    /// <inheritdoc/>
    public async Task<Result<IReadOnlyList<ExternalFolderModel>>> ListAsync(CancellationToken cancellationToken = default)
    {
        string current = CurrentScope();
        var page = await folders.FindAsync(new SearchOptions<ExternalFolder>
        {
            Query = folder => folder.ScopeId == current,
            OrderBy = query => query.OrderBy(folder => folder.Name),
            CancellationToken = cancellationToken,
        });

        var models = new List<ExternalFolderModel>(page.Count);
        foreach (var folder in page)
        {
            var rows = await LoadRowsAsync(folder.Id, cancellationToken);
            models.Add(ToModel(folder, rows));
        }

        return Result<IReadOnlyList<ExternalFolderModel>>.Success(models);
    }

    /// <inheritdoc/>
    public async Task<Result<ExternalFolderModel>> AddAsync(
        string path,
        string? name,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.EnterPath]));
        }

        string? full = Resolve(path);
        if (full is null)
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.PathInvalid]));
        }

        if (!Directory.Exists(full))
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.PathMissing]));
        }

        string stored = StorePath(path);
        if (stored.Length > Constants.MaxLengths.Path)
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.PathTooLong]));
        }

        string current = CurrentScope();
        var existing = await folders.FindAsync(new SearchOptions<ExternalFolder>
        {
            Query = folder => folder.ScopeId == current,
            CancellationToken = cancellationToken,
        });
        if (existing.Any(folder => SamePath(folder.Path, full)))
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.AlreadyListed]));
        }

        if (!ExternalJsonFiles.TryRead(full, out var disk, out string? error) || disk is null)
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), error ?? T[LocalizeStrings.Errors.FolderUnreadable]));
        }

        if (disk.Files.Count == 0)
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(
                nameof(path),
                T[LocalizeStrings.Errors.NoLanguageFiles]));
        }

        foreach (var entry in disk.Entries)
        {
            if (entry.RelativePath.Length > Constants.MaxLengths.RelativePath)
            {
                return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.EntryPathTooLong, entry.RelativePath]));
            }

            if (entry.Key.Length > Constants.MaxLengths.TextKey || entry.KeyPath.Length > Constants.MaxLengths.KeyPath)
            {
                return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.EntryKeyTooLong, entry.RelativePath]));
            }
        }

        string folderName = string.IsNullOrWhiteSpace(name) ? new DirectoryInfo(full).Name : name.Trim();
        if (string.IsNullOrWhiteSpace(folderName))
        {
            folderName = T[LocalizeStrings.Common.FolderWord];
        }

        if (folderName.Length > Constants.MaxLengths.Name)
        {
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(name), T[LocalizeStrings.Errors.NameTooLong]));
        }

        var options = ContextOptions.ForCancellationToken(cancellationToken);
        var inserted = await folders.InsertAsync(new ExternalFolder
        {
            ScopeId = current,
            Name = folderName,
            Path = stored,
        }, options);

        var rows = BuildSnapshot(inserted.Id, disk);
        try
        {
            if (rows.Count > 0)
            {
                await strings.InsertAsync(rows, options);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Could not copy the original strings for {Path}.", stored);
            await strings.DeleteAsync(row => row.FolderId == inserted.Id, options);
            await folders.DeleteAsync(inserted, options);
            return Result<ExternalFolderModel>.Invalid(new ValidationError(nameof(path), T[LocalizeStrings.Errors.OriginalsFailed]));
        }

        logger.LogInformation("Added external folder {Name} at {Path} with {Count} strings.", folderName, stored, rows.Count);
        return Result<ExternalFolderModel>.Success(ToModel(inserted, rows));
    }

    /// <inheritdoc/>
    public async Task<Result> RemoveAsync(int folderId, CancellationToken cancellationToken = default)
    {
        var found = await FindFolderAsync(folderId, cancellationToken);
        if (!found.IsSuccess)
        {
            return found.ToVoid();
        }

        var options = ContextOptions.ForCancellationToken(cancellationToken);
        await strings.DeleteAsync(row => row.FolderId == folderId, options);
        await folders.DeleteAsync(found.Value, options);
        logger.LogInformation("Removed external folder {Name}.", found.Value.Name);
        return Result.Success();
    }

    /// <inheritdoc/>
    public async Task<Result<ExternalFolderDetail>> GetAsync(int folderId, CancellationToken cancellationToken = default)
    {
        var found = await FindFolderAsync(folderId, cancellationToken);
        if (!found.IsSuccess)
        {
            return found.To<ExternalFolderDetail>();
        }

        var catalog = await LoadCatalogAsync(found.Value, cancellationToken);
        if (!catalog.IsSuccess)
        {
            return catalog.To<ExternalFolderDetail>();
        }

        string? root = Resolve(found.Value.Path);
        var languages = catalog.Value.Cultures
            .OrderBy(LanguageRank)
            .ThenBy(LanguageName, StringComparer.CurrentCultureIgnoreCase)
            .Select(culture =>
            {
                int translated = catalog.Value.Keys.Values.Count(key => key.Values.ContainsKey(culture));
                return new ExternalLanguageModel(culture, LanguageName(culture), translated, catalog.Value.Keys.Count - translated);
            })
            .ToArray();

        return Result<ExternalFolderDetail>.Success(new ExternalFolderDetail(
            found.Value.Id,
            found.Value.Name,
            found.Value.Path,
            root is not null && Directory.Exists(root),
            found.Value.DefaultCulture,
            ChooseReference(catalog.Value, found.Value.DefaultCulture),
            languages));
    }

    /// <inheritdoc/>
    public async Task<Result> SetDefaultCultureAsync(
        int folderId,
        string? cultureCode,
        CancellationToken cancellationToken = default)
    {
        var found = await FindFolderAsync(folderId, cancellationToken);
        if (!found.IsSuccess)
        {
            return found.ToVoid();
        }

        string culture = NormalizeCulture(cultureCode);
        if (!IsSafeCulture(culture))
        {
            return Result.NotFound(T[LocalizeStrings.Errors.LanguageMissing]);
        }

        var catalog = await LoadCatalogAsync(found.Value, cancellationToken);
        if (!catalog.IsSuccess)
        {
            return catalog.ToVoid();
        }

        if (!catalog.Value.Cultures.Contains(culture))
        {
            return Result.NotFound(T[LocalizeStrings.Errors.LanguageMissing]);
        }

        found.Value.DefaultCulture = culture;
        await folders.UpdateAsync(found.Value, ContextOptions.ForCancellationToken(cancellationToken));
        return Result.Success();
    }

    /// <inheritdoc/>
    public async Task<Result<ExternalStringList>> ListStringsAsync(
        int folderId,
        string? cultureCode,
        CancellationToken cancellationToken = default)
    {
        var found = await FindFolderAsync(folderId, cancellationToken);
        if (!found.IsSuccess)
        {
            return found.To<ExternalStringList>();
        }

        string culture = NormalizeCulture(cultureCode);
        if (!IsSafeCulture(culture))
        {
            return Result<ExternalStringList>.NotFound(T[LocalizeStrings.Errors.LanguageMissing]);
        }

        var catalog = await LoadCatalogAsync(found.Value, cancellationToken);
        if (!catalog.IsSuccess)
        {
            return catalog.To<ExternalStringList>();
        }

        if (!catalog.Value.Cultures.Contains(culture))
        {
            return Result<ExternalStringList>.NotFound(T[LocalizeStrings.Errors.LanguageMissing]);
        }

        string reference = ChooseReference(catalog.Value, found.Value.DefaultCulture);
        var items = catalog.Value.Keys.Values
            .Select(key => ToStringModel(key, culture, reference, catalog.Value))
            .OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.RelativePath, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return Result<ExternalStringList>.Success(new ExternalStringList(
            found.Value.Id,
            found.Value.Name,
            culture,
            reference,
            items));
    }

    /// <inheritdoc/>
    public async Task<Result> SaveAsync(
        int folderId,
        string? cultureCode,
        string template,
        string keyPath,
        string? value,
        CancellationToken cancellationToken = default)
    {
        var found = await FindFolderAsync(folderId, cancellationToken);
        if (!found.IsSuccess)
        {
            return found.ToVoid();
        }

        string culture = NormalizeCulture(cultureCode);
        if (!IsSafeCulture(culture))
        {
            return Result.NotFound(T[LocalizeStrings.Errors.LanguageMissing]);
        }

        string? root = Resolve(found.Value.Path);
        if (root is null)
        {
            return Result.Invalid(new ValidationError(nameof(folderId), T[LocalizeStrings.Errors.PathInvalid]));
        }

        return await WithFolderAsync(root, async () =>
        {
            var catalog = await LoadCatalogAsync(found.Value, cancellationToken);
            if (!catalog.IsSuccess)
            {
                return catalog.ToVoid();
            }

            if (!catalog.Value.Cultures.Contains(culture))
            {
                return Result.NotFound(T[LocalizeStrings.Errors.LanguageMissing]);
            }

            if (!catalog.Value.Keys.TryGetValue(template + "\n" + keyPath, out var key))
            {
                return Result.NotFound(T[LocalizeStrings.Errors.StringMissing]);
            }

            string? relative = catalog.Value.Files.TryGetValue(culture + "\n" + key.Template, out string? known)
                ? known
                : ExternalJsonFiles.Apply(key.Template, culture);
            if (relative is null)
            {
                return Result.Invalid(new ValidationError(nameof(cultureCode), T[LocalizeStrings.Errors.UnknownCulture]));
            }

            string? failure = ExternalJsonFiles.Write(root, relative, key.Segments, value);
            if (failure is not null)
            {
                logger.LogWarning("Could not update {File} in {Path}. {Error}", relative, found.Value.Path, failure);
                return Result.Invalid(new ValidationError("file", failure));
            }

            return Result.Success();
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Result> ResetAsync(int folderId, CancellationToken cancellationToken = default)
    {
        var found = await FindFolderAsync(folderId, cancellationToken);
        if (!found.IsSuccess)
        {
            return found.ToVoid();
        }

        string? root = Resolve(found.Value.Path);
        if (root is null)
        {
            return Result.Invalid(new ValidationError(nameof(folderId), T[LocalizeStrings.Errors.PathInvalid]));
        }

        var rows = await LoadRowsAsync(folderId, cancellationToken);
        return await WithFolderAsync(root, () =>
        {
            foreach (var group in rows.GroupBy(row => row.RelativePath, StringComparer.OrdinalIgnoreCase))
            {
                var entries = group
                    .Where(row => row.KeyPath.Length > 0)
                    .Select(ToEntry)
                    .Where(entry => entry.Segments.Count > 0)
                    .ToArray();
                string? failure = ExternalJsonFiles.Restore(root, group.Key, entries);
                if (failure is not null)
                {
                    return Task.FromResult(Result.Invalid(new ValidationError("file", failure)));
                }
            }

            var keep = rows.Select(row => row.RelativePath).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (!Directory.Exists(root))
            {
                logger.LogInformation("Reset external folder {Name}.", found.Value.Name);
                return Task.FromResult(Result.Success());
            }

            if (!ExternalJsonFiles.TryRead(root, out var disk, out string? error) || disk is null)
            {
                return Task.FromResult(Result.Invalid(new ValidationError("file", error ?? T[LocalizeStrings.Errors.FolderUnreadable])));
            }

            foreach (string file in disk.Files)
            {
                if (keep.Contains(file))
                {
                    continue;
                }

                string? failure = ExternalJsonFiles.Delete(root, file);
                if (failure is not null)
                {
                    return Task.FromResult(Result.Invalid(new ValidationError("file", failure)));
                }
            }

            logger.LogInformation("Reset external folder {Name}.", found.Value.Name);
            return Task.FromResult(Result.Success());
        }, cancellationToken);
    }

    private async Task<Result<Catalog>> LoadCatalogAsync(ExternalFolder folder, CancellationToken cancellationToken)
    {
        var rows = await LoadRowsAsync(folder.Id, cancellationToken);
        var catalog = new Catalog();
        AddSnapshot(catalog, rows);

        string? root = Resolve(folder.Path);
        if (root is not null && Directory.Exists(root))
        {
            if (!ExternalJsonFiles.TryRead(root, out var disk, out string? error) || disk is null)
            {
                return Result<Catalog>.Invalid(new ValidationError("path", error ?? T[LocalizeStrings.Errors.FolderUnreadable]));
            }

            AddDisk(catalog, disk);
        }

        return Result<Catalog>.Success(catalog);
    }

    private async Task<IReadOnlyList<ExternalString>> LoadRowsAsync(int folderId, CancellationToken cancellationToken)
    {
        var page = await strings.FindAsync(new SearchOptions<ExternalString>
        {
            Query = row => row.FolderId == folderId,
            CancellationToken = cancellationToken,
        });
        return page.ToList();
    }

    private async Task<Result<ExternalFolder>> FindFolderAsync(int folderId, CancellationToken cancellationToken)
    {
        string current = CurrentScope();
        var folder = await folders.FindOneAsync(new SearchOptions<ExternalFolder>
        {
            Query = item => item.Id == folderId && item.ScopeId == current,
            CancellationToken = cancellationToken,
        });

        return folder is null
            ? Result<ExternalFolder>.NotFound(T[LocalizeStrings.Errors.FolderMissing])
            : Result<ExternalFolder>.Success(folder);
    }

    private static List<ExternalString> BuildSnapshot(int folderId, ExternalJsonFolder disk)
    {
        var rows = new List<ExternalString>();
        var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in disk.Entries)
        {
            files.Add(entry.RelativePath);
            rows.Add(new ExternalString
            {
                FolderId = folderId,
                RelativePath = entry.RelativePath,
                CultureCode = entry.CultureCode,
                TextKey = entry.Key,
                KeyPath = entry.KeyPath,
                TextValue = entry.Value,
                Fingerprint = Fingerprint(entry.RelativePath, entry.KeyPath),
            });
        }

        foreach (string file in disk.Files)
        {
            if (files.Contains(file))
            {
                continue;
            }

            string? culture = JsonLocalizationReader.CultureFromPath(file);
            if (culture is null)
            {
                continue;
            }

            rows.Add(new ExternalString
            {
                FolderId = folderId,
                RelativePath = file,
                CultureCode = culture,
                TextKey = "",
                KeyPath = "",
                Fingerprint = Fingerprint(file, ""),
            });
        }

        return rows;
    }

    private static void AddSnapshot(Catalog catalog, IReadOnlyList<ExternalString> rows)
    {
        foreach (var row in rows)
        {
            catalog.Cultures.Add(row.CultureCode);
            string template = ExternalJsonFiles.Template(row.RelativePath, row.CultureCode);
            catalog.Files.TryAdd(row.CultureCode + "\n" + template, row.RelativePath);
            if (row.KeyPath.Length == 0)
            {
                continue;
            }

            var key = GetOrAdd(catalog, template, row.TextKey, row.KeyPath, ExternalJsonFiles.Decode(row.KeyPath));
            key.Originals[row.CultureCode] = row.TextValue ?? "";
        }
    }

    private static void AddDisk(Catalog catalog, ExternalJsonFolder disk)
    {
        foreach (string file in disk.Files)
        {
            string? culture = JsonLocalizationReader.CultureFromPath(file);
            if (culture is null)
            {
                continue;
            }

            catalog.Cultures.Add(culture);
            string template = ExternalJsonFiles.Template(file, culture);
            catalog.Files[culture + "\n" + template] = file;
        }

        foreach (var entry in disk.Entries)
        {
            string template = ExternalJsonFiles.Template(entry.RelativePath, entry.CultureCode);
            var key = GetOrAdd(catalog, template, entry.Key, entry.KeyPath, entry.Segments);
            key.Values[entry.CultureCode] = entry.Value;
            catalog.Files[entry.CultureCode + "\n" + template] = entry.RelativePath;
        }
    }

    private static KeyRow GetOrAdd(
        Catalog catalog,
        string template,
        string key,
        string keyPath,
        IReadOnlyList<string> segments)
    {
        string id = template + "\n" + keyPath;
        if (!catalog.Keys.TryGetValue(id, out var row))
        {
            row = new KeyRow
            {
                Template = template,
                KeyPath = keyPath,
                Key = key,
                Segments = segments.Count == 0 ? ExternalJsonFiles.Decode(keyPath) : segments,
            };
            catalog.Keys[id] = row;
        }

        return row;
    }

    private static ExternalStringModel ToStringModel(KeyRow key, string culture, string reference, Catalog catalog)
    {
        string? relative = catalog.Files.TryGetValue(culture + "\n" + key.Template, out string? known)
            ? known
            : ExternalJsonFiles.Apply(key.Template, culture);
        return new ExternalStringModel(
            key.Template,
            key.KeyPath,
            key.Key,
            relative ?? key.Template,
            key.Values.TryGetValue(reference, out string? referenceValue) ? referenceValue : null,
            key.Values.TryGetValue(culture, out string? value) ? value : null,
            key.Originals.TryGetValue(culture, out string? original) ? original : null);
    }

    private static ExternalJsonEntry ToEntry(ExternalString row) => new(
        row.RelativePath,
        row.CultureCode,
        row.TextKey,
        row.KeyPath,
        ExternalJsonFiles.Decode(row.KeyPath),
        row.TextValue ?? "");

    private static ExternalFolderModel ToModel(ExternalFolder folder, IReadOnlyList<ExternalString> rows)
    {
        int languages = rows.Select(row => row.CultureCode).Distinct(StringComparer.Ordinal).Count();
        int keys = rows
            .Where(row => row.KeyPath.Length > 0)
            .Select(row => ExternalJsonFiles.Template(row.RelativePath, row.CultureCode) + "\n" + row.KeyPath)
            .Distinct(StringComparer.Ordinal)
            .Count();
        return new ExternalFolderModel(folder.Id, folder.Name, folder.Path, languages, keys);
    }

    private static string ChooseReference(Catalog catalog, string? chosen)
    {
        if (chosen is not null && catalog.Cultures.Contains(chosen))
        {
            return chosen;
        }

        return catalog.Cultures
            .OrderBy(LanguageRank)
            .ThenByDescending(culture => catalog.Keys.Values.Count(key => key.Values.ContainsKey(culture)))
            .ThenBy(culture => culture, StringComparer.Ordinal)
            .First();
    }

    private static int LanguageRank(string culture) => culture switch
    {
        "en" => 0,
        "en-US" => 1,
        "" => 2,
        _ => 3,
    };

    private string LanguageName(string culture) =>
        culture.Length == 0 ? T[LocalizeStrings.Common.Default] : CultureCodes.DisplayName(culture);

    private static string NormalizeCulture(string? cultureCode)
    {
        if (string.IsNullOrWhiteSpace(cultureCode)
            || cultureCode.Equals("default", StringComparison.OrdinalIgnoreCase))
        {
            return "";
        }

        return CultureCodes.Normalize(cultureCode);
    }

    private static bool IsSafeCulture(string culture) =>
        culture.Length == 0
        || (culture.Length <= Constants.MaxLengths.CultureCode
            && CultureCodes.IsKnown(culture)
            && culture.IndexOfAny(['/', '\\', ':']) < 0);

    private static string Fingerprint(string relativePath, string keyPath)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(relativePath + "\n" + keyPath));
        return Convert.ToHexStringLower(hash);
    }

    private static async Task<Result> WithFolderAsync(
        string root,
        Func<Task<Result>> action,
        CancellationToken cancellationToken)
    {
        var gate = Gates.GetOrAdd(root, static _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            return await action();
        }
        finally
        {
            gate.Release();
        }
    }

    private string CurrentScope() => CultureCodes.NormalizeScope(scope.GetScopeId());

    private string? Resolve(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        string trimmed = path.Trim().TrimEnd('/', '\\');
        if (trimmed.Length == 0)
        {
            return null;
        }

        try
        {
            return Path.GetFullPath(Path.IsPathRooted(trimmed) ? trimmed : Path.Combine(ContentRoot(), trimmed));
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }

    private string StorePath(string path)
    {
        string trimmed = path.Trim().TrimEnd('/', '\\');
        if (Path.IsPathRooted(trimmed))
        {
            return Path.GetFullPath(trimmed);
        }

        string normalized = trimmed.Replace('\\', '/');
        return normalized.StartsWith("./", StringComparison.Ordinal) ? normalized[2..] : normalized;
    }

    private bool SamePath(string stored, string full) =>
        string.Equals(Resolve(stored), full, StringComparison.OrdinalIgnoreCase);

    private string ContentRoot()
    {
        var environment = services.GetService<IHostEnvironment>();
        return environment?.ContentRootPath ?? AppContext.BaseDirectory;
    }

    private sealed class Catalog
    {
        public Dictionary<string, KeyRow> Keys { get; } = new(StringComparer.Ordinal);

        public HashSet<string> Cultures { get; } = new(StringComparer.Ordinal);

        public Dictionary<string, string> Files { get; } = new(StringComparer.Ordinal);
    }

    private sealed class KeyRow
    {
        public required string Template { get; init; }

        public required string KeyPath { get; init; }

        public required string Key { get; init; }

        public required IReadOnlyList<string> Segments { get; init; }

        public Dictionary<string, string> Values { get; } = new(StringComparer.Ordinal);

        public Dictionary<string, string> Originals { get; } = new(StringComparer.Ordinal);
    }
}
