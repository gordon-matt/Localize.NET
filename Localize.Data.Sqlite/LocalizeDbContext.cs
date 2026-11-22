namespace Localize.Data.Sqlite;

/// <summary>The SQLite context. Tables are prefixed with <c>Localize_</c> because SQLite has no schema.</summary>
public class LocalizeDbContext(DbContextOptions<LocalizeDbContext> options) : LocalizeDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}
