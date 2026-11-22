namespace Localize.Data.Entities;

/// <summary>
/// A translated field on some other entity. The invariant text stays on that entity.
/// Callers pass <c>typeof(T).FullName</c>, the entity id as text, and the property name.
/// </summary>
public class LocalizableProperty : BaseEntity<int>
{
    /// <summary>The tenant key. Empty is the single-tenant scope.</summary>
    public string ScopeId { get; set; } = "";

    /// <summary>The culture. The invariant culture is not written here.</summary>
    public string CultureCode { get; set; } = "";

    /// <summary>The entity type the caller supplied, usually the type's full name.</summary>
    public string EntityType { get; set; } = "";

    /// <summary>The entity key as text.</summary>
    public string EntityId { get; set; } = "";

    /// <summary>The property name.</summary>
    public string Property { get; set; } = "";

    /// <summary>The translated text. <see langword="null"/> means the row should not be used.</summary>
    public string? Value { get; set; }
}

/// <summary>Maps a field translation to <see cref="Constants.Tables.LocalizableProperties"/> with a unique scope, culture, entity, and property.</summary>
public class LocalizablePropertyMap : IEntityTypeConfiguration<LocalizableProperty>
{
    /// <summary>Maps that combination as unique and limits each column to <see cref="Constants.MaxLengths"/>.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<LocalizableProperty> builder)
    {
        builder.ToTable(Constants.Tables.LocalizableProperties, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.ScopeId).IsRequired().HasMaxLength(Constants.MaxLengths.ScopeId).IsUnicode(false);
        builder.Property(m => m.CultureCode).IsRequired().HasMaxLength(Constants.MaxLengths.CultureCode).IsUnicode(false);
        builder.Property(m => m.EntityType).IsRequired().HasMaxLength(Constants.MaxLengths.EntityType).IsUnicode(false);
        builder.Property(m => m.EntityId).IsRequired().HasMaxLength(Constants.MaxLengths.EntityId).IsUnicode(false);
        builder.Property(m => m.Property).IsRequired().HasMaxLength(Constants.MaxLengths.Property).IsUnicode(false);
        builder.Property(m => m.Value).IsUnicode(true);
        builder.HasIndex(m => new { m.ScopeId, m.CultureCode, m.EntityType, m.EntityId, m.Property }).IsUnique();
    }
}
