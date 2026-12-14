---
title: "Recipe: sign-in with ASP.NET Core Identity"
lang: en
track: blazor
kind: recipe
doc: overview
slug: identity-auth
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Recipe: sign-in with ASP.NET Core Identity

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Registration, sign-in, sign-out, roles and protected pages in a Blazor Web App. ASP.NET Core Identity stores users and passwords, the sign-in relies on a cookie, and the account pages are drawn with static server-side rendering (static SSR), because only there can a cookie be written into the HTTP response.

## Key ideas

- `UserManager` manages accounts, `SignInManager` manages signing in.
- `[Authorize]` closes a page, `AuthorizeView` closes a part of the markup.
- Roles are written into the cookie: after rights change, update the security stamp.
- The return address after signing in must be checked.

## Minimal example

```razor
@page "/profile"
@attribute [Authorize]

<AuthorizeView Roles="Admin">
    <p>Only administrators see this.</p>
</AuthorizeView>
```

## When to use it, and when not

- ✅ The application stores the users itself.
- ✅ You need roles, lockout after failed attempts, your own password rules.
- ❌ The organisation already has sign-in: use OpenID Connect and an external provider.
- ❌ The client is a separate application that needs tokens for many APIs.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the minimal working solution |
| [2. Advanced](advanced.en.md) | sign-in, sign-out, interactive pages |
| [3. Expert](expert.en.md) | operations and gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | the application and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor identity-auth level 6` |

## Related materials

- [12 · Authentication and authorization](../../modules/12-authentication/overview.en.md)
- [18 · Security](../../modules/18-security/overview.en.md)
- [Password storage](../../../cryptography/modules/04-password-storage/overview.en.md)
- Application security: [Access control](../../../application-security/modules/05-access-control/overview.en.md)
