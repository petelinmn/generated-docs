// Example: a custom AuthenticationStateProvider that announces sign-in and sign-out.
// Module: blazor/12-authentication (advanced)
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Examples;

public sealed class MemoryAuthStateProvider : AuthenticationStateProvider
{
    private ClaimsPrincipal user = new(new ClaimsIdentity());

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(user));

    public void SignIn(string name, params string[] roles)
    {
        var claims = roles.Select(r => new Claim(ClaimTypes.Role, r))
            .Prepend(new Claim(ClaimTypes.Name, name));
        // The authentication type is what makes IsAuthenticated true.
        user = new ClaimsPrincipal(new ClaimsIdentity(claims, "memory"));
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void SignOut()
    {
        user = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
