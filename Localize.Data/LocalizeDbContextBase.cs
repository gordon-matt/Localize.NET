namespace Localize.Data;

/// <summary>The languages, UI strings, translated entity fields, and external JSON folders.</summary>
public abstract class LocalizeDbContextBase(DbContextOptions options) : DbContext(options)
{
    /// <summary>Languages, one row per scope and culture.</summary>
    public DbSet<Language> Languages => Set<Language>();

    /// <summary>UI string overrides. An empty culture code is the invariant text.</summary>
    public DbSet<LocalizableString> LocalizableStrings => Set<LocalizableString>();

    /// <summary>Translated entity fields. The invariant text stays on the entity.</summary>
    public DbSet<LocalizableProperty> LocalizableProperties => Set<LocalizableProperty>();

    /// <summary>JSON folders edited in place. The original text is in <see cref="ExternalStrings"/>.</summary>
    public DbSet<ExternalFolder> ExternalFolders => Set<ExternalFolder>();

    /// <summary>Original text copied from an external folder when it was added. Reset writes these values back to the files.</summary>
    public DbSet<ExternalString> ExternalStrings => Set<ExternalString>();

    /// <summary>
    /// Whether the provider can hold the tables in <see cref="Constants.Schema"/>. Providers where a
    /// schema is a database (MySQL) or does not exist (SQLite) return <see langword="false"/>, and
    /// get <see cref="Constants.TablePrefix"/> on every table name instead.
    /// </summary>
    protected virtual bool SupportsSchemas => true;

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(LocalizeDbContextBase).Assembly);

        if (SupportsSchemas)
        {
            builder.HasDefaultSchema(Constants.Schema);
            return;
        }

        builder.Model.SetDefaultSchema(null);

        foreach (var entityType in builder.Model.GetEntityTypes().Where(e => e.BaseType is null))
        {
            if (entityType.GetTableName() is not { } tableName)
            {
                continue;
            }

            entityType.SetSchema(null);
            entityType.SetTableName($"{Constants.TablePrefix}{tableName}");
        }
    }
}