using Localize.Data;
using Localize.Data.Sqlite;
using Localize.Languages;
using Localize.Models;
using Localize.Properties;
using Localize.Strings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace Localize.Tests;

public class LocalizationServiceTests
{
    [Fact]
    public async Task Database_overrides_a_language_pack_and_formats_arguments()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var localizer = scope.ServiceProvider.GetRequiredService<IStringLocalizer>();
        var strings = scope.ServiceProvider.GetRequiredService<ILocalizableStringService>();

        using (new CultureSwitch("en-AU"))
        {
            Assert.Equal("Hello", localizer["App/Home.Title"].Value);
            Assert.Equal("Hello Ada", localizer["App/Home.Greeting", "Ada"].Value);
        }

        var saved = await strings.SaveAsync("en-AU", "App/Home.Title", "G'day");
        Assert.True(saved.IsSuccess);

        using (new CultureSwitch("en-AU"))
        {
            Assert.Equal("G'day", localizer["App/Home.Title"].Value);
        }
    }

    [Fact]
    public async Task Property_translation_falls_back_to_the_entity_value()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var properties = scope.ServiceProvider.GetRequiredService<ILocalizablePropertyService>();

        var saved = await properties.SaveAsync(new LocalizablePropertyForm
        {
            CultureCode = "fr-FR",
            EntityType = "Demo.Page",
            EntityId = "1",
            Property = "Title",
            Value = "Accueil",
        });
        Assert.True(saved.IsSuccess);

        Assert.Equal("Accueil", await properties.ValueOrDefaultAsync("fr-FR", "Demo.Page", "1", "Title", "Home"));
        Assert.Equal("Home", await properties.ValueOrDefaultAsync("de-DE", "Demo.Page", "1", "Title", "Home"));
        Assert.Equal("Home", await properties.ValueOrDefaultAsync(null, "Demo.Page", "1", "Title", "Home"));
    }

    [Fact]
    public async Task A_referenced_library_pack_is_edited_from_the_host()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var localizer = scope.ServiceProvider.GetRequiredService<IStringLocalizer>();
        var strings = scope.ServiceProvider.GetRequiredService<ILocalizableStringService>();

        Assert.Equal("Inbox", localizer["Library/Inbox.Title"].Value);
        Assert.Equal("Internal", localizer["Library/Internal.Title"].Value);

        var listed = await strings.ListComparativeAsync(null, "Library/Inbox.Title");
        Assert.True(listed.IsSuccess);
        var row = Assert.Single(listed.Value, item => item.Key == "Library/Inbox.Title");
        Assert.Equal("Inbox", row.InvariantValue);
        Assert.False(row.IsStored);

        var saved = await strings.SaveAsync(null, "Library/Inbox.Title", "Messages");
        Assert.True(saved.IsSuccess);
        Assert.Equal("Messages", localizer["Library/Inbox.Title"].Value);

        var reset = await strings.ResetToPacksAsync();
        Assert.True(reset.IsSuccess);
        Assert.True(reset.Value > 0);
        Assert.Equal("Inbox", localizer["Library/Inbox.Title"].Value);
    }

    [Fact]
    public async Task Editor_lists_pack_keys_and_marks_a_saved_override()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var strings = scope.ServiceProvider.GetRequiredService<ILocalizableStringService>();

        var listed = await strings.ListComparativeAsync("fr-FR", search: null);
        Assert.True(listed.IsSuccess);
        var title = Assert.Single(listed.Value, row => row.Key == "App/Home.Title");
        Assert.Equal("Hello", title.InvariantValue);
        Assert.Null(title.LocalizedValue);
        Assert.False(title.IsStored);

        var saved = await strings.SaveAsync("fr-FR", "App/Home.Title", "Bonjour");
        Assert.True(saved.IsSuccess);

        listed = await strings.ListComparativeAsync("fr-FR", search: null);
        title = Assert.Single(listed.Value, row => row.Key == "App/Home.Title");
        Assert.Equal("Bonjour", title.LocalizedValue);
        Assert.True(title.IsStored);
    }

    [Fact]
    public async Task Import_accepts_an_inferno_pack_and_adds_the_language_switched_off()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var strings = scope.ServiceProvider.GetRequiredService<ILocalizableStringService>();
        var languages = scope.ServiceProvider.GetRequiredService<ILanguageService>();

        const string json = """
            {
              "CultureCode": "fr-FR",
              "LocalizedStrings": { "App/Home.Title": "Accueil" }
            }
            """;

        var imported = await strings.ImportAsync(json);
        Assert.True(imported.IsSuccess);
        Assert.True(imported.Value.LanguageCreated);
        Assert.Equal(1, imported.Value.Added);

        var listed = await languages.ListAsync();
        var french = Assert.Single(listed.Value, language => language.CultureCode == "fr-FR");
        Assert.False(french.IsEnabled);
    }

    [Fact]
    public async Task Pack_languages_offer_a_culture_until_it_is_added()
    {
        await using var database = new TestDatabase(services => services.AddSingleton<ILanguagePack, FrenchLibraryPack>());
        using var scope = database.Services.CreateScope();
        var languages = scope.ServiceProvider.GetRequiredService<ILanguageService>();

        var shipped = await languages.ListPackLanguagesAsync();
        Assert.True(shipped.IsSuccess);
        var finnish = Assert.Single(shipped.Value, pack => pack.CultureCode == "fi");
        Assert.Equal(2, finnish.KeyCount);
        Assert.False(finnish.IsRightToLeft);
        string library = Assert.Single(finnish.Libraries);
        Assert.Equal("Localize.Tests", library);
        Assert.DoesNotContain("Version", library, StringComparison.Ordinal);
        Assert.Contains(shipped.Value, pack => pack.CultureCode == "fr-FR" && pack.Libraries.Contains("Localize.Components"));

        var saved = await languages.SaveAsync(new LanguageForm
        {
            Name = finnish.Name,
            CultureCode = finnish.CultureCode,
            IsRightToLeft = finnish.IsRightToLeft,
            IsEnabled = true,
        });
        Assert.True(saved.IsSuccess);
        Assert.True(saved.Value.IsEnabled);

        shipped = await languages.ListPackLanguagesAsync();
        Assert.True(shipped.IsSuccess);
        Assert.DoesNotContain(shipped.Value, pack => pack.CultureCode == "fi");
    }

    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), "localize-tests", Guid.NewGuid().ToString("N"));
        private readonly ServiceProvider provider;

        public TestDatabase(Action<IServiceCollection>? configure = null)
        {
            Directory.CreateDirectory(directory);
            var services = new ServiceCollection();
            services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
            services.AddLocalize(options =>
            {
                options.AutoMigrate = false;
                options.SeedDefaultLanguage = false;
                options.TrackMissingKeys = false;
            });
            services.AddSingleton<ILanguagePack, SamplePack>();
            configure?.Invoke(services);
            services.AddLocalizeSqlite($"Data Source={Path.Combine(directory, "localize.db")}");
            provider = services.BuildServiceProvider();

            using var context = provider.GetRequiredService<ILocalizeDbContextFactory>().GetContext();
            context.Database.EnsureCreated();
        }

        public IServiceProvider Services => provider;

        public async ValueTask DisposeAsync()
        {
            await provider.DisposeAsync();
            try
            {
                Directory.Delete(directory, recursive: true);
            }
            catch (IOException)
            {
                // SQLite can keep the file open for a moment. The temp folder is unique.
            }
        }
    }

    private sealed class FrenchLibraryPack : ILanguagePack
    {
        public string? CultureCode => "fi";

        public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
        {
            ["Library/Inbox.Title"] = "Boîte",
            ["Library/Empty"] = "Vide",
        };
    }

    private sealed class SamplePack : ILanguagePack
    {
        public string? CultureCode => null;

        public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
        {
            ["App/Home.Title"] = "Hello",
            ["App/Home.Greeting"] = "Hello {0}",
        };
    }

    private sealed class CultureSwitch : IDisposable
    {
        private readonly CultureInfo previous = CultureInfo.CurrentUICulture;

        public CultureSwitch(string culture)
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        }

        public void Dispose() => CultureInfo.CurrentUICulture = previous;
    }
}