namespace Localize.Data.MySql;

/// <summary>The MySQL context. Tables are prefixed with <c>Localize_</c> because a MySQL schema is a database.</summary>
public class LocalizeDbContext(DbContextOptions<LocalizeDbContext> options) : LocalizeDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}
