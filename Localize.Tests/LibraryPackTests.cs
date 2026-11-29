using Localize.Sources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace Localize.Tests;

public class LibraryPackTests
{
    [Fact]
    public void A_marked_pack_is_read_without_the_host_registering_it()
    {
        using var provider = Build(discover: true);
        using var scope = provider.CreateScope();
        var localizer = scope.ServiceProvider.GetRequiredService<IStringLocalizer>();

        Assert.Equal("Inbox", localizer["Library/Inbox.Title"].Value);
        Assert.Equal("Internal", localizer["Library/Internal.Title"].Value);
    }

    [Fact]
    public void A_host_registration_of_the_same_class_is_the_one_that_is_read()
    {
        LocalizePacks.Add(new OwnedPack("library"));
        using var provider = Build(discover: false, new OwnedPack("host"));
        using var scope = provider.CreateScope();
        var source = scope.ServiceProvider.GetRequiredService<LanguagePackSource>();

        Assert.Equal("host", source.GetAll("", "")["Owned/Title"]);
    }

    [Fact]
    public void Add_accepts_a_dictionary_for_one_culture()
    {
        LocalizePacks.Add("fr-FR", new Dictionary<string, string>
        {
            ["Library/Added.Title"] = "Boîte",
            ["Library/Skipped"] = null!,
        });

        using var provider = Build(discover: false);
        using var scope = provider.CreateScope();
        var source = scope.ServiceProvider.GetRequiredService<LanguagePackSource>();

        Assert.Equal("Boîte", source.GetAll("", "fr-FR")["Library/Added.Title"]);
        Assert.False(source.GetAll("", "fr-FR").ContainsKey("Library/Skipped"));
        Assert.False(source.GetAll("", "").ContainsKey("Library/Added.Title"));
    }

    [Fact]
    public void A_host_pack_replaces_the_same_key_from_a_library()
    {
        using var provider = Build(discover: true, new HostOverlapPack());
        using var scope = provider.CreateScope();
        var source = scope.ServiceProvider.GetRequiredService<LanguagePackSource>();

        Assert.Equal("host", source.GetAll("", "")["Overlap/Title"]);
        Assert.Equal("library-only", source.GetAll("", "")["Overlap/LibraryOnly"]);
    }

    private static ServiceProvider Build(bool discover, params ILanguagePack[] packs)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLocalize(options => options.DiscoverLibraryPacks = discover);
        foreach (var pack in packs)
        {
            services.AddSingleton(pack);
        }

        return services.BuildServiceProvider();
    }

    private sealed class OwnedPack(string title) : ILanguagePack
    {
        public string? CultureCode => null;

        public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
        {
            ["Owned/Title"] = title,
        };
    }

    private sealed class HostOverlapPack : ILanguagePack
    {
        public string? CultureCode => null;

        public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
        {
            ["Overlap/Title"] = "host",
        };
    }
}

/// <summary>A public pack, the usual shape for a NuGet library.</summary>
[LocalizePack]
public sealed class LibraryInboxPack : ILanguagePack
{
    public string? CultureCode => null;

    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
    {
        ["Library/Inbox.Title"] = "Inbox",
        ["Overlap/Title"] = "library",
        ["Overlap/LibraryOnly"] = "library-only",
    };
}

/// <summary>An internal pack is discovered as well. The host does not need to see the class.</summary>
[LocalizePack]
internal sealed class LibraryInternalPack : ILanguagePack
{
    public string? CultureCode => null;

    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
    {
        ["Library/Internal.Title"] = "Internal",
    };
}