using Heroicsoft.NetForge.Components;
using Heroicsoft.NetForge.Components.Toasts;

namespace Localize.Components;

/// <summary>Registers the language switch on a NetForge shell.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the language menu in the top bar. A second call is ignored.
        /// A Razor library calls this from its own registration. The host does not also call
        /// <c>AddLocalizeAdmin</c> unless it wants the admin.
        /// Pair with <see cref="LocalizeCultureEndpointExtensions.MapLocalizeCulture"/> and
        /// <see cref="LocalizeCultureApplicationBuilderExtensions.UseLocalize"/>.
        /// </summary>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddLocalizeLanguageSwitch()
        {
            services.AddOptions<LocalizeOptions>();
            if (!services.Any(descriptor => descriptor.ServiceType == typeof(ToastService)))
            {
                services.AddNetForgeComponents();
            }

            services.AddNetForgeToolbarItem<LanguageMenu>();
            return services;
        }
    }
}