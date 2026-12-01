using System.Reflection;
using Localize.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Localize.Tests;

public class LanguageChoiceTests
{
    [Fact]
    public async Task Enabled_database_languages_are_the_ones_offered()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IEnabledLanguageSource>(new FixedLanguages([new CultureChoice("fr-FR", "French")]));
        await using var provider = services.BuildServiceProvider();

        var listed = await LanguageChoices.ListAsync(provider);

        var only = Assert.Single(listed);
        Assert.Equal("fr-FR", only.Code);
        Assert.Equal("français (France)", only.DisplayName);
    }

    [Fact]
    public async Task Pack_names_stay_in_each_cultures_own_language()
    {
        Assembly.Load(new AssemblyName("Localize.Admin"));
        var services = new ServiceCollection();
        await using var provider = services.BuildServiceProvider();
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("vi");
            var listed = await LanguageChoices.ListAsync(provider);

            Assert.Equal("Deutsch (Deutschland)", Assert.Single(listed, choice => choice.Code == "de-DE").DisplayName);
            Assert.Equal("English", Assert.Single(listed, choice => choice.Code == "en").DisplayName);
            Assert.Equal("Tiếng Việt", Assert.Single(listed, choice => choice.Code == "vi").DisplayName);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public async Task An_empty_enabled_list_stays_empty()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IEnabledLanguageSource>(new FixedLanguages([]));
        await using var provider = services.BuildServiceProvider();

        var listed = await LanguageChoices.ListAsync(provider);

        Assert.Empty(listed);
    }

    [Fact]
    public async Task Packs_are_used_when_the_database_cannot_be_read()
    {
        Assembly.Load(new AssemblyName("Localize.Admin"));
        var services = new ServiceCollection();
        services.AddSingleton<IEnabledLanguageSource>(new FixedLanguages(null));
        await using var provider = services.BuildServiceProvider();

        var listed = await LanguageChoices.ListAsync(provider);

        Assert.Contains(listed, choice => choice.Code == "de-DE");
        Assert.DoesNotContain(listed, choice => choice.Code.Length == 0);
    }

    private sealed class FixedLanguages(IReadOnlyList<CultureChoice>? languages) : IEnabledLanguageSource
    {
        public Task<IReadOnlyList<CultureChoice>?> ListEnabledAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(languages);
    }
}