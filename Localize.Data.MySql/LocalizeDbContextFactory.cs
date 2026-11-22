namespace Localize.Data.MySql;

/// <summary>Creates MySQL contexts. The migration history table is unqualified.</summary>
public class LocalizeDbContextFactory(string connectionString) : ILocalizeDbContextFactory
{
    private DbContextOptions<LocalizeDbContext> Options => field ??= BuildOptions(connectionString);

    /// <summary>The provider name, <see cref="Constants.DatabaseProviders.MySql"/>.</summary>
    public string ProviderName => Constants.DatabaseProviders.MySql;

    /// <summary>A context for the connection string this factory was created with.</summary>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext() => new LocalizeDbContext(Options);

    /// <summary>A context for another connection string. This factory's own string is left unchanged.</summary>
    /// <param name="connectionString">The MySQL connection string.</param>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext(string connectionString) => new LocalizeDbContext(BuildOptions(connectionString));

    internal static DbContextOptions<LocalizeDbContext> BuildOptions(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LocalizeDbContext>();

        optionsBuilder.UseMySQL(connectionString, mySql => mySql
            .MigrationsAssembly(typeof(LocalizeDbContext).Assembly.GetName().Name)
            .MigrationsHistoryTable(Constants.MigrationsHistoryTable));

        return optionsBuilder.Options;
    }
}
