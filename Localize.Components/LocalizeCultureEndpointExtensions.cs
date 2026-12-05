using Microsoft.AspNetCore.Routing;
using HttpResult = Microsoft.AspNetCore.Http.IResult;

namespace Localize.Components;

/// <summary>Maps the culture switch.</summary>
public static class LocalizeCultureEndpointExtensions
{
    /// <summary>
    /// Maps <c>GET /localize/culture/{cultureCode}</c>. A second call is ignored.
    /// The route writes <see cref="LocalizeOptions.CultureCookieName"/> and redirects.
    /// </summary>
    /// <param name="endpoints">The endpoint route builder.</param>
    /// <returns>The same route builder.</returns>
    /// <remarks>
    /// An unknown culture answers 400. When the current scope has enabled languages, a culture that is not one of them answers 400.
    /// With no database, or when that list cannot be read, any known culture is accepted.
    /// <c>returnUrl</c> must be a local path that starts with one slash; anything else redirects to <c>/</c>.
    /// The cookie is essential, HTTP-only, and lasts 365 days. It is marked secure when the request is HTTPS.
    /// </remarks>
    public static IEndpointRouteBuilder MapLocalizeCulture(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        foreach (var source in endpoints.DataSources)
        {
            foreach (var endpoint in source.Endpoints)
            {
                if (endpoint.Metadata.GetMetadata<LocalizeCultureEndpoint>() is not null)
                {
                    return endpoints;
                }
            }
        }

        endpoints.MapGet($"{LocalizeRoutes.Culture}/{{cultureCode}}", SetCultureAsync)
            .WithMetadata(new LocalizeCultureEndpoint());
        return endpoints;
    }

    private static async Task<HttpResult> SetCultureAsync(
        string cultureCode,
        string? returnUrl,
        HttpContext http,
        IOptions<LocalizeOptions> options)
    {
        if (!CultureCodes.IsKnown(cultureCode))
        {
            return Results.BadRequest();
        }

        string culture = CultureCodes.Normalize(cultureCode);
        var source = http.RequestServices.GetService<IEnabledLanguageSource>();
        if (source is not null)
        {
            var enabled = await source.ListEnabledAsync(http.RequestAborted);
            if (enabled is not null && enabled.All(language => language.Code != culture))
            {
                return Results.BadRequest();
            }
        }

        http.Response.Cookies.Append(
            options.Value.CultureCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Path = "/",
                IsEssential = true,
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Secure = http.Request.IsHttps,
                MaxAge = TimeSpan.FromDays(365),
            });

        return Results.LocalRedirect(LocalReturn(returnUrl));
    }

    private static string LocalReturn(string? returnUrl) =>
        string.IsNullOrEmpty(returnUrl) ||
        !returnUrl.StartsWith('/') ||
        returnUrl.StartsWith("//", StringComparison.Ordinal) ||
        returnUrl.Contains('\\', StringComparison.Ordinal)
            ? "/"
            : returnUrl;

    private sealed class LocalizeCultureEndpoint;
}