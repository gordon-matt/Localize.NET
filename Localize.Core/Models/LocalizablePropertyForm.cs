namespace Localize.Models;

/// <summary>
/// A translated field on an entity. The invariant value stays on the entity.
/// <see cref="EntityType"/> is usually <c>typeof(T).FullName</c> and <see cref="EntityId"/> is the key as text.
/// </summary>
public sealed class LocalizablePropertyForm
{
    /// <summary>The culture to write. The invariant culture is rejected, because that text stays on the entity.</summary>
    public string? CultureCode { get; set; }

    /// <summary>The entity type, usually the type's full name. Required, and at most 256 characters.</summary>
    public string EntityType { get; set; } = "";

    /// <summary>The entity key as text. Required, and at most 64 characters.</summary>
    public string EntityId { get; set; } = "";

    /// <summary>The property name. Required, and at most 128 characters.</summary>
    public string Property { get; set; } = "";

    /// <summary><see langword="null"/> or empty deletes the stored translation and the entity's own text is used again.</summary>
    public string? Value { get; set; }
}
