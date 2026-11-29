namespace Localize.Models;

/// <summary>One key in an external folder, for one language.</summary>
/// <param name="Template">The file pattern, with <c>{culture}</c> where the culture name sits.</param>
/// <param name="KeyPath">The JSON array of property names. This is the key's identity inside the file.</param>
/// <param name="Key">The key shown in the editor.</param>
/// <param name="RelativePath">The file a save writes, relative to the folder.</param>
/// <param name="ReferenceValue">The reference culture's current text, or <see langword="null"/> when that culture has no value.</param>
/// <param name="Value">This culture's current text, or <see langword="null"/> when the file has no value.</param>
/// <param name="OriginalValue">The text copied when the folder was added, or <see langword="null"/> when this culture did not have the key.</param>
public sealed record ExternalStringModel(
    string Template,
    string KeyPath,
    string Key,
    string RelativePath,
    string? ReferenceValue,
    string? Value,
    string? OriginalValue);
