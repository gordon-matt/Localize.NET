namespace Localize.Data.Entities;

/// <summary>
/// One original string from an external folder, copied when the folder was added.
/// Reset writes these values back. Later edits change the file and leave this row alone.
/// An empty <see cref="KeyPath"/> marks a language file that had no strings, so reset still keeps the file.
/// </summary>
public class ExternalString : BaseEntity<int>
{
    /// <summary>The folder this original belongs to.</summary>
    public int FolderId { get; set; }

    /// <summary>The file, relative to the folder, with forward slashes. <c>fr.json</c> or <c>fr/translations.json</c>.</summary>
    public string RelativePath { get; set; } = "";

    /// <summary>The culture of that file. Empty is the default file, <c>default.json</c>.</summary>
    public string CultureCode { get; set; } = "";

    /// <summary>The key shown in the editor. Segments are joined with a dot.</summary>
    public string TextKey { get; set; } = "";

    /// <summary>The JSON array of property names from the file root to the string. This is what reset writes.</summary>
    public string KeyPath { get; set; } = "";

    /// <summary>The text the file had when the folder was added. <see langword="null"/> on a file marker.</summary>
    public string? TextValue { get; set; }

    /// <summary>SHA-256 of the relative path and <see cref="KeyPath"/>. Unique within the folder.</summary>
    public string Fingerprint { get; set; } = "";
}

/// <summary>Maps an original string to <see cref="Constants.Tables.ExternalStrings"/>.</summary>
public class ExternalStringMap : IEntityTypeConfiguration<ExternalString>
{
    /// <summary>Maps the file, key, and fingerprint. The fingerprint is unique per folder.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<ExternalString> builder)
    {
        builder.ToTable(Constants.Tables.ExternalStrings, Constants.Schema);
        builder.HasKey(row => row.Id);
        builder.Property(row => row.RelativePath).IsRequired().HasMaxLength(Constants.MaxLengths.RelativePath).IsUnicode(true);
        builder.Property(row => row.CultureCode).IsRequired().HasMaxLength(Constants.MaxLengths.CultureCode).IsUnicode(false);
        builder.Property(row => row.TextKey).IsRequired().HasMaxLength(Constants.MaxLengths.TextKey).IsUnicode(true);
        builder.Property(row => row.KeyPath).IsRequired().HasMaxLength(Constants.MaxLengths.KeyPath).IsUnicode(true);
        builder.Property(row => row.TextValue).IsUnicode(true);
        builder.Property(row => row.Fingerprint).IsRequired().HasMaxLength(Constants.MaxLengths.Fingerprint).IsUnicode(false);
        builder.HasIndex(row => new { row.FolderId, row.Fingerprint }).IsUnique();
    }
}
