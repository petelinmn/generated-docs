---
title: "Blazor: authentication — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: authentication — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

`AuthenticationStateProvider` is the source of the `ClaimsPrincipal`. `CascadingAuthenticationState` passes the task down and updates it on an event; `AuthorizeView` calls `IAuthorizationService` with roles or a policy.

| Mode | Where the user comes from |
|---|---|
| Static SSR | `HttpContext.User` |
| Interactive Server | fixed when the circuit is created; the template provider revalidates periodically |
| WebAssembly | the state is serialized from the server (`AddAuthenticationStateSerialization` and `AddAuthenticationStateDeserialization`) |

## A decision about an object

**Code:** [`Documents.cs`](code/Examples/Documents.cs), [`Ex04_Document.razor`](code/Examples/Ex04_Document.razor)

```csharp
using Microsoft.AspNetCore.Authorization;

namespace Examples;

public sealed record Document(string Title, string Owner);

public sealed class OwnerRequirement : IAuthorizationRequirement;

public sealed class OwnerHandler : AuthorizationHandler<OwnerRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OwnerRequirement requirement, Document resource)
    {
        if (context.User.Identity?.Name == resource.Owner)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
```

```razor
@inject IAuthorizationService Authorization

<AuthorizeView Policy="Owner" Resource="Item">
    <Authorized><button @onclick="() => DeleteAsync(context)">delete</button></Authorized>
    <NotAuthorized><span>read only</span></NotAuthorized>
</AuthorizeView>
<p id="status">@status</p>

@code {
    [Parameter, EditorRequired] public Document Item { get; set; } = default!;

    private string status = "";

    private async Task DeleteAsync(AuthenticationState state)
    {
        // Hiding the button is not protection: the rights may have changed since the render.
        var result = await Authorization.AuthorizeAsync(state.User, Item, "Owner");
        status = result.Succeeded ? "deleted" : "forbidden";
    }
}
```

The policy is registered like this:

```csharp
builder.Services.AddAuthorizationCore(o =>
    o.AddPolicy("Owner", p => p.AddRequirements(new OwnerRequirement())));
builder.Services.AddSingleton<IAuthorizationHandler, OwnerHandler>();
```

## Reference

| Tool | Purpose |
|---|---|
| `AuthorizeView` (`Roles`, `Policy`, `Resource`, `Context`) | markup by rights |
| `[Authorize]` | protection of a page |
| `AuthorizeRouteView` | a check during routing |
| `AddCascadingAuthenticationState` | the state cascade |
| `AuthenticationStateProvider` | the source of the user |
| `IAuthorizationService` | a check in code |
| `IAuthorizationHandler`, `IAuthorizationRequirement` | your own rules |

## Gotchas

### Gotcha: WebAssembly can be modified

Everything checked in the browser can be bypassed by the user. The API must check rights itself.

### Gotcha: revoked rights live in a circuit

A role was removed in the database but the open tab still treats the user as an administrator. Revalidation (a revalidating provider) and a check at action time are needed. In .NET 11 a circuit can receive a refreshed user without reconnecting.

### Gotcha: `[Authorize]` on a component that is not a page

The attribute works for routable components. A nested component is protected with `AuthorizeView` and checks in code.

### Gotcha: roles and the claim type

A role is read from claims of the type set in the `ClaimsIdentity`. An external provider may send `role` or `groups` — check the mapping settings.

## Trade-offs and alternatives

- **Cookies or tokens.** For a Blazor Web App on one domain cookies are simpler and safer; tokens are needed for third-party APIs.
- **BFF.** Tokens stay on the server, the browser holds only a cookie.

## Interview questions

**1. How does authentication differ from authorization?**

<details><summary>Answer</summary>

Establishing identity versus checking rights.

</details>

**2. Why can't you sign in from an interactive component?**

<details><summary>Answer</summary>

A cookie is set only in an HTTP response.

</details>

**3. How do you get the user in a component?**

<details><summary>Answer</summary>

The cascading `Task<AuthenticationState>`.

</details>

**4. Does `AuthorizeView` protect?**

<details><summary>Answer</summary>

It only hides markup.

</details>

**5. How do you express "owner only"?**

<details><summary>Answer</summary>

A policy with a handler that receives the resource.

</details>

**6. What does `AuthorizeRouteView` do?**

<details><summary>Answer</summary>

It checks `[Authorize]` during routing.

</details>

**7. How does WebAssembly learn the user?**

<details><summary>Answer</summary>

From the state serialized by the server.

</details>

**8. What happens after a role is removed?**

<details><summary>Answer</summary>

An open circuit learns it only after revalidation.

</details>

**9. Why `authenticationType`?**

<details><summary>Answer</summary>

Without it `IsAuthenticated` is `false`.

</details>

**10. Where are rights checked in a WebAssembly application?**

<details><summary>Answer</summary>

On the API.

</details>

## Related materials

- Next: [13 · Error handling and logging](../13-error-handling-and-logging/expert.en.md)
- [JWT authentication](../../../csharp/recipes/jwt-auth/overview.en.md)

## Sources

- [Security](https://learn.microsoft.com/aspnet/core/blazor/security/?view=aspnetcore-11.0)
- [Resource-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased?view=aspnetcore-11.0)
