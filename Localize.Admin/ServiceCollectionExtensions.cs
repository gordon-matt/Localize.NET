using Heroicsoft.NetForge.Components;
using Localize.Components;

namespace Localize.Admin;

/// <summary>Registers the Blazor admin, its menu contributor, and the language menu.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the Blazor admin, its menu contributor, and the language menu in the top bar.
        /// Pass the same options here or call <c>AddLocalize</c> yourself first. Add a database with
        /// <c>AddLocalizeSqlite</c> or one of its siblings, and add this assembly to <c>ForgeRouter.AdditionalAssemblies</c>.
        /// The language menu is registered once. A Razor library can register that same menu with
        /// <c>AddLocalizeLanguageSwitch</c> without this admin.
        /// </summary>
        /// <param name="configure">Adjusts the options passed to <c>AddLocalize</c>. <see langword="null"/> keeps the defaults.</param>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddLocalizeAdmin(Action<LocalizeOptions>? configure = null)
        {
            services.AddLocalizeLanguageSwitch();
            services.AddLocalize(configure);
            services.AddNetForgeMenuContributor<LocalizeMenuContributor>();
            return services;
        }
    }
}