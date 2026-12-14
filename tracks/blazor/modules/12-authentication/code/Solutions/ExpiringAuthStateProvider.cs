// Solution: exercise 3 - a session that ends after a period of time.
// Module: blazor/12-authentication (exercises)
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Solutions;

public sealed class ExpiringAuthStateProvider(TimeProvider time) : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private ClaimsPrincipal user = Anonymous;
    private DateTimeOffset expires;

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(time.GetUtcNow() < expires ? user : Anonymous));

    public void SignIn(string name, TimeSpan lifetime)
    {
        user = new ClaimsPrincipal(new ClaimsIdentity([new(ClaimTypes.Name, name)], "expiring"));
        expires = time.GetUtcNow() + lifetime;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
