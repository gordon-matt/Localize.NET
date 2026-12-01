namespace Localize.Admin;

/// <summary>Selects the request culture from the Localize cookie.</summary>
public static class LocalizeApplicationBuilderExtensions
{
    /// <summary>
    /// Sets the request culture from the Localize cookie, then from the browser's Accept-Language
    /// header, then from <see cref="LocalizeOptions.DefaultCulture"/>. A second call is ignored.
    /// Call this instead of <c>UseRequestLocalization</c>.
    /// </summary>
    /// <param name="app">The application pipeline.</param>
    /// <returns>The same application builder.</returns>
    /// <remarks>
    /// The default providers are cleared first. An unknown <see cref="LocalizeOptions.DefaultCulture"/> falls back to <c>en-US</c>.
    /// Every named culture is accepted, so a cookie for a disabled language still selects that culture.
    /// </remarks>
    public static IApplicationBuilder UseLocalize(this IApplicationBuilder app) =>
        Localize.Components.LocalizeCultureApplicationBuilderExtensions.UseLocalize(app);
}