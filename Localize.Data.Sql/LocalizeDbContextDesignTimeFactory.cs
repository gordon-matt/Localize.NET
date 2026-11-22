using Microsoft.EntityFrameworkCore.Design;

namespace Localize.Data.Sql;

/// <summary>Used by <c>dotnet ef</c> so migrations can be generated without a host application.</summary>
public class LocalizeDbContextDesignTimeFactory : IDesignTimeDbContextFactory<LocalizeDbContext>
{
    /// <summary>Creates a context for generating migrations.</summary>
    /// <param name="args">Ignored. Design-time uses a fixed LocalDB connection.</param>
    /// <returns>A context for LocalDB database <c>localize_design</c> with a trusted connection.</returns>
    public LocalizeDbContext CreateDbContext(string[] args) =>
        new(LocalizeDbContextFactory.BuildOptions("Server=(localdb)\\mssqllocaldb;Database=localize_design;Trusted_Connection=True;TrustServerCertificate=True"));
}
