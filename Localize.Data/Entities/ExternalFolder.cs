namespace Localize.Data.Entities;

/// <summary>A folder of JSON language files the admin edits in place.</summary>
public class ExternalFolder : BaseEntity<int>
{
    /// <summary>The tenant key. Empty is the single-tenant scope.</summary>
    public string ScopeId { get; set; } = "";

    /// <summary>The name shown in the admin.</summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// The folder path. A relative path is resolved from the content root. The files stay at this path.
    /// </summary>
    public string Path { get; set; } = "";

    /// <summary>
    /// The culture other languages are compared with. <see langword="null"/> lets the editor choose:
    /// <c>en</c>, then <c>en-US</c>, then the default file, then the culture whose files have the most keys.
    /// Empty is the default file.
    /// </summary>
    public string? DefaultCulture { get; set; }
}

/// <summary>Maps a folder to <see cref="Constants.Tables.ExternalFolders"/>.</summary>
public class ExternalFolderMap : IEntityTypeConfiguration<ExternalFolder>
{
    /// <summary>Maps the name and path and indexes the scope.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<ExternalFolder> builder)
    {
        builder.ToTable(Constants.Tables.ExternalFolders, Constants.Schema);
        builder.HasKey(folder => folder.Id);
        builder.Property(folder => folder.ScopeId).IsRequired().HasMaxLength(Constants.MaxLengths.ScopeId).IsUnicode(false);
        builder.Property(folder => folder.Name).IsRequired().HasMaxLength(Constants.MaxLengths.Name).IsUnicode(true);
        builder.Property(folder => folder.Path).IsRequired().HasMaxLength(Constants.MaxLengths.Path).IsUnicode(true);
        builder.Property(folder => folder.DefaultCulture).HasMaxLength(Constants.MaxLengths.CultureCode).IsUnicode(false);
        builder.HasIndex(folder => folder.ScopeId);
    }
}
