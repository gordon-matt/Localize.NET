namespace Localize.Data.Entities;

/// <summary>One translated UI string. An empty <see cref="CultureCode"/> is the invariant value.</summary>
public class LocalizableString : BaseEntity<int>
{
    /// <summary>The tenant key. Empty is the single-tenant scope.</summary>
    public string ScopeId { get; set; } = "";

    /// <summary>The culture. Empty is the invariant text.</summary>
    public string CultureCode { get; set; } = "";

    /// <summary>The catalog key. Together with the scope and culture it is unique.</summary>
    public string TextKey { get; set; } = "";

    /// <summary>The stored text. <see langword="null"/> is skipped when the catalog reads the row, so a file can supply the key.</summary>
    public string? TextValue { get; set; }
}

/// <summary>Maps a string to <see cref="Constants.Tables.LocalizableStrings"/> with a unique scope, culture, and key.</summary>
public class LocalizableStringMap : IEntityTypeConfiguration<LocalizableString>
{
    /// <summary>Maps the scope, culture, and key as a unique triple and limits each column to <see cref="Constants.MaxLengths"/>.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<LocalizableString> builder)
    {
        builder.ToTable(Constants.Tables.LocalizableStrings, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.ScopeId).IsRequired().HasMaxLength(Constants.MaxLengths.ScopeId).IsUnicode(false);
        builder.Property(m => m.CultureCode).IsRequired().HasMaxLength(Constants.MaxLengths.CultureCode).IsUnicode(false);
        builder.Property(m => m.TextKey).IsRequired().HasMaxLength(Constants.MaxLengths.TextKey).IsUnicode(true);
        builder.Property(m => m.TextValue).IsUnicode(true);
        builder.HasIndex(m => new { m.ScopeId, m.CultureCode, m.TextKey }).IsUnique();
    }
}
