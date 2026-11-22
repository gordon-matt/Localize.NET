using Microsoft.Extensions.Localization;

namespace Localize;

/// <summary>
/// Returns the shared localizer. The resource type, base name, and location are ignored, so every
/// <see cref="IStringLocalizer{T}"/> reads the same flat keys.
/// </summary>
public sealed class LocalizeStringLocalizerFactory(IServiceProvider provider) : IStringLocalizerFactory
{
    /// <summary>The shared localizer. <paramref name="resourceSource"/> is not used as a key prefix.</summary>
    /// <param name="resourceSource">Ignored.</param>
    /// <returns>The application's localizer.</returns>
    public IStringLocalizer Create(Type resourceSource) => provider.GetRequiredService<IStringLocalizer>();

    /// <summary>The shared localizer. <paramref name="baseName"/> and <paramref name="location"/> are not used as a key prefix.</summary>
    /// <param name="baseName">Ignored.</param>
    /// <param name="location">Ignored.</param>
    /// <returns>The application's localizer.</returns>
    public IStringLocalizer Create(string baseName, string location) => provider.GetRequiredService<IStringLocalizer>();
}

/// <summary>
/// <see cref="IStringLocalizer{T}"/> shares the one catalog. Resource classes are not prefixes;
/// keys stay the flat keys a language pack already uses.
/// </summary>
public sealed class StringLocalizerAdapter<T>(IStringLocalizer inner) : IStringLocalizer<T>
{
    /// <summary>The current UI culture's text for the key. <typeparamref name="T"/> is not added to the key.</summary>
    /// <param name="name">The catalog key.</param>
    /// <returns>The text. The resource is marked missing, and the value is the key, when no source has it.</returns>
    public LocalizedString this[string name] => inner[name];

    /// <summary>
    /// The current UI culture's text, formatted with <paramref name="arguments"/>.
    /// A format that does not match the arguments returns the unformatted text.
    /// </summary>
    /// <param name="name">The catalog key.</param>
    /// <param name="arguments">Values for the format items. An empty list returns the text unchanged.</param>
    /// <returns>The formatted text, or the key when no source has it.</returns>
    public LocalizedString this[string name, params object[] arguments] => inner[name, arguments];

    /// <summary>Every key visible in the current UI culture.</summary>
    /// <param name="includeParentCultures"><see langword="false"/> still includes the invariant strings.</param>
    /// <returns>The merged strings. None of them are marked missing.</returns>
    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        inner.GetAllStrings(includeParentCultures);
}
