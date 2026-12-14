---
title: "Blazor: authentication — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: authentication — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## A router that checks rights

**Code:** [`Ex03_Routes.razor`](code/Examples/Ex03_Routes.razor)

```razor
<Router AppAssembly="typeof(Ex03_Routes).Assembly">
    <Found Context="routeData">
        <AuthorizeRouteView RouteData="routeData">
            <NotAuthorized>
                <p id="denied">@(context.User.Identity?.IsAuthenticated == true ? "No access" : "Sign in first")</p>
            </NotAuthorized>
        </AuthorizeRouteView>
    </Found>
</Router>
```

`AuthorizeRouteView` takes `[Authorize]` into account on transitions inside the application.

## Cookie authentication

**Code:** [`Ex05_App.razor`](code/Examples/Ex05_App.razor), [`Ex05_Host.cs`](code/Examples/Ex05_Host.cs)

```razor
<!DOCTYPE html>
<html lang="en">
<body>
    <Ex03_Routes />
</body>
</html>
```

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Ex05_Host
{
    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie();
        builder.Services.AddAuthorization();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddRazorComponents();

        var app = builder.Build();

        // A demo without a password: never sign users in like this in a real application.
        app.MapGet("/signin/{name}", async (string name, string? role, HttpContext http) =>
        {
            var claims = new List<Claim> { new(ClaimTypes.Name, name) };
            if (role is not null)
            {
                claims.Add(new(ClaimTypes.Role, role));
            }

            await http.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(claims, "cookie")));
            return Results.Ok();
        });
        app.MapRazorComponents<Ex05_App>();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
```

What this server answers:

| Request | Response |
|---|---|
| `/orders` without sign-in | 302 to `/Account/Login?ReturnUrl=%2Forders` |
| `/orders` after sign-in | 200, a page with the name |
| `/admin` without the role | 302 to `/Account/AccessDenied?…` |
| `/admin` with the `admin` role | 200 |

On a page request the middleware checks rights before the component is rendered. A cookie is set in the response to an HTTP request, so sign-in forms are made static (the Identity template works this way).

## A custom state provider

**Code:** [`MemoryAuthStateProvider.cs`](code/Examples/MemoryAuthStateProvider.cs)

```csharp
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
```

`NotifyAuthenticationStateChanged` updates `AuthorizeView` and the cascading parameter. An empty `ClaimsIdentity` without an authentication type means "anonymous".

## Best practices

- Use ASP.NET Core Identity or OpenID Connect.
- Describe rules with named policies.
- Sign out with a POST request.
- Check rights again in the service that performs the action.

## Common mistakes

- ❌ `SignInAsync` from an interactive component → ✅ the response is already sent; an HTTP request is needed.
- ❌ `IHttpContextAccessor` in a circuit → ✅ `AuthenticationStateProvider`.
- ❌ A custom provider without `authenticationType` → ✅ the user stays anonymous.

## Related materials

- [Expert](expert.en.md)
- [Password storage](../../../cryptography/modules/04-password-storage/overview.en.md)

## Sources

- [Server-side security](https://learn.microsoft.com/aspnet/core/blazor/security/?view=aspnetcore-11.0)
- [Authentication state](https://learn.microsoft.com/aspnet/core/blazor/security/authentication-state?view=aspnetcore-11.0)
