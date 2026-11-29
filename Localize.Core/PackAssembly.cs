using System.Reflection;

namespace Localize;

/// <summary>Constructs <see cref="LocalizePackAttribute"/> packs from assemblies that reference Localize.</summary>
internal static class PackAssembly
{
    private static readonly object Gate = new();
    private static readonly HashSet<string> scanned = new(StringComparer.Ordinal);
    private static int watching;
    private static bool discovered;

    /// <summary>
    /// Reads packs from assemblies already loaded, and from assemblies loaded later.
    /// A second call only picks up assemblies that were not scanned before.
    /// </summary>
    public static void DiscoverLoaded()
    {
        EnsureWatching();
        lock (Gate)
        {
            if (discovered)
            {
                return;
            }

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                AddFrom(assembly);
            }

            discovered = true;
        }
    }

    /// <summary>Adds every marked pack in <paramref name="assembly"/>. The same assembly is read once.</summary>
    /// <param name="assembly">An assembly that may reference Localize.</param>
    public static void AddFrom(Assembly assembly)
    {
        if (!CouldContainPacks(assembly))
        {
            return;
        }

        string name = assembly.FullName ?? assembly.GetName().Name ?? "";
        lock (Gate)
        {
            if (name.Length == 0 || !scanned.Add(name))
            {
                return;
            }
        }

        Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            types = exception.Types.Where(type => type is not null).Cast<Type>().ToArray();
        }
        catch (Exception)
        {
            return;
        }

        foreach (var type in types)
        {
            if (type.GetCustomAttribute<LocalizePackAttribute>(inherit: false) is null || LocalizePacks.Has(type))
            {
                continue;
            }

            if (!CanConstruct(type))
            {
                throw Invalid(type);
            }

            AddType(type);
        }
    }

    /// <summary>
    /// Constructs <paramref name="type"/> when it is a concrete language pack with a public parameterless constructor.
    /// A type that is already registered is ignored.
    /// </summary>
    /// <param name="type">A candidate pack class.</param>
    public static void AddType(Type type)
    {
        if (!CanConstruct(type) || LocalizePacks.Has(type))
        {
            return;
        }

        LocalizePacks.Add(Create(type));
    }

    private static void EnsureWatching()
    {
        if (Interlocked.Exchange(ref watching, 1) == 1)
        {
            return;
        }

        AppDomain.CurrentDomain.AssemblyLoad += (_, args) => AddFrom(args.LoadedAssembly);
    }

    private static bool CanConstruct(Type type) =>
        !type.IsAbstract
        && !type.IsGenericTypeDefinition
        && typeof(ILanguagePack).IsAssignableFrom(type)
        && type.GetConstructor(Type.EmptyTypes) is { IsPublic: true };

    private static ILanguagePack Create(Type type)
    {
        try
        {
            return Activator.CreateInstance(type) as ILanguagePack ?? throw Invalid(type);
        }
        catch (Exception exception) when (exception is not InvalidOperationException)
        {
            throw new InvalidOperationException(
                $"{type.FullName} is marked with {nameof(LocalizePackAttribute)} and could not be constructed. " +
                $"Call {nameof(LocalizePacks)}.{nameof(LocalizePacks.Add)} when the pack needs services.",
                exception);
        }
    }

    private static InvalidOperationException Invalid(Type type) =>
        new($"{type.FullName} is marked with {nameof(LocalizePackAttribute)} but cannot be used as a language pack. " +
            $"It needs a public parameterless constructor and must implement {nameof(ILanguagePack)}. " +
            $"Call {nameof(LocalizePacks)}.{nameof(LocalizePacks.Add)} when the pack needs services.");

    private static bool CouldContainPacks(Assembly assembly)
    {
        if (assembly.IsDynamic)
        {
            return false;
        }

        string? name = assembly.GetName().Name;
        if (string.IsNullOrEmpty(name) || IsIgnoredName(name) || name.Equals("Localize.Core", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        foreach (var reference in assembly.GetReferencedAssemblies())
        {
            if (reference.Name is not null && reference.Name.Equals("Localize.Core", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsIgnoredName(string name) =>
        name.StartsWith("System", StringComparison.Ordinal)
        || name.StartsWith("Microsoft", StringComparison.Ordinal)
        || name.StartsWith("netstandard", StringComparison.Ordinal)
        || name.Equals("mscorlib", StringComparison.Ordinal);
}