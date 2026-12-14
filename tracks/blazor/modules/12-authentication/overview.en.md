---
title: "Blazor: authentication and authorization"
lang: en
track: blazor
kind: module
doc: overview
slug: 12-authentication
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: authentication and authorization

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Blazor uses the same user model as ASP.NET Core: `ClaimsPrincipal`, roles and policies. Components receive the authentication state as a cascading value and show different things to different users.

## Key ideas

- `AuthorizeView` is markup by rights.
- `[Authorize]` on a page and `AuthorizeRouteView` in the router.
- `AddCascadingAuthenticationState()` provides `Task<AuthenticationState>`.
- Cookie sign-in and sign-out happen in an HTTP request, not from an interactive component.
- A hidden button is not protection: rights are checked where the action runs.

## Minimal example

```razor
<AuthorizeView>
    <Authorized>Hello, @context.User.Identity?.Name</Authorized>
    <NotAuthorized>Please sign in</NotAuthorized>
</AuthorizeView>
```

## When to use and when not

- ✅ ASP.NET Core Identity or an external provider (OpenID Connect).
- ✅ Policies for rules more complex than "has a role".
- ❌ Storing passwords yourself without a need.
- ❌ Trusting checks in WebAssembly.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `AuthorizeView`, `[Authorize]`, roles |
| [2. Advanced](advanced.en.md) | the router, cookies, a custom state provider |
| [3. Expert](expert.en.md) | resource policies, modes, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components, a server and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 12 level 6` |

## Related materials

- Prerequisites: [06 · Routing](../06-routing-and-navigation/overview.en.md), [09 · DI and state](../09-dependency-injection-and-state/overview.en.md)
- Next: [13 · Error handling and logging](../13-error-handling-and-logging/overview.en.md)
- [JWT authentication in ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.en.md)
- [Password storage](../../../cryptography/modules/04-password-storage/overview.en.md)
- [18 · Security in Blazor](../18-security/overview.en.md)
- [Recipe: sign-in with ASP.NET Core Identity](../../recipes/identity-auth/overview.en.md)
