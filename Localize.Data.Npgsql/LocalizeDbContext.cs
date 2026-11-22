namespace Localize.Data.Npgsql;

/// <summary>The PostgreSQL context. Tables live in the <c>localize</c> schema.</summary>
public class LocalizeDbContext(DbContextOptions<LocalizeDbContext> options) : LocalizeDbContextBase(options);
