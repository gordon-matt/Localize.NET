namespace Localize.Data.Entities;

/// <summary>A language offered in one scope. The culture is unique within that scope.</summary>
public class Language : BaseEntity<int>
{
    /// <summary>The tenant key. Empty is the single-tenant scope.</summary>
    public string ScopeId { get; set; } = "";

    /// <summary>The name shown in the admin and the culture switch.</summary>
    public string Name { get; set; } = "";

    /// <summary>The culture code. It is not changed when the row is updated.</summary>
    public string CultureCode { get; set; } = "";

    /// <summary><see langword="true"/> when the culture is written right to left.</summary>
    public bool IsRightToLeft { get; set; }

    /// <summary><see langword="false"/> hides the language from the culture switch. Stored strings are still resolved.</summary>
    public bool IsEnabled { get; set; }

    /// <summary>The position in the language list. Lower comes first.</summary>
    public int SortOrder { get; set; }
}

/// <summary>Maps a language to <see cref="Constants.Tables.Languages"/> with a unique scope and culture.</summary>
public class LanguageMap : IEntityTypeConfiguration<Language>
{
    /// <summary>Maps the scope and culture as a unique pair and limits each column to <see cref="Constants.MaxLengths"/>.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        builder.ToTable(Constants.Tables.Languages, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.ScopeId).IsRequired().HasMaxLength(Constants.MaxLengths.ScopeId).IsUnicode(false);
        builder.Property(m => m.Name).IsRequired().HasMaxLength(Constants.MaxLengths.Name).IsUnicode(true);
        builder.Property(m => m.CultureCode).IsRequired().HasMaxLength(Constants.MaxLengths.CultureCode).IsUnicode(false);
        builder.Property(m => m.IsRightToLeft).IsRequired();
        builder.Property(m => m.IsEnabled).IsRequired();
        builder.Property(m => m.SortOrder).IsRequired();
        builder.HasIndex(m => new { m.ScopeId, m.CultureCode }).IsUnique();
    }
}
