using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;

namespace Localize.Components;

/// <summary>Admin pages fail closed when authentication is required and the host has no auth services.</summary>
public static class LocalizeAccess
{
    /// <summary>Whether the current circuit may open the admin. Used by the Blazor pages.</summary>
    /// <param name="options">The Localize options. Authentication and <see cref="LocalizeOptions.ManagePolicy"/> come from here.</param>
    /// <param name="services">The circuit's services, used to read the authentication state.</param>
    /// <returns>
    /// <see langword="true"/> when authentication is off and no policy is set, or when the signed-in user satisfies the policy.
    /// <see langword="false"/> when the user cannot be read. The admin fails closed.
    /// </returns>
    public static Task<bool> AllowAsync(LocalizeOptions options, IServiceProvider services) =>
        AllowAsync(options, services, user: null);

    /// <summary>
    /// Whether this caller may open the admin. Pass <paramref name="user"/> from an HTTP endpoint.
    /// The Blazor authentication-state provider throws when it is resolved outside a component.
    /// </summary>
    /// <param name="options">The Localize options.</param>
    /// <param name="services">Used to evaluate <see cref="LocalizeOptions.ManagePolicy"/>, and to read the circuit user when <paramref name="user"/> is <see langword="null"/>.</param>
    /// <param name="user">The caller. <see langword="null"/> reads the circuit's authentication state instead.</param>
    /// <returns>
    /// <see langword="true"/> when no sign-in is required. A policy is checked when <see cref="LocalizeOptions.ManagePolicy"/> is set,
    /// and a missing authorization service then returns <see langword="false"/>. Otherwise any authenticated user is allowed.
    /// </returns>
    public static async Task<bool> AllowAsync(LocalizeOptions options, IServiceProvider services, ClaimsPrincipal? user)
    {
        if (!options.RequireAuthentication && string.IsNullOrWhiteSpace(options.ManagePolicy))
        {
            return true;
        }

        user ??= await UserFromCircuitAsync(services);
        if (user is null)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(options.ManagePolicy))
        {
            var authorization = services.GetService<IAuthorizationService>();
            if (authorization is null)
            {
                return false;
            }

            return (await authorization.AuthorizeAsync(user, options.ManagePolicy)).Succeeded;
        }

        return user.Identity?.IsAuthenticated == true;
    }

    private static async Task<ClaimsPrincipal?> UserFromCircuitAsync(IServiceProvider services)
    {
        var authState = services.GetService<AuthenticationStateProvider>();
        if (authState is null)
        {
            return null;
        }

        var state = await authState.GetAuthenticationStateAsync();
        return state.User;
    }
}
