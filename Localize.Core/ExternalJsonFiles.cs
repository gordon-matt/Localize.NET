using System.Text.Encodings.Web;
using System.Text.Json.Nodes;

namespace Localize;

/// <summary>
/// Reads and writes a folder of JSON language files. File names and folders stay as they are.
/// A nested object stays nested, and a property whose name contains a dot stays one property.
/// </summary>
public static class ExternalJsonFiles
{
    private static readonly JsonSerializerOptions PathOptions = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// Reads every culture file under <paramref name="directory"/>.
    /// A file is a culture file when <see cref="JsonLocalizationReader.CultureFromPath"/> recognizes it.
    /// Other JSON files are left out. An empty culture file is listed and contributes no entries.
    /// </summary>
    /// <param name="directory">The folder to read.</param>
    /// <param name="folder">The files and their strings. <see langword="null"/> when reading fails.</param>
    /// <param name="error">Why the folder was rejected, or <see langword="null"/> on success.</param>
    /// <returns><see langword="false"/> when the folder is missing, a culture file cannot be read, or its root is not an object.</returns>
    public static bool TryRead(string directory, out ExternalJsonFolder? folder, out string? error)
    {
        folder = null;
        error = null;
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
        {
            error = "That folder does not exist.";
            return false;
        }

        string root = Path.GetFullPath(directory);
        string[] paths;
        try
        {
            paths = Directory.EnumerateFiles(root, "*.json", SearchOption.AllDirectories)
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            error = "That folder could not be read.";
            return false;
        }

        var files = new List<string>();
        var entries = new List<ExternalJsonEntry>();
        foreach (string path in paths)
        {
            string? relative = RelativeTo(root, path);
            if (relative is null)
            {
                continue;
            }

            string? culture = JsonLocalizationReader.CultureFromPath(relative);
            if (culture is null)
            {
                continue;
            }

            string json;
            try
            {
                json = File.ReadAllText(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                error = $"Could not read {relative}.";
                return false;
            }

            if (!TryReadDocument(json, relative, culture, entries, out error))
            {
                return false;
            }

            files.Add(relative);
        }

        folder = new ExternalJsonFolder(files, entries);
        return true;
    }

    /// <summary>
    /// Sets or removes one string. A null or blank <paramref name="value"/> removes the key.
    /// An existing file is kept, even when its last string is removed. A new file is created only when the value is not blank.
    /// </summary>
    /// <param name="directory">The external folder.</param>
    /// <param name="relativePath">The file, relative to <paramref name="directory"/>.</param>
    /// <param name="segments">The property names from the root to the string.</param>
    /// <param name="value">The text to store. Blank removes the key.</param>
    /// <returns>Why the file was not written, or <see langword="null"/> when the file is unchanged or was written.</returns>
    public static string? Write(string directory, string relativePath, IReadOnlyList<string> segments, string? value)
    {
        if (segments.Count == 0 || segments.Any(string.IsNullOrEmpty))
        {
            return "A key is required.";
        }

        if (!TryFullPath(directory, relativePath, out string full, out string? error))
        {
            return error;
        }

        bool exists = File.Exists(full);
        JsonObject root;
        if (exists)
        {
            if (!TryLoad(full, out root, out error))
            {
                return error;
            }
        }
        else
        {
            root = new JsonObject();
        }

        bool blank = string.IsNullOrWhiteSpace(value);
        if (exists && Unchanged(root, segments, blank ? null : value))
        {
            return null;
        }

        if (blank)
        {
            if (!exists)
            {
                return null;
            }

            RemoveKey(root, segments);
        }
        else if (Assign(root, segments, value!) is { } assignError)
        {
            return assignError;
        }

        return Save(full, root, exists);
    }

    /// <summary>
    /// Puts <paramref name="entries"/> back into one file and removes string keys that are not in that list.
    /// A file that already matches is left byte for byte. A missing file is created. Numbers and other non-strings are left in place.
    /// </summary>
    /// <param name="directory">The external folder.</param>
    /// <param name="relativePath">The file, relative to <paramref name="directory"/>.</param>
    /// <param name="entries">The original strings for this file. Empty keeps the file and clears strings that were added later.</param>
    /// <returns>Why the file was not restored, or <see langword="null"/> on success.</returns>
    public static string? Restore(string directory, string relativePath, IReadOnlyList<ExternalJsonEntry> entries)
    {
        if (!TryFullPath(directory, relativePath, out string full, out string? error))
        {
            return error;
        }

        bool exists = File.Exists(full);
        JsonObject root;
        if (exists)
        {
            if (!TryLoad(full, out root, out error))
            {
                return error;
            }

            if (AlreadyOriginal(root, entries))
            {
                return null;
            }
        }
        else
        {
            root = new JsonObject();
        }

        var keep = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            if (entry.Segments.Count == 0)
            {
                continue;
            }

            if (Assign(root, entry.Segments, entry.Value) is { } assignError)
            {
                return assignError;
            }

            keep.Add(entry.KeyPath);
        }

        Prune(root, keep);
        return Save(full, root, allowEmpty: true);
    }

    /// <summary>Deletes a culture file that was added after the folder was registered, then removes directories that are left empty.</summary>
    /// <param name="directory">The external folder. This directory itself is not deleted.</param>
    /// <param name="relativePath">The file, relative to <paramref name="directory"/>.</param>
    /// <returns>Why the file was not deleted, or <see langword="null"/> when it is gone.</returns>
    public static string? Delete(string directory, string relativePath)
    {
        if (!TryFullPath(directory, relativePath, out string full, out string? error))
        {
            return error;
        }

        try
        {
            if (File.Exists(full))
            {
                File.Delete(full);
            }

            RemoveEmptyParents(directory, full);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return $"Could not delete {relativePath.Replace('\\', '/')}.";
        }
    }

    /// <summary>
    /// The file pattern for a culture file. The culture segment becomes <c>{culture}</c>,
    /// so <c>en/translations.json</c> and <c>fr/translations.json</c> share one pattern.
    /// </summary>
    /// <param name="relativePath">The file, with forward or back slashes.</param>
    /// <param name="cultureCode">The file's culture. Empty is <c>default.json</c>, <c>invariant.json</c>, or <c>_invariant.json</c>.</param>
    /// <returns>The pattern, using forward slashes.</returns>
    public static string Template(string relativePath, string cultureCode)
    {
        string[] parts = relativePath.Replace('\\', '/').Split('/');
        if (parts.Length >= 2 && IsCultureToken(parts[^2], cultureCode))
        {
            parts[^2] = "{culture}";
            return string.Join('/', parts);
        }

        string name = parts[^1];
        string stem = Path.GetFileNameWithoutExtension(name);
        if (IsCultureToken(stem, cultureCode))
        {
            parts[^1] = "{culture}" + Path.GetExtension(name);
            return string.Join('/', parts);
        }

        return string.Join('/', parts);
    }

    /// <summary>Fills a <see cref="Template"/> with a culture. An empty culture uses <c>default</c>.</summary>
    /// <param name="template">A pattern from <see cref="Template"/>.</param>
    /// <param name="cultureCode">A culture .NET knows, or empty for the default file.</param>
    /// <returns>The relative path, or <see langword="null"/> when <paramref name="cultureCode"/> is not a known culture.</returns>
    public static string? Apply(string template, string cultureCode)
    {
        if (cultureCode.Length > 0 && !CultureCodes.IsKnown(cultureCode))
        {
            return null;
        }

        string token = cultureCode.Length == 0 ? "default" : cultureCode;
        string[] parts = template.Split('/');
        for (int index = 0; index < parts.Length; index++)
        {
            if (parts[index] == "{culture}")
            {
                parts[index] = token;
            }
            else if (parts[index].StartsWith("{culture}", StringComparison.Ordinal))
            {
                parts[index] = token + parts[index]["{culture}".Length..];
            }
        }

        return string.Join('/', parts);
    }

    /// <summary>The stored form of a property path. A name that contains a dot stays one entry in the array.</summary>
    /// <param name="segments">The property names from the root to the string.</param>
    /// <returns>A JSON array.</returns>
    public static string Encode(IReadOnlyList<string> segments) => JsonSerializer.Serialize(segments, PathOptions);

    /// <summary>Reads a path from <see cref="Encode"/>. An unreadable value is an empty list.</summary>
    /// <param name="keyPath">The JSON array stored for a key.</param>
    /// <returns>The property names. Empty when <paramref name="keyPath"/> is blank or not a JSON array of strings.</returns>
    public static IReadOnlyList<string> Decode(string? keyPath)
    {
        if (string.IsNullOrWhiteSpace(keyPath))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<string[]>(keyPath, PathOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static bool TryReadDocument(
        string json,
        string relative,
        string culture,
        List<ExternalJsonEntry> entries,
        out string? error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(json))
        {
            error = $"{relative} is empty.";
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                error = $"{relative} must be a JSON object.";
                return false;
            }

            var segments = new List<string>();
            Walk(document.RootElement, segments, relative, culture, entries);
            return true;
        }
        catch (JsonException ex)
        {
            error = $"{relative} is not valid JSON. {ex.Message}";
            return false;
        }
    }

    private static void Walk(
        JsonElement element,
        List<string> segments,
        string relative,
        string culture,
        List<ExternalJsonEntry> entries)
    {
        foreach (var property in element.EnumerateObject())
        {
            switch (property.Value.ValueKind)
            {
                case JsonValueKind.Object:
                    segments.Add(property.Name);
                    Walk(property.Value, segments, relative, culture, entries);
                    segments.RemoveAt(segments.Count - 1);
                    break;

                case JsonValueKind.String:
                    segments.Add(property.Name);
                    entries.Add(new ExternalJsonEntry(
                        relative,
                        culture,
                        string.Join('.', segments),
                        Encode(segments),
                        segments.ToArray(),
                        property.Value.GetString() ?? ""));
                    segments.RemoveAt(segments.Count - 1);
                    break;
            }
        }
    }

    private static bool TryLoad(string full, out JsonObject root, out string? error)
    {
        root = new JsonObject();
        error = null;
        try
        {
            var parsed = JsonNode.Parse(File.ReadAllText(full));
            if (parsed is not JsonObject obj)
            {
                error = $"{Path.GetFileName(full)} must be a JSON object.";
                return false;
            }

            root = obj;
            return true;
        }
        catch (JsonException ex)
        {
            error = $"{Path.GetFileName(full)} is not valid JSON. {ex.Message}";
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            error = $"Could not read {Path.GetFileName(full)}.";
            return false;
        }
    }

    private static string? Assign(JsonObject root, IReadOnlyList<string> segments, string value)
    {
        JsonObject parent = root;
        for (int index = 0; index < segments.Count - 1; index++)
        {
            string name = segments[index];
            if (parent[name] is null)
            {
                var created = new JsonObject();
                parent[name] = created;
                parent = created;
                continue;
            }

            if (parent[name] is not JsonObject child)
            {
                return "That key would replace a value that is not an object.";
            }

            parent = child;
        }

        parent[segments[^1]] = value;
        return null;
    }

    private static void RemoveKey(JsonObject root, IReadOnlyList<string> segments)
    {
        var stack = new List<JsonObject> { root };
        JsonObject current = root;
        for (int index = 0; index < segments.Count - 1; index++)
        {
            if (current[segments[index]] is not JsonObject child)
            {
                return;
            }

            stack.Add(child);
            current = child;
        }

        current.Remove(segments[^1]);
        for (int index = stack.Count - 1; index >= 1; index--)
        {
            if (stack[index].Count > 0)
            {
                return;
            }

            stack[index - 1].Remove(segments[index - 1]);
        }
    }

    private static void Prune(JsonObject root, HashSet<string> keep)
    {
        PruneObject(root, [], keep);
    }

    private static void PruneObject(JsonObject obj, List<string> prefix, HashSet<string> keep)
    {
        foreach (string name in obj.Select(property => property.Key).ToArray())
        {
            JsonNode? node = obj[name];
            prefix.Add(name);
            if (node is JsonObject child)
            {
                PruneObject(child, prefix, keep);
                if (child.Count == 0)
                {
                    obj.Remove(name);
                }
            }
            else if (IsString(node) && !keep.Contains(Encode(prefix)))
            {
                obj.Remove(name);
            }

            prefix.RemoveAt(prefix.Count - 1);
        }
    }

    private static bool Unchanged(JsonObject root, IReadOnlyList<string> segments, string? value)
    {
        var current = new Dictionary<string, string>(StringComparer.Ordinal);
        Collect(root, [], current);
        bool has = current.TryGetValue(Encode(segments), out string? existing);
        return value is null ? !has : has && existing == value;
    }

    private static bool AlreadyOriginal(JsonObject root, IReadOnlyList<ExternalJsonEntry> entries)
    {
        var current = new Dictionary<string, string>(StringComparer.Ordinal);
        Collect(root, [], current);
        int expected = 0;
        foreach (var entry in entries)
        {
            if (entry.Segments.Count == 0)
            {
                continue;
            }

            expected++;
            if (!current.TryGetValue(entry.KeyPath, out string? value) || value != entry.Value)
            {
                return false;
            }
        }

        return current.Count == expected;
    }

    private static void Collect(JsonObject obj, List<string> prefix, Dictionary<string, string> found)
    {
        foreach (var property in obj)
        {
            prefix.Add(property.Key);
            if (property.Value is JsonObject child)
            {
                Collect(child, prefix, found);
            }
            else if (IsString(property.Value))
            {
                found[Encode(prefix)] = property.Value!.GetValue<string>();
            }

            prefix.RemoveAt(prefix.Count - 1);
        }
    }

    private static string? Save(string full, JsonObject root, bool allowEmpty)
    {
        if (!allowEmpty && root.Count == 0)
        {
            return null;
        }

        string? parent = Path.GetDirectoryName(full);
        string temp = full + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            if (!string.IsNullOrEmpty(parent))
            {
                Directory.CreateDirectory(parent);
            }

            File.WriteAllText(temp, root.ToJsonString(WriteOptions) + Environment.NewLine);
            File.Move(temp, full, overwrite: true);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return $"Could not write {Path.GetFileName(full)}.";
        }
        finally
        {
            if (File.Exists(temp))
            {
                try
                {
                    File.Delete(temp);
                }
                catch (IOException)
                {
                    // The move already took the file, or another write will replace it.
                }
            }
        }
    }

    private static void RemoveEmptyParents(string directory, string full)
    {
        string root = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar);
        var dir = new DirectoryInfo(Path.GetDirectoryName(full)!);
        while (dir.Exists
            && !string.Equals(dir.FullName.TrimEnd(Path.DirectorySeparatorChar), root, StringComparison.OrdinalIgnoreCase))
        {
            if (dir.EnumerateFileSystemInfos().Any())
            {
                return;
            }

            dir.Delete();
            if (dir.Parent is null)
            {
                return;
            }

            dir = dir.Parent;
        }
    }

    private static bool IsCultureToken(string token, string cultureCode)
    {
        if (cultureCode.Length == 0)
        {
            return token.Equals("default", StringComparison.OrdinalIgnoreCase)
                || token.Equals("invariant", StringComparison.OrdinalIgnoreCase)
                || token.Equals("_invariant", StringComparison.OrdinalIgnoreCase);
        }

        return CultureCodes.Normalize(token) == cultureCode && CultureCodes.IsKnown(token);
    }

    private static bool IsString(JsonNode? node) =>
        node is JsonValue value && value.GetValueKind() == JsonValueKind.String;

    private static string? RelativeTo(string root, string path)
    {
        string full = Path.GetFullPath(path);
        string prefix = root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        string relative = Path.GetRelativePath(root, full).Replace('\\', '/');
        return relative.Split('/').Contains("..") ? null : relative;
    }

    private static bool TryFullPath(string directory, string relativePath, out string full, out string? error)
    {
        full = "";
        error = null;
        if (string.IsNullOrWhiteSpace(directory) || string.IsNullOrWhiteSpace(relativePath))
        {
            error = "That file path is not valid.";
            return false;
        }

        if (Path.IsPathRooted(relativePath) || relativePath.Split('/', '\\').Contains(".."))
        {
            error = "That file is outside the folder.";
            return false;
        }

        try
        {
            string root = Path.GetFullPath(directory);
            string combined = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
            string prefix = root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!combined.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                error = "That file is outside the folder.";
                return false;
            }

            full = combined;
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            error = "That file path is not valid.";
            return false;
        }
    }
}

/// <summary>The culture files in one folder and the strings read from them.</summary>
/// <param name="Files">Every culture file, relative to the folder, including files with no strings.</param>
/// <param name="Entries">The strings. Empty files contribute none.</param>
public sealed record ExternalJsonFolder(
    IReadOnlyList<string> Files,
    IReadOnlyList<ExternalJsonEntry> Entries);

/// <summary>One string inside a culture file.</summary>
/// <param name="RelativePath">The file, relative to the folder, with forward slashes.</param>
/// <param name="CultureCode">The culture. Empty is the default file.</param>
/// <param name="Key">The segments joined with a dot.</param>
/// <param name="KeyPath">The segments as a JSON array. A name that contains a dot is one entry.</param>
/// <param name="Segments">The property names from the root to the string.</param>
/// <param name="Value">The text in the file.</param>
public sealed record ExternalJsonEntry(
    string RelativePath,
    string CultureCode,
    string Key,
    string KeyPath,
    IReadOnlyList<string> Segments,
    string Value);
