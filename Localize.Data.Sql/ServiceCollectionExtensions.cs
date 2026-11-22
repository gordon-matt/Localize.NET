using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Localize.Data.Sql;

/// <summary>Registers the SQL Server store for languages, strings, and entity fields.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Stores languages and strings in SQL Server, and attaches the storage services when
        /// <c>AddLocalize</c> has run. Either call can come first.
        /// </summary>
        /// <param name="connectionString">The SQL Server connection string.</param>
        /// <returns>The same service collection. An existing Localize context factory is replaced.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is <see langword="null"/> or whitespace.</exception>
        public IServiceCollection AddLocalizeSqlServer(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<ILocalizeDbContextFactory>();
            services.AddSingleton<ILocalizeDbContextFactory>(new LocalizeDbContextFactory(connectionString));
            LocalizeProviderRegistry.Attach?.Invoke(services);
            return services;
        }
    }
}
