using System.Text;
using System.Text.Json;
using Localize.Languages;
using Localize.Strings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using HttpResult = Microsoft.AspNetCore.Http.IResult;

namespace Localize.Components;

/// <summary>Maps the culture switch and the language-pack download.</summary>
public static class LocalizeEndpointExtensions
{
    /// <summary>Maps the culture switch and the language-pack download.</summary>
    /// <param name="endpoints">The endpoint route builder.</param>
    /// <returns>The same route builder.</returns>
    /// <remarks>
    /// <c>GET /localize/culture/{cultureCode}</c> writes <see cref="LocalizeOptions.CultureCookieName"/> and redirects.
    /// An unknown culture, or a culture the current scope has not enabled, answers 400. With no database, any known culture is accepted.
    /// <c>returnUrl</c> must be a local path that starts with one slash; anything else redirects to <c>/</c>.
    /// The cookie is essential, HTTP-only, and lasts 365 days. It is marked secure when the request is HTTPS.
    /// <c>GET /localize/export/{cultureCode}</c> downloads the stored rows. It answers 404 when no database is registered or the export fails,
    /// and challenges the caller when the admin pages require a signed-in user. The culture switch stays public.
    /// </remarks>
    public static IEndpointRouteBuilder MapLocalize(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet($"{LocalizeRoutes.Culture}/{{cultureCode}}", SetCultureAsync);
        endpoints.MapGet($"{LocalizeRoutes.Export}/{{cultureCode}}", ExportAsync);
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
        var languages = http.RequestServices.GetService<ILanguageService>();
        if (languages is not null)
        {
            var enabled = await languages.ListEnabledAsync(http.RequestAborted);
            if (!enabled.IsSuccess || enabled.Value.All(language => language.CultureCode != culture))
            {
                return Results.BadRequest();
            }
        }

        http.Response.Cookies.Append(options.Value.CultureCookieName, culture, new CookieOptions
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

    private static async Task<HttpResult> ExportAsync(
        string cultureCode,
        HttpContext http,
        IOptions<LocalizeOptions> options)
    {
        // The string service exists only after a database is registered. Resolving it here keeps
        // this GET from being rejected at startup when the parameter would otherwise be inferred as a body.
        var strings = http.RequestServices.GetService<ILocalizableStringService>();
        if (strings is null)
        {
            return Results.NotFound();
        }

        if (!await LocalizeAccess.AllowAsync(options.Value, http.RequestServices, http.User))
        {
            return Results.Challenge();
        }

        var exported = await strings.ExportAsync(cultureCode, http.RequestAborted);
        if (!exported.IsSuccess)
        {
            return Results.NotFound();
        }

        byte[] body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(exported.Value, LocalizeJson.Options));
        string culture = CultureCodes.IsInvariant(cultureCode) ? "invariant" : CultureCodes.Normalize(cultureCode);
        string fileName = $"LanguagePack_{culture}_{DateTime.UtcNow:yyyy-MM-dd}.json";
        return Results.File(body, "application/json", fileName);
    }

    private static string LocalReturn(string? returnUrl)
    {
        if (string.IsNullOrEmpty(returnUrl)
            || !returnUrl.StartsWith('/')
            || returnUrl.StartsWith("//", StringComparison.Ordinal)
            || returnUrl.Contains('\\', StringComparison.Ordinal))
        {
            return "/";
        }

        return returnUrl;
    }
}
