namespace Localize;

/// <summary>
/// Language packs a library registers for the host.
/// A pack marked with <see cref="LocalizePackAttribute"/> is added here when the host calls <c>AddLocalize</c>.
/// A library can also call <see cref="Add(ILanguagePack)"/> from a module initializer when the pack cannot be constructed on its own.
/// </summary>
public static class LocalizePacks
{
    private static readonly object Gate = new();
    private static readonly List<ILanguagePack> packs = [];
    private static int version = 1;

    /// <summary>
    /// The generation. It increases each time a pack is added, so a catalog read after that sees the pack.
    /// </summary>
    internal static int Version => Volatile.Read(ref version);

    /// <summary>How many packs have been added.</summary>
    internal static int Count
    {
        get
        {
            lock (Gate)
            {
                return packs.Count;
            }
        }
    }

    /// <summary>
    /// Registers <paramref name="pack"/>. The same instance is ignored the second time.
    /// A host registration of the same class is the one the catalog uses.
    /// </summary>
    /// <param name="pack">The pack to add. A null dictionary on the pack is ignored when strings are read.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pack"/> is <see langword="null"/>.</exception>
    public static void Add(ILanguagePack pack)
    {
        ArgumentNullException.ThrowIfNull(pack);
        lock (Gate)
        {
            if (packs.Contains(pack))
            {
                return;
            }

            packs.Add(pack);
            Interlocked.Increment(ref version);
        }
    }

    /// <summary>
    /// Registers <typeparamref name="TPack"/>. The class needs a public parameterless constructor.
    /// </summary>
    /// <typeparam name="TPack">The pack to construct and add.</typeparam>
    public static void Add<TPack>()
        where TPack : class, ILanguagePack, new() => Add(new TPack());

    /// <summary>
    /// Registers the strings for one culture.
    /// Null is the invariant culture. A null value is skipped. A later pack replaces the same key.
    /// </summary>
    /// <param name="cultureCode">The culture these strings belong to, or <see langword="null"/> for the invariant culture.</param>
    /// <param name="localizedStrings">The catalog keys and their text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="localizedStrings"/> is <see langword="null"/>.</exception>
    public static void Add(string? cultureCode, IReadOnlyDictionary<string, string> localizedStrings)
    {
        ArgumentNullException.ThrowIfNull(localizedStrings);
        var copy = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, value) in localizedStrings)
        {
            if (!string.IsNullOrEmpty(key) && value is not null)
            {
                copy[key] = value;
            }
        }

        Add(new DictionaryPack(cultureCode, copy));
    }

    /// <summary>True when a pack of <paramref name="type"/> is already registered.</summary>
    /// <param name="type">The pack class.</param>
    internal static bool Has(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        lock (Gate)
        {
            foreach (var pack in packs)
            {
                if (pack.GetType() == type)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>A copy of the packs registered so far.</summary>
    internal static IReadOnlyList<ILanguagePack> Snapshot()
    {
        lock (Gate)
        {
            return packs.ToArray();
        }
    }

    private sealed class DictionaryPack(string? cultureCode, Dictionary<string, string> localizedStrings) : ILanguagePack
    {
        public string? CultureCode => cultureCode;

        public IDictionary<string, string> LocalizedStrings { get; } = localizedStrings;
    }
}