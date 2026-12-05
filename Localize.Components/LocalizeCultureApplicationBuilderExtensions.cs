namespace Localize.Components;

/// <summary>Selects the request culture from the Localize cookie.</summary>
public static class LocalizeCultureApplicationBuilderExtensions
{
    private const string Marker = "Localize.UseLocalize";

    /// <summary>
    /// Sets the request culture from <see cref="LocalizeOptions.CultureCookieName"/>,
    /// then from the browser's Accept-Language header, then from <see cref="LocalizeOptions.DefaultCulture"/>.
    /// A second call is ignored.
    /// Call this instead of <c>UseRequestLocalization</c>.
    /// </summary>
    /// <param name="app">The application pipeline.</param>
    /// <returns>The same application builder.</returns>
    /// <remarks>
    /// The default providers are cleared first. An unknown <see cref="LocalizeOptions.DefaultCulture"/> falls back to <c>en-US</c>.
    /// Every named culture is accepted, so a cookie for a disabled language still selects that culture.
    /// </remarks>
    public static IApplicationBuilder UseLocalize(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        if (app.Properties.ContainsKey(Marker))
        {
            return app;
        }

        app.Properties[Marker] = true;
        var localize = app.ApplicationServices.GetService<IOptions<LocalizeOptions>>()?.Value ?? new LocalizeOptions();
        string fallback = CultureCodes.IsKnown(localize.DefaultCulture)
            ? CultureCodes.Normalize(localize.DefaultCulture)
            : "en-US";

        var cultures = CultureInfo.GetCultures(CultureTypes.AllCultures)
            .Where(culture => !string.IsNullOrEmpty(culture.Name))
            .ToList();

        var localization = new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture(fallback),
            SupportedCultures = cultures,
            SupportedUICultures = cultures,
        };
        localization.RequestCultureProviders.Clear();
        localization.RequestCultureProviders.Add(new CookieRequestCultureProvider
        {
            CookieName = localize.CultureCookieName,
        });
        localization.RequestCultureProviders.Add(new AcceptLanguageHeaderRequestCultureProvider());

        app.UseRequestLocalization(localization);
        return app;
    }
}