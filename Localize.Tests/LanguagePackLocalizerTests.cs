using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace Localize.Tests;

public class LanguagePackLocalizerTests
{
    [Fact]
    public void A_marked_pack_is_served_without_AddLocalize()
    {
        var localizer = new LanguagePackLocalizer([]);

        var title = localizer["Library/Inbox.Title"];

        Assert.False(title.ResourceNotFound);
        Assert.Equal("Inbox", title.Value);
    }

    [Fact]
    public void The_request_culture_wins_and_the_invariant_pack_fills_the_rest()
    {
        var localizer = new LanguagePackLocalizer([new FrenchInboxPack()]);
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
        try
        {
            Assert.Equal("Boîte", localizer["Library/Inbox.Title"].Value);
            Assert.Equal("Internal", localizer["Library/Internal.Title"].Value);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public void The_indexer_returns_the_pack_and_reports_a_missing_key()
    {
        IStringLocalizer localizer = new MissingLocalizer();

        Assert.Equal("Inbox", new LanguagePackLocalizer([])["Library/Inbox.Title"].Value);
        Assert.Equal("Library/Missing", localizer["Library/Missing"].Value);
    }

    [Fact]
    public void AddLocalize_isLibrary_leaves_a_host_localizer_in_place()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IStringLocalizer>(new MissingLocalizer());
        services.AddLocalize(isLibrary: true);

        using var provider = services.BuildServiceProvider();

        Assert.IsType<MissingLocalizer>(provider.GetRequiredService<IStringLocalizer>());
        Assert.DoesNotContain(services, descriptor => descriptor.ServiceType == typeof(ILocalizationCatalog));
    }

    [Fact]
    public void AddLocalize_isLibrary_false_registers_the_catalog()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IStringLocalizer>(new MissingLocalizer());
        services.AddLocalize(isLibrary: false, options => options.JsonDirectory = "Strings");

        using var provider = services.BuildServiceProvider();

        Assert.Equal("Strings", provider.GetRequiredService<IOptions<LocalizeOptions>>().Value.JsonDirectory);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(ILocalizationCatalog));
        Assert.DoesNotContain(services, descriptor => descriptor.ImplementationInstance is MissingLocalizer);
    }

    private sealed class FrenchInboxPack : ILanguagePack
    {
        public string? CultureCode => "fr-FR";

        public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
        {
            ["Library/Inbox.Title"] = "Boîte",
        };
    }

    private sealed class MissingLocalizer : IStringLocalizer
    {
        public LocalizedString this[string name] => new(name, name, resourceNotFound: true);

        public LocalizedString this[string name, params object[] arguments] => this[name];

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }
}