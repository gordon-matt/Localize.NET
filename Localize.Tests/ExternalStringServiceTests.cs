using System.Text.Json;
using Localize.Data;
using Microsoft.EntityFrameworkCore;
using Localize.Data.Entities;
using Localize.Data.Sqlite;
using Localize.External;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Localize.Tests;

public class ExternalStringServiceTests
{
    [Fact]
    public async Task Adding_a_folder_copies_the_originals_and_reset_writes_them_back()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var external = scope.ServiceProvider.GetRequiredService<IExternalStringService>();
        string folder = database.CreateFolder(new Dictionary<string, string>
        {
            ["en.json"] = """{ "hello": "Hello", "bye": "Bye" }""",
            ["fr.json"] = """{ "hello": "Bonjour" }""",
        });

        var added = await external.AddAsync(folder, "Sample");
        Assert.True(added.IsSuccess);
        Assert.Equal(2, added.Value.Languages);
        Assert.Equal(2, added.Value.Keys);

        Assert.Equal(3, CountRows(scope.ServiceProvider, added.Value.Id));
        Assert.Equal("Hello", Original(scope.ServiceProvider, added.Value.Id, "en", "hello"));

        var french = await external.ListStringsAsync(added.Value.Id, "fr");
        Assert.True(french.IsSuccess);
        Assert.Equal("en", french.Value.ReferenceCulture);
        var bye = Assert.Single(french.Value.Strings, item => item.Key == "bye");
        Assert.Null(bye.Value);
        Assert.Equal("Bye", bye.ReferenceValue);
        Assert.Null(bye.OriginalValue);

        var saved = await external.SaveAsync(added.Value.Id, "fr", bye.Template, bye.KeyPath, "Salut");
        Assert.True(saved.IsSuccess);
        using (var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "fr.json"))))
        {
            Assert.Equal("Salut", document.RootElement.GetProperty("bye").GetString());
            Assert.Equal("Bonjour", document.RootElement.GetProperty("hello").GetString());
        }

        Assert.Equal(3, CountRows(scope.ServiceProvider, added.Value.Id));
        Assert.Null(Original(scope.ServiceProvider, added.Value.Id, "fr", "bye"));

        File.WriteAllText(Path.Combine(folder, "es.json"), """{ "hello": "Hola" }""");
        var reset = await external.ResetAsync(added.Value.Id);
        Assert.True(reset.IsSuccess);

        using (var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "fr.json"))))
        {
            Assert.Equal("Bonjour", document.RootElement.GetProperty("hello").GetString());
            Assert.False(document.RootElement.TryGetProperty("bye", out _));
        }

        using (var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "en.json"))))
        {
            Assert.Equal("Hello", document.RootElement.GetProperty("hello").GetString());
        }

        Assert.False(File.Exists(Path.Combine(folder, "es.json")));
    }

    [Fact]
    public async Task A_chosen_default_language_is_used_when_english_is_missing()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var external = scope.ServiceProvider.GetRequiredService<IExternalStringService>();
        string folder = database.CreateFolder(new Dictionary<string, string>
        {
            ["de.json"] = """{ "hello": "Hallo", "bye": "Tschüss" }""",
            ["fr.json"] = """{ "hello": "Bonjour" }""",
        });

        var added = await external.AddAsync(folder, "Sample");
        Assert.True(added.IsSuccess);

        var before = await external.ListStringsAsync(added.Value.Id, "fr");
        Assert.Equal("de", before.Value.ReferenceCulture);

        var chosen = await external.SetDefaultCultureAsync(added.Value.Id, "fr");
        Assert.True(chosen.IsSuccess);

        var after = await external.ListStringsAsync(added.Value.Id, "de");
        Assert.Equal("fr", after.Value.ReferenceCulture);
        var bye = Assert.Single(after.Value.Strings, item => item.Key == "bye");
        Assert.Null(bye.ReferenceValue);
        Assert.Equal("Tschüss", bye.Value);

        var missing = await external.SetDefaultCultureAsync(added.Value.Id, "es");
        Assert.False(missing.IsSuccess);
    }

    [Fact]
    public async Task The_same_folder_cannot_be_added_twice_and_remove_leaves_the_files()
    {
        await using var database = new TestDatabase();
        using var scope = database.Services.CreateScope();
        var external = scope.ServiceProvider.GetRequiredService<IExternalStringService>();
        string folder = database.CreateFolder(new Dictionary<string, string>
        {
            ["en.json"] = """{ "hello": "Hello" }""",
        });

        var added = await external.AddAsync(folder, "Sample");
        Assert.True(added.IsSuccess);
        var again = await external.AddAsync(folder + Path.DirectorySeparatorChar, "Other");
        Assert.False(again.IsSuccess);

        var removed = await external.RemoveAsync(added.Value.Id);
        Assert.True(removed.IsSuccess);
        Assert.Equal("Hello", JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "en.json"))).RootElement.GetProperty("hello").GetString());
        Assert.Equal(0, CountRows(scope.ServiceProvider, added.Value.Id));
    }

    private static int CountRows(IServiceProvider services, int folderId)
    {
        using var context = services.GetRequiredService<ILocalizeDbContextFactory>().GetContext();
        return context.Set<ExternalString>().Count(row => row.FolderId == folderId);
    }

    private static string? Original(IServiceProvider services, int folderId, string culture, string key)
    {
        using var context = services.GetRequiredService<ILocalizeDbContextFactory>().GetContext();
        return context.Set<ExternalString>()
            .SingleOrDefault(row => row.FolderId == folderId && row.CultureCode == culture && row.TextKey == key)
            ?.TextValue;
    }

    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), "localize-tests", Guid.NewGuid().ToString("N"));
        private readonly ServiceProvider provider;

        public TestDatabase()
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
            services.AddLocalizeSqlite($"Data Source={Path.Combine(directory, "localize.db")}");
            provider = services.BuildServiceProvider();

            using var context = provider.GetRequiredService<ILocalizeDbContextFactory>().GetContext();
            context.Database.EnsureCreated();
        }

        public IServiceProvider Services => provider;

        public string CreateFolder(IReadOnlyDictionary<string, string> files)
        {
            string folder = Path.Combine(directory, Guid.NewGuid().ToString("N"));
            foreach (var (name, json) in files)
            {
                string path = Path.Combine(folder, name.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, json);
            }

            return folder;
        }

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
}
