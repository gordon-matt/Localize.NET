using Microsoft.Extensions.DependencyInjection;

namespace Localize.Data;

/// <summary>
/// Lets a database provider attach the storage services without referencing them.
/// <c>AddLocalize</c> sets <see cref="Attach"/>. Provider extensions invoke it, so either
/// registration order works.
/// </summary>
public static class LocalizeProviderRegistry
{
    /// <summary>
    /// The callback <c>AddLocalize</c> installs. A provider calls it after registering the context factory.
    /// <see langword="null"/> until <c>AddLocalize</c> has run, which is why either registration order works.
    /// </summary>
    public static Action<IServiceCollection>? Attach { get; set; }
}
