using Microsoft.Data.Sqlite;

namespace Localize.Data.Sqlite;

/// <summary>Creates SQLite contexts, turns foreign keys on, and creates the folder that holds the database file.</summary>
public class LocalizeDbContextFactory(string connectionString) : ILocalizeDbContextFactory
{
    private DbContextOptions<LocalizeDbContext> Options => field ??= BuildOptions(connectionString);

    /// <summary>The provider name, <see cref="Constants.DatabaseProviders.Sqlite"/>.</summary>
    public string ProviderName => Constants.DatabaseProviders.Sqlite;

    /// <summary>A context for the connection string this factory was created with.</summary>
    /// <returns>A new context. The caller disposes it. A file database's folder is created when it is missing.</returns>
    public DbContext GetContext() => new LocalizeDbContext(Options);

    /// <summary>A context for another connection string. This factory's own string is left unchanged.</summary>
    /// <param name="connectionString">The SQLite connection string. A file path's folder is created when it is missing. <c>:memory:</c> is left alone.</param>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext(string connectionString) => new LocalizeDbContext(BuildOptions(connectionString));

    internal static DbContextOptions<LocalizeDbContext> BuildOptions(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LocalizeDbContext>();

        optionsBuilder.UseSqlite(Prepare(connectionString), sqlite => sqlite
            .MigrationsAssembly(typeof(LocalizeDbContext).Assembly.GetName().Name)
            .MigrationsHistoryTable(Constants.MigrationsHistoryTable));

        return optionsBuilder.Options;
    }

    /// <summary>
    /// Creates the database's folder. SQLite creates a missing file but not a missing directory,
    /// and turns foreign keys on.
    /// </summary>
    private static string Prepare(string connectionString)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString) { ForeignKeys = true };

        if (builder.DataSource is { Length: > 0 } dataSource
            && !dataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase)
            && builder.Mode != SqliteOpenMode.Memory
            && Path.GetDirectoryName(Path.GetFullPath(dataSource)) is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
        }

        return builder.ToString();
    }
}
