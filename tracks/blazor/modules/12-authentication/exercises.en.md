---
title: "Exercises: authentication and authorization"
lang: en
track: blazor
kind: module
doc: exercises
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: authentication and authorization

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A menu by rights

**Task:** a guest sees "sign in", a user "orders", `admin` or `manager` "reports".

**Expected result:** a manager has three links.

<details><summary>Hint</summary>

Give nested `AuthorizeView`s a `Context`.

</details>

<details><summary>Solution</summary>

```razor
<nav>
    <a href="">Home</a>
    <AuthorizeView>
        <Authorized>
            <a href="orders">Orders</a>
        </Authorized>
        <NotAuthorized>
            <a href="account/login">Sign in</a>
        </NotAuthorized>
    </AuthorizeView>
    <AuthorizeView Roles="admin,manager" Context="staff">
        <a href="reports">Reports</a>
    </AuthorizeView>
</nav>
```

File: [`S01_Menu.razor`](code/Solutions/S01_Menu.razor).

</details>

## 2. 🟡 An age policy

**Task:** a requirement "at least N years old" by the `age` claim.

**Expected result:** 17 is refused, 18 succeeds.

<details><summary>Hint</summary>

One class can be both the requirement and the handler.

</details>

<details><summary>Solution</summary>

```csharp
using Microsoft.AspNetCore.Authorization;

namespace Solutions;

public sealed class AgeRequirement(int minimum) : AuthorizationHandler<AgeRequirement>, IAuthorizationRequirement
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, AgeRequirement requirement)
    {
        if (int.TryParse(context.User.FindFirst("age")?.Value, out var age) && age >= minimum)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
```

File: [`AgeRequirement.cs`](code/Solutions/AgeRequirement.cs).

</details>

## 3. 🟡 A session with a limited lifetime

**Task:** a state provider that treats the user as anonymous after the period.

**Expected result:** the time is taken from `TimeProvider`.

<details><summary>Hint</summary>

Compare in `GetAuthenticationStateAsync`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

File: [`ExpiringAuthStateProvider.cs`](code/Solutions/ExpiringAuthStateProvider.cs).

</details>
