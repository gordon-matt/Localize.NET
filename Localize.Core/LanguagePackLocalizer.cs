using Microsoft.Extensions.Localization;

namespace Localize;

/// <summary>
/// Serves <see cref="ILanguagePack"/> text for a library that called <c>AddLocalize(isLibrary: true)</c>.
/// <c>AddLocalize()</c> replaces this with the catalog localizer, which reads the same packs
/// and then JSON, RESX, and the database.
/// </summary>
public sealed class LanguagePackLocalizer : IStringLocalizer
{
    private readonly ILanguagePack[] packs;

    /// <summary>Creates a localizer over the packs registered in dependency injection and the packs marked with <see cref="LocalizePackAttribute"/>.</summary>
    /// <param name="packs">Packs the host registered. Marked packs are included as well.</param>
    public LanguagePackLocalizer(IEnumerable<ILanguagePack> packs)
    {
        ArgumentNullException.ThrowIfNull(packs);
        this.packs = packs.Where(pack => pack is not null).ToArray()!;
    }

    /// <inheritdoc />
    public LocalizedString this[string name] => Find(name);

    /// <inheritdoc />
    public LocalizedString this[string name, params object[] arguments] => Format(Find(name), arguments);

    /// <inheritdoc />
    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        PackAssembly.DiscoverLoaded();
        var chain = CultureCodes.FallbackChain(CultureInfo.CurrentUICulture.Name, includeParentCultures);
        var merged = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int index = chain.Count - 1; index >= 0; index--)
        {
            string culture = chain[index];
            foreach (var pack in LanguagePackLookup.Merge(packs))
            {
                if (!string.Equals(CultureCodes.Normalize(pack.CultureCode), culture, StringComparison.Ordinal)
                    || pack.LocalizedStrings is null)
                {
                    continue;
                }

                foreach (var (key, value) in pack.LocalizedStrings)
                {
                    if (!string.IsNullOrEmpty(key) && value is not null)
                    {
                        merged[key] = value;
                    }
                }
            }
        }

        return merged.Select(pair => new LocalizedString(pair.Key, pair.Value, resourceNotFound: false));
    }

    internal static LocalizedString Format(LocalizedString found, object[] arguments)
    {
        if (found.ResourceNotFound || arguments is not { Length: > 0 })
        {
            return found;
        }

        try
        {
            string formatted = string.Format(CultureInfo.CurrentUICulture, found.Value, arguments);
            return new LocalizedString(found.Name, formatted, resourceNotFound: false);
        }
        catch (FormatException)
        {
            return found;
        }
    }

    private LocalizedString Find(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return new LocalizedString(name ?? "", name ?? "", resourceNotFound: true);
        }

        string? value = LanguagePackLookup.Find(packs, CultureInfo.CurrentUICulture.Name, name);
        return value is null
            ? new LocalizedString(name, name, resourceNotFound: true)
            : new LocalizedString(name, value, resourceNotFound: false);
    }
}

/// <summary>Forwards <see cref="IStringLocalizer{T}"/> to the non-generic localizer.</summary>
/// <typeparam name="T">The resource type. It is not used to select strings.</typeparam>
internal sealed class LanguagePackLocalizer<T>(IStringLocalizer localizer) : IStringLocalizer<T>
{
    /// <inheritdoc />
    public LocalizedString this[string name] => localizer[name];

    /// <inheritdoc />
    public LocalizedString this[string name, params object[] arguments] => localizer[name, arguments];

    /// <inheritdoc />
    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        localizer.GetAllStrings(includeParentCultures);
}