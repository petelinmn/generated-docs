---
title: "Blazor: authentication — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: authentication — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [06 · Routing](../06-routing-and-navigation/basics.en.md) · **Time:** ~1.5 h

## Why it matters

Authentication answers "who is it", authorization "what may they do".

## `AuthorizeView`

**Code:** [`Ex01_Greeting.razor`](code/Examples/Ex01_Greeting.razor)

```razor
<AuthorizeView>
    <Authorized><p>Hello, @context.User.Identity?.Name</p></Authorized>
    <NotAuthorized><p>Please sign in</p></NotAuthorized>
</AuthorizeView>

<AuthorizeView Roles="admin">
    <button>delete everything</button>
</AuthorizeView>
```

| User | What is visible |
|---|---|
| anonymous | `Please sign in` |
| signed in | `Hello, ann` |
| with the `admin` role | the greeting and the button |

Inside `Authorized` the `context` variable is an `AuthenticationState`.

## The user in code

**Code:** [`Ex02_Profile.razor`](code/Examples/Ex02_Profile.razor)

```razor
<p id="user">@name</p>

@code {
    [CascadingParameter] private Task<AuthenticationState>? State { get; set; }

    private string name = "";

    // Not OnInitializedAsync: after sign-in or sign-out a new task arrives as a parameter.
    protected override async Task OnParametersSetAsync()
    {
        var user = (await State!).User;
        name = user.Identity?.IsAuthenticated == true ? user.Identity.Name! : "anonymous";
    }
}
```

The state arrives as the cascading parameter `Task<AuthenticationState>` if `AddCascadingAuthenticationState()` is registered.

## Protected pages

**Code:** [`Ex03_Orders.razor`](code/Examples/Ex03_Orders.razor), [`Ex03_Admin.razor`](code/Examples/Ex03_Admin.razor)

```razor
@page "/orders"
@attribute [Authorize]

<h1>Orders</h1>
<Ex02_Profile />
```

```razor
@page "/admin"
@attribute [Authorize(Roles = "admin")]

<h1>Admin</h1>
```

## Beginner mistakes

- ❌ Reading the user in `OnInitializedAsync` and expecting an update after sign-in → ✅ `OnParametersSetAsync`: a new task arrives.
- ❌ Assuming `User.Identity.Name` is always set → ✅ check `IsAuthenticated`.
- ❌ Protecting only the menu item → ✅ the page and the action too.

## Related materials

- Next: [advanced](advanced.en.md)
- [JWT authentication](../../../csharp/recipes/jwt-auth/overview.en.md)

## Sources

- [Authentication and authorization](https://learn.microsoft.com/aspnet/core/blazor/security/?view=aspnetcore-11.0)
