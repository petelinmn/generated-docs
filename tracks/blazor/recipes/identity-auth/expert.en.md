---
title: "Sign-in with Identity — operations and edge cases"
lang: en
track: blazor
kind: recipe
doc: expert
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Sign-in with Identity — operations and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

At sign-in `SignInManager` builds a `ClaimsPrincipal` from the user, their claims and roles. The cookie handler encrypts it with Data Protection keys and puts it into the cookie. On the following requests the server decrypts the cookie and does not go to the database until it is time to check the security stamp.

Hence two consequences: several application instances must share the Data Protection keys, and changes of rights reach the user with a delay.

## Reference table

| Task | Means |
|---|---|
| create a user | `UserManager.CreateAsync` |
| sign in by password | `SignInManager.PasswordSignInAsync` |
| sign in without a password after registration | `SignInManager.SignInAsync` |
| sign out | `SignInManager.SignOutAsync` |
| a role | `AddRoles`, `AddToRoleAsync`, `RoleManager` |
| close a page | `[Authorize]`, `Roles`, `Policy` |
| close markup | `AuthorizeView` |
| check in code | `IAuthorizationService.AuthorizeAsync` |
| end sessions | `UpdateSecurityStampAsync` |
| a password rule | `PasswordOptions`, `IPasswordValidator<T>` |
| two-factor sign-in, passkeys | the pages of the `--auth Individual` template |

## Gotchas

### Gotcha: `AddToRoleAsync` does not change the stamp

The role is added, open sessions know nothing of it and the stamp is unchanged. To have old cookies rechecked, call `UpdateSecurityStampAsync`; for the user to see the new role in their session at once, use `RefreshSignInAsync` or sign in again.

### Gotcha: sign-out does not revoke a stolen cookie

`SignOutAsync` removes the cookie in the user's browser. A copy of the cookie stays valid until the stamp changes or it expires.

### Gotcha: Data Protection keys

If the keys do not survive restarts or are not shared between instances, users get "thrown out" and forms fail with an antiforgery error.

### Gotcha: account pages in interactive mode

If the whole application is interactive, the account pages still need static rendering: .NET has `[ExcludeFromInteractiveRouting]` for that.

### Gotcha: `EnsureCreated`

Convenient for an example, but it cannot change the schema. Use migrations in a real application.

## Trade-offs and alternatives

- **Identity or an external provider.** With OpenID Connect passwords and multi-factor sign-in are not your worry, but a dependency appears.
- **Cookie or tokens.** For a browser application on the same site a cookie is simpler and safer than keeping tokens in JavaScript.
- **Roles or policies.** A policy expresses a rule ("a paid plan"), roles only membership in a group.

## Interview questions

**1. How does authentication differ from authorization?**

<details><summary>Answer</summary>

The first finds out who the user is, the second what they may do.

</details>

**2. Why is sign-in done in static SSR?**

<details><summary>Answer</summary>

A cookie is written into the HTTP response, and an interactive connection has no response.

</details>

**3. What is the security stamp?**

<details><summary>Answer</summary>

A value of the user whose copy lies in the cookie; changing the value invalidates old cookies at the check.

</details>

**4. You changed a role. When does it take effect?**

<details><summary>Answer</summary>

After a new sign-in or a cookie refresh; without a stamp change the old session lives with the old rights.

</details>

**5. Why a shared Data Protection key?**

<details><summary>Answer</summary>

So that any instance can decrypt the cookie.

</details>

**6. Does `AuthorizeView` protect data?**

<details><summary>Answer</summary>

It only does not draw it; the service must still check rights.

</details>

**7. What is an open redirect?**

<details><summary>Answer</summary>

Following an address from the request to someone else's site.

</details>

**8. Why one message for two sign-in errors?**

<details><summary>Answer</summary>

To avoid revealing which accounts exist.

</details>

**9. How does Identity store passwords?**

<details><summary>Answer</summary>

As a salted slow hash (PBKDF2), not in plain form.

</details>

**10. Why sign out with POST?**

<details><summary>Answer</summary>

So that another page cannot sign the user out with a link or an image; the POST is protected by a token.

</details>

## Related materials

- [12 · Authentication and authorization](../../modules/12-authentication/expert.en.md)
- [Roadmap](../../overview.en.md)

## Sources

- [Data Protection configuration](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-11.0)
- [Cookie authentication](https://learn.microsoft.com/aspnet/core/security/authentication/cookie?view=aspnetcore-11.0)
- [Blazor interactive server-side rendering security](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
- [Passkeys](https://learn.microsoft.com/aspnet/core/security/authentication/passkeys/?view=aspnetcore-11.0)
