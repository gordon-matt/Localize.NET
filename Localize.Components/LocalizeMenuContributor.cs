using Heroicsoft.NetForge.Components.Navigation;
using Microsoft.Extensions.Localization;

namespace Localize.Components;

/// <summary>Puts the language admin on the host menu. The host places it with <c>AddLocalize()</c>.</summary>
public sealed class LocalizeMenuContributor : INetForgeMenuContributor
{
    /// <summary>The contributor name passed to <c>AddContributor</c>. The value is <c>Localize</c>.</summary>
    public const string ContributorName = "Localize";

    /// <summary>The contributor name. The value is <see cref="ContributorName"/>.</summary>
    public string Name => ContributorName;

    /// <summary>The menu used when the host does not place this contributor. The value is <c>Settings</c>.</summary>
    public string DefaultMenu => "Settings";

    /// <summary>
    /// Adds a Languages item at <see cref="LocalizeRoutes.Languages"/>. It stays active on the string editor
    /// and on the external file pages, which are opened from that page.
    /// </summary>
    /// <param name="group">The menu group that receives the item.</param>
    /// <param name="configure">Adjusts the item after it is built. <see langword="null"/> keeps the title Languages and the globe icon.</param>
    public void Contribute(INetForgeMenuGroupBuilder group, Action<NetForgeMenuItemOptions>? configure) => group.AddCustom(item =>
    {
        item.Title = new LanguagePackLocalizer([])[LocalizeStrings.Common.Languages];
        item.Url = LocalizeRoutes.Languages;
        item.Icon = "globe";
        item.MatchAll = true;
        item.ActivePaths = [LocalizeRoutes.Languages, LocalizeRoutes.Strings, LocalizeRoutes.External];
        configure?.Invoke(item);
    });
}

/// <summary>Places the Localize contributor on a menu group.</summary>
public static class LocalizeMenuExtensions
{
    /// <summary>Adds the Languages link. The callback can retitle it.</summary>
    /// <param name="group">The menu group that receives the contributor.</param>
    /// <param name="configure">Adjusts the menu item. <see langword="null"/> keeps the title Languages and the globe icon.</param>
    /// <returns>The same menu group.</returns>
    public static INetForgeMenuGroupBuilder AddLocalize(
        this INetForgeMenuGroupBuilder group,
        Action<NetForgeMenuItemOptions>? configure = null) =>
        group.AddContributor(LocalizeMenuContributor.ContributorName, configure);
}