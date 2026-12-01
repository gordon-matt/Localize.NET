using System.Text.Json;

namespace Localize.Tests;

public class ExternalJsonFilesTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "localize-external", Guid.NewGuid().ToString("N"));

    public ExternalJsonFilesTests()
    {
        Directory.CreateDirectory(root);
    }

    public void Dispose() => Directory.Delete(root, recursive: true);

    [Fact]
    public void Reads_flat_files_culture_folders_and_nested_objects()
    {
        Write("en.json", """{ "hello": "Hello" }""");
        Write("fr.json", """{ "hello": "Bonjour" }""");
        Write("de/translations.json", """{ "product": { "name": "Produkt" } }""");
        Write("package.json", """{ "name": "ignored" }""");

        Assert.True(ExternalJsonFiles.TryRead(root, out var folder, out string? error));
        Assert.Null(error);
        Assert.NotNull(folder);
        Assert.Equal(["de/translations.json", "en.json", "fr.json"], folder.Files.OrderBy(file => file, StringComparer.Ordinal).ToArray());

        var german = Assert.Single(folder.Entries, entry => entry.CultureCode == "de");
        Assert.Equal("product.name", german.Key);
        Assert.Equal(["product", "name"], german.Segments);
        Assert.Equal("{culture}/translations.json", ExternalJsonFiles.Template(german.RelativePath, german.CultureCode));
        Assert.Equal("{culture}.json", ExternalJsonFiles.Template("fr-fr.json", "fr-FR"));
        Assert.Equal("de/translations.json", ExternalJsonFiles.Apply("{culture}/translations.json", "de"));
    }

    [Fact]
    public void Write_keeps_a_literal_dotted_key_and_the_nested_sibling()
    {
        Write("en.json", """
            {
              "menu.title": "Save",
              "menu": { "close": "Close" }
            }
            """);

        var read = Read();
        var literal = Assert.Single(read.Entries, entry => entry.Key == "menu.title");
        string? error = ExternalJsonFiles.Write(root, "en.json", literal.Segments, "Speichern");
        Assert.Null(error);

        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "en.json")));
        Assert.Equal("Speichern", document.RootElement.GetProperty("menu.title").GetString());
        Assert.Equal("Close", document.RootElement.GetProperty("menu").GetProperty("close").GetString());
        Assert.False(File.Exists(Path.Combine(root, "menu.json")));
    }

    [Fact]
    public void Write_updates_one_nested_file_and_does_not_rename_it()
    {
        Write("en/translations.json", """{ "cart": { "add": "Add", "empty": "Empty" } }""");
        var add = Assert.Single(Read().Entries, entry => entry.Key == "cart.add");

        Assert.Null(ExternalJsonFiles.Write(root, "en/translations.json", add.Segments, "Add to cart"));

        Assert.True(File.Exists(Path.Combine(root, "en", "translations.json")));
        Assert.False(File.Exists(Path.Combine(root, "en.json")));
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "en", "translations.json")));
        Assert.Equal("Add to cart", document.RootElement.GetProperty("cart").GetProperty("add").GetString());
        Assert.Equal("Empty", document.RootElement.GetProperty("cart").GetProperty("empty").GetString());
    }

    [Fact]
    public void Blank_write_removes_the_key_and_keeps_the_file()
    {
        Write("fr.json", """{ "hello": "Bonjour", "goodbye": "Au revoir" }""");
        var goodbye = Assert.Single(Read().Entries, entry => entry.Key == "goodbye");

        Assert.Null(ExternalJsonFiles.Write(root, "fr.json", goodbye.Segments, "  "));

        var after = Read();
        Assert.Contains("fr.json", after.Files);
        Assert.DoesNotContain(after.Entries, entry => entry.Key == "goodbye");
        Assert.Contains(after.Entries, entry => entry.Key == "hello");
    }

    [Fact]
    public void Restore_puts_originals_back_and_drops_keys_added_later()
    {
        Write("en.json", """{ "hello": "Hello" }""");
        var original = Assert.Single(Read().Entries);
        Assert.Null(ExternalJsonFiles.Write(root, "en.json", ["extra"], "Later"));
        Assert.Null(ExternalJsonFiles.Write(root, "en.json", original.Segments, "Changed"));

        Assert.Null(ExternalJsonFiles.Restore(root, "en.json", [original]));

        var restored = Read();
        var hello = Assert.Single(restored.Entries);
        Assert.Equal("Hello", hello.Value);
        Assert.False(File.Exists(Path.Combine(root, "es.json")));
    }

    [Fact]
    public void Restore_leaves_a_matching_file_byte_for_byte()
    {
        const string json = """
            {
              "hello": "Hello"
            }
            """;
        Write("en.json", json);
        var original = Assert.Single(Read().Entries);
        string before = File.ReadAllText(Path.Combine(root, "en.json"));

        Assert.Null(ExternalJsonFiles.Restore(root, "en.json", [original]));

        Assert.Equal(before, File.ReadAllText(Path.Combine(root, "en.json")));
    }

    [Fact]
    public void Write_refuses_a_path_that_leaves_the_folder()
    {
        Write("en.json", """{ "hello": "Hello" }""");
        string outside = Path.Combine(Path.GetDirectoryName(root)!, "escaped.json");

        string? error = ExternalJsonFiles.Write(root, "../escaped.json", ["hello"], "No");

        Assert.Equal("That file is outside the folder.", error);
        Assert.False(File.Exists(outside));
    }

    private ExternalJsonFolder Read()
    {
        Assert.True(ExternalJsonFiles.TryRead(root, out var folder, out string? error));
        Assert.Null(error);
        return folder!;
    }

    private void Write(string relative, string json)
    {
        string path = Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, json);
    }
}