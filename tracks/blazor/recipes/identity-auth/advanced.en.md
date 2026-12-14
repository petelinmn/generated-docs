---
title: "Sign-in with Identity — the production-ready solution"
lang: en
track: blazor
kind: recipe
doc: advanced
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Sign-in with Identity — the production-ready solution

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Sign-in with lockout

**Code:** [`Components/Pages/Ex04_Login.razor`](code/Examples/Components/Pages/Ex04_Login.razor)

```razor
@page "/login"
@inject SignInManager<AppUser> SignIn
@inject NavigationManager Navigation

<h1>Sign in</h1>

@if (message is not null)
{
    <p role="alert">@message</p>
}

<EditForm Model="Input" FormName="login" OnValidSubmit="SignInAsync">
    <DataAnnotationsValidator />
    <ValidationSummary />
    <label>Email <InputText @bind-Value="Input!.Email" /></label>
    <label>Password <InputText type="password" @bind-Value="Input.Password" /></label>
    <label><InputCheckbox @bind-Value="Input.Remember" /> Remember me</label>
    <button type="submit">Sign in</button>
</EditForm>

@code {
    private string? message;

    [SupplyParameterFromForm]
    private Model? Input { get; set; }

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    protected override void OnInitialized() => Input ??= new();

    private async Task SignInAsync()
    {
        var result = await SignIn.PasswordSignInAsync(
            Input!.Email, Input.Password, Input.Remember, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            Navigation.NavigateTo(Ex04_ReturnUrl.Safe(ReturnUrl));
            return;
        }

        // One message for an unknown user and a wrong password: do not reveal which accounts exist.
        message = result.IsLockedOut ? "Too many attempts. Try again later." : "Wrong email or password.";
    }

    private sealed class Model
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";

        public bool Remember { get; set; }
    }
}
```

With five failed attempts in a row the account is locked for 5 minutes: the fifth failure already answers "Too many attempts", and the right password is not accepted during that time either.

An unknown email and a wrong password give one message. But registration in this example still answers "Email is already taken": to avoid revealing which accounts exist, registration is done through a confirmation letter.

## The return address

**Code:** [`Ex04_ReturnUrl.cs`](code/Examples/Ex04_ReturnUrl.cs)

```csharp
namespace Examples;

public static class Ex04_ReturnUrl
{
    public static string Safe(string? url) =>
        url is ['/', ..] and not ['/', '/' or '\\', ..] ? url : "/";
}
```

`?ReturnUrl=https://evil.example/` leads to `/`, `?ReturnUrl=/profile` leads to `/profile`.

## Interactive pages

**Code:** [`Components/Pages/Ex09_Live.razor`](code/Examples/Components/Pages/Ex09_Live.razor)

```razor
@page "/live"
@attribute [Authorize]
@rendermode InteractiveServer

<h1>Live</h1>
<AuthorizeView>
    <Authorized>
        <p id="who">Signed in as @context.User.Identity?.Name</p>
        <button @onclick="() => clicks++">Clicked @clicks</button>
    </Authorized>
    <NotAuthorized>
        <p id="expired">Your session is no longer valid.</p>
    </NotAuthorized>
</AuthorizeView>

@code {
    private int clicks;
}
```

A circuit lives long and does not notice by itself that the rights have changed. The state provider rechecks the security stamp:

**Code:** [`Ex08_RevalidatingProvider.cs`](code/Examples/Ex08_RevalidatingProvider.cs)

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Examples;

public sealed class Ex08_RevalidatingProvider(
    ILoggerFactory loggerFactory,
    IServiceScopeFactory scopeFactory,
    IOptions<IdentityOptions> options,
    IConfiguration configuration)
    : RevalidatingServerAuthenticationStateProvider(loggerFactory)
{
    protected override TimeSpan RevalidationInterval =>
        TimeSpan.FromSeconds(configuration.GetValue("RevalidationSeconds", 1800));

    protected override async Task<bool> ValidateAuthenticationStateAsync(
        AuthenticationState state, CancellationToken cancellationToken)
    {
        // A new scope gives a fresh DbContext, so the data is not the cached one of the circuit.
        await using var scope = scopeFactory.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await users.GetUserAsync(state.User);
        if (user is null)
        {
            return false;
        }

        var cookieStamp = state.User.FindFirstValue(options.Value.ClaimsIdentity.SecurityStampClaimType);
        return cookieStamp == await users.GetSecurityStampAsync(user);
    }
}
```

A check with `RevalidationSeconds=5`: the user's stamp was changed in the database, and a few seconds later the open page showed "Your session is no longer valid". An ordinary HTTP request to `/profile` with the same cookie still passed: the cookie is rechecked once per `SecurityStampValidatorOptions.ValidationInterval`, 30 minutes by default.

## Default values

| Setting | Default | In the recipe |
|---|---|---|
| password length | 6 | 10 |
| attempts before lockout | 5 | 5 |
| lockout time | 5 minutes | 5 minutes |
| unique email | no | yes |
| required confirmation | no | no |
| cookie lifetime | 14 days, sliding | 14 days |
| cookie stamp check | 30 minutes | 30 minutes |

Without "Remember me" the cookie is a session cookie: it has no expiry date in the browser.

## Best practices

- The server is the only place that checks rights: `AuthorizeView` only hides markup.
- Check rights in action handlers and services too.
- Behind HTTPS set `CookieSecurePolicy.Always`.
- Confirm the email if it grants any rights.

## Common mistakes

- `lockoutOnFailure: false`: password guessing is not limited.
- Changing a role and expecting it to apply at once.
- A redirect to any address from the request.

## Related materials

- [The expert solution](expert.en.md)
- [18 · Security](../../modules/18-security/advanced.en.md)

## Sources

- [Identity configuration](https://learn.microsoft.com/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-11.0)
- [Preventing open redirects](https://learn.microsoft.com/aspnet/core/security/preventing-open-redirects?view=aspnetcore-11.0)
- [Blazor authentication state](https://learn.microsoft.com/aspnet/core/blazor/security/authentication-state?view=aspnetcore-11.0)
