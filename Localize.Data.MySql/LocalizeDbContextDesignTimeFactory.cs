using Microsoft.EntityFrameworkCore.Design;

namespace Localize.Data.MySql;

/// <summary>Used by <c>dotnet ef</c> so migrations can be generated without a host application.</summary>
public class LocalizeDbContextDesignTimeFactory : IDesignTimeDbContextFactory<LocalizeDbContext>
{
    /// <summary>Creates a context for generating migrations.</summary>
    /// <param name="args">Ignored. Design-time uses a fixed local connection.</param>
    /// <returns>A context for database <c>localize_design</c> on localhost.</returns>
    public LocalizeDbContext CreateDbContext(string[] args) =>
        new(LocalizeDbContextFactory.BuildOptions("Server=localhost;Database=localize_design"));
}
