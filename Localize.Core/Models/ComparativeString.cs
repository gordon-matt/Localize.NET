namespace Localize.Models;

/// <summary>One key shown beside the invariant text and the selected culture.</summary>
/// <param name="Key">The catalog key.</param>
/// <param name="InvariantValue">The invariant text, or <see langword="null"/> when no source has one.</param>
/// <param name="LocalizedValue">This culture's own text, with no parent fallback. <see langword="null"/> when this culture has none.</param>
/// <param name="IsStored"><see langword="true"/> when a database row exists for this culture and key, even when its text is null.</param>
public sealed record ComparativeString(string Key, string? InvariantValue, string? LocalizedValue, bool IsStored)
{
    /// <summary><see langword="true"/> when this culture has its own text, from a file or from a stored row.</summary>
    public bool HasTranslation => LocalizedValue is not null;
}
