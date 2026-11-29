namespace Localize.Sources;

/// <summary>
/// Language packs from dependency injection, then packs a library registered.
/// A host registration of the same class replaces the library instance.
/// Host packs are applied after library packs, so the host's text wins for a shared key.
/// </summary>
internal static class LanguagePackReader
{
    public static IEnumerable<ILanguagePack> All(IServiceProvider provider)
    {
        var registered = new List<ILanguagePack>();
        var registeredTypes = new HashSet<Type>();
        foreach (var pack in provider.GetServices<ILanguagePack>())
        {
            if (pack is null)
            {
                continue;
            }

            registeredTypes.Add(pack.GetType());
            registered.Add(pack);
        }

        foreach (var pack in LocalizePacks.Snapshot())
        {
            if (!registeredTypes.Contains(pack.GetType()))
            {
                yield return pack;
            }
        }

        foreach (var pack in registered)
        {
            yield return pack;
        }
    }
}