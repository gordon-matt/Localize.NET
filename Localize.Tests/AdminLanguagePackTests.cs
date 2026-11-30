using System.Reflection;
using Localize.Components.Localization;
using Localize;

namespace Localize.Tests;

public class AdminLanguagePackTests
{
    [Fact]
    public void Culture_packs_translate_every_admin_key()
    {
        var invariant = new LanguagePackInvariant().LocalizedStrings;
        string[] cultures =
        [
            "ar", "de-AT", "de-DE", "en", "es-ES", "es-MX", "fr-CA", "fr-FR", "he", "hi", "id", "it",
            "ja", "ko", "nl", "pl", "pt-BR", "pt-PT", "ru", "sv", "tr", "vi", "zh-Hans", "zh-Hant",
        ];

        var packs = typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type != typeof(LanguagePackInvariant) && type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToArray();

        Assert.Equal(
            cultures.OrderBy(culture => culture, StringComparer.Ordinal),
            packs.Select(pack => pack.CultureCode).OrderBy(culture => culture, StringComparer.Ordinal));

        var keys = typeof(LocalizeStrings)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string) && field.Name != "Prefix")
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToArray();

        Assert.Equal(keys.Length, invariant.Count);
        foreach (string key in keys)
        {
            Assert.True(invariant.TryGetValue(key, out string? english) && !string.IsNullOrWhiteSpace(english), key);
        }

        foreach (var pack in packs)
        {
            Assert.Equal(invariant.Count, pack.LocalizedStrings.Count);
            foreach (var (key, english) in invariant)
            {
                Assert.True(
                    pack.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value),
                    $"{pack.CultureCode} {key}");
                Assert.Equal(CountToken(english, "{0}"), CountToken(value!, "{0}"));
                Assert.Equal(CountToken(english, "{1}"), CountToken(value, "{1}"));
                Assert.Equal(CountToken(english, "{2}"), CountToken(value, "{2}"));
            }
        }

        Assert.NotEqual(invariant[LocalizeStrings.Common.Save], Pack("fr-FR")[LocalizeStrings.Common.Save]);
        Assert.NotEqual(Pack("fr-FR")[LocalizeStrings.Common.Save], Pack("fr-CA")[LocalizeStrings.Common.Save]);
        Assert.NotEqual(Pack("de-DE")[LocalizeStrings.Common.Default], Pack("de-AT")[LocalizeStrings.Common.Default]);
        Assert.NotEqual(Pack("zh-Hans")[LocalizeStrings.Common.Languages], Pack("zh-Hant")[LocalizeStrings.Common.Languages]);
    }

    private static int CountToken(string value, string token) =>
        value.Split(token).Length - 1;

    private static IDictionary<string, string> Pack(string culture) =>
        typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .Single(pack => pack.CultureCode == culture)
            .LocalizedStrings;
}
