using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Localize.Data.MySql;

/// <summary>Registers the MySQL store for languages, strings, and entity fields.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Stores languages and strings in MySQL, and attaches the storage services when
        /// <c>AddLocalize</c> has run. Either call can come first.
        /// </summary>
        /// <param name="connectionString">The MySQL connection string.</param>
        /// <returns>The same service collection. An existing Localize context factory is replaced.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is <see langword="null"/> or whitespace.</exception>
        public IServiceCollection AddLocalizeMySql(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<ILocalizeDbContextFactory>();
            services.AddSingleton<ILocalizeDbContextFactory>(new LocalizeDbContextFactory(connectionString));
            LocalizeProviderRegistry.Attach?.Invoke(services);
            return services;
        }
    }
}
