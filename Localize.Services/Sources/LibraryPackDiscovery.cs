using System.Reflection;
using Dependo;

namespace Localize.Sources;

/// <summary>
/// Collects <see cref="ILanguagePack"/> implementations.
/// A host that uses Dependo reads them from <see cref="DependoCatalog"/>, which already loaded the exporting assemblies.
/// Any other host reads packs marked with <see cref="LocalizePackAttribute"/> from the assemblies that are already loaded.
/// </summary>
internal static class LibraryPackDiscovery
{
    /// <summary>
    /// Finds library packs. A later call picks up packs whose assemblies loaded after the previous call.
    /// </summary>
    /// <param name="enabled">When <see langword="false"/>, no assemblies are inspected.</param>
    /// <returns><see langword="true"/> when the Dependo catalog supplied the packs.</returns>
    public static bool Discover(bool enabled)
    {
        if (!enabled)
        {
            return false;
        }

        if (DependoCatalog.TryGetExports(typeof(ILanguagePack), onlyConcreteClasses: true, Include, out var types))
        {
            foreach (var type in types)
            {
                PackAssembly.AddType(type);
            }

            return true;
        }

        PackAssembly.DiscoverLoaded();
        return false;
    }

    private static bool Include(Assembly assembly)
    {
        if (assembly.IsDynamic)
        {
            return false;
        }

        string name = assembly.GetName().Name ?? "";
        return name.Length > 0
            && !name.StartsWith("System", StringComparison.Ordinal)
            && !name.StartsWith("Microsoft", StringComparison.Ordinal)
            && !name.Equals("netstandard", StringComparison.Ordinal)
            && !name.Equals("mscorlib", StringComparison.Ordinal);
    }
}