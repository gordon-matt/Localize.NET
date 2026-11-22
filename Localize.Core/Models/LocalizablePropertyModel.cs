namespace Localize.Models;

/// <summary>One stored translation of an entity field.</summary>
/// <param name="Id">The row id. Zero when a save deleted the row.</param>
/// <param name="CultureCode">The culture. Empty is not stored for a property.</param>
/// <param name="EntityType">The entity type the caller supplied.</param>
/// <param name="EntityId">The entity key as text.</param>
/// <param name="Property">The property name.</param>
/// <param name="Value">The stored text, or <see langword="null"/> when the row was deleted.</param>
public sealed record LocalizablePropertyModel(
    int Id,
    string CultureCode,
    string EntityType,
    string EntityId,
    string Property,
    string? Value);
