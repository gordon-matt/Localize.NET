namespace Localize.Properties;

/// <summary>
/// Translated fields on entities in the current scope. The entity keeps the invariant text.
/// Two tenants with the same entity id do not share rows.
/// </summary>
public interface ILocalizablePropertyService
{
    /// <summary>The stored translation of one field, with no culture fallback.</summary>
    /// <param name="cultureCode">The culture. <see langword="null"/>, blank, or invariant looks for an invariant row, which this service does not write.</param>
    /// <param name="entityType">The entity type the row was saved with.</param>
    /// <param name="entityId">The entity key as text.</param>
    /// <param name="property">The property name.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The row, or not found when this scope has none.</returns>
    Task<Result<LocalizablePropertyModel>> FindOneAsync(
        string? cultureCode,
        string entityType,
        string entityId,
        string property,
        CancellationToken cancellationToken = default);

    /// <summary>Stored translations for many entities of one type.</summary>
    /// <param name="cultureCode">The culture. <see langword="null"/>, blank, or invariant looks for invariant rows.</param>
    /// <param name="entityType">The entity type the rows were saved with.</param>
    /// <param name="entityIds">The entity keys. Blank ids are ignored, and an empty list returns no rows.</param>
    /// <param name="property">One property name, or <see langword="null"/> for every property.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The matching rows.</returns>
    Task<Result<IReadOnlyList<LocalizablePropertyModel>>> FindAsync(
        string? cultureCode,
        string entityType,
        IEnumerable<string> entityIds,
        string? property = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts or replaces one field. An empty value deletes the row.
    /// The invariant culture is rejected, because that text stays on the entity.
    /// </summary>
    /// <param name="form">The field to write.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>
    /// The saved field. A deleted row comes back with a null value.
    /// Invalid when the culture is invariant or unknown, or when the type, id, or property is missing or too long.
    /// The message for an invariant culture is "Property translations need a culture. The default text stays on the entity."
    /// </returns>
    Task<Result<LocalizablePropertyModel>> SaveAsync(
        LocalizablePropertyForm form,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes every culture of one entity in the current scope. Succeeds when the entity had no rows.</summary>
    /// <param name="entityType">The entity type the rows were saved with.</param>
    /// <param name="entityId">The entity key as text.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>Success.</returns>
    Task<Result> DeleteForEntityAsync(
        string entityType,
        string entityId,
        CancellationToken cancellationToken = default);
}

/// <summary>Reads one translated field and falls back to the entity's own text.</summary>
public static class LocalizablePropertyServiceExtensions
{
    /// <summary>
    /// The stored translation, or <paramref name="fallback"/> when this culture has no row.
    /// An empty culture returns <paramref name="fallback"/> without a query, because the entity holds that text.
    /// </summary>
    /// <param name="service">The property service.</param>
    /// <param name="cultureCode">The culture. <see langword="null"/>, blank, or invariant returns <paramref name="fallback"/>.</param>
    /// <param name="entityType">The entity type the row was saved with.</param>
    /// <param name="entityId">The entity key as text.</param>
    /// <param name="property">The property name.</param>
    /// <param name="fallback">The entity's own text.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The stored text, or <paramref name="fallback"/> when the row is missing, its value is null, or the lookup fails.</returns>
    public static async Task<string?> ValueOrDefaultAsync(
        this ILocalizablePropertyService service,
        string? cultureCode,
        string entityType,
        string entityId,
        string property,
        string? fallback,
        CancellationToken cancellationToken = default)
    {
        if (CultureCodes.IsInvariant(cultureCode))
        {
            return fallback;
        }

        var found = await service.FindOneAsync(cultureCode, entityType, entityId, property, cancellationToken);
        return found.IsSuccess ? found.Value.Value ?? fallback : fallback;
    }
}
