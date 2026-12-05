using Microsoft.AspNetCore.Components.Web;

namespace Localize.Components;

/// <summary>
/// Top-bar menu of the languages a visitor can choose.
/// Enabled database languages are used when a Localize database is registered.
/// Otherwise the menu lists the cultures that shipped language packs translate.
/// Nothing is drawn when that list is empty.
/// </summary>
public partial class LanguageMenu
{
    private IReadOnlyList<CultureChoice> items = [];
    private bool open;

    [Inject]
    private IServiceProvider Services { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string Label
    {
        get
        {
            var culture = CultureInfo.CurrentUICulture;
            return culture.Name.Length == 0 ? "Languages" : culture.NativeName;
        }
    }

    /// <inheritdoc/>
    protected override async Task OnInitializedAsync() =>
        items = await LanguageChoices.ListAsync(Services);

    private void Toggle() => open = !open;

    private void Close() => open = false;

    private void OnKeyDown(KeyboardEventArgs args)
    {
        if (args.Key == "Escape")
        {
            open = false;
        }
    }

    private bool IsCurrent(string culture)
    {
        string current = CultureInfo.CurrentUICulture.Name;
        if (string.Equals(current, culture, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // en-US uses the "en" row when the list has no en-US entry of its own.
        return current.StartsWith(culture + "-", StringComparison.OrdinalIgnoreCase)
            && !items.Any(item => string.Equals(item.Code, current, StringComparison.OrdinalIgnoreCase));
    }

    private string Href(string culture)
    {
        string path = Navigation.ToAbsoluteUri(Navigation.Uri).PathAndQuery;
        return $"{LocalizeRoutes.Culture}/{Uri.EscapeDataString(culture)}?returnUrl={Uri.EscapeDataString(path)}";
    }
}