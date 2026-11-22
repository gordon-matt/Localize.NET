namespace Localize.Data.Sql;

/// <summary>The SQL Server context. Tables live in the <c>localize</c> schema.</summary>
public class LocalizeDbContext(DbContextOptions<LocalizeDbContext> options) : LocalizeDbContextBase(options);
