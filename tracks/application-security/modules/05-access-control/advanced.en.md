---
title: "Access control: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Access control: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Access models

| Model | The decision depends on | Example |
|---|---|---|
| RBAC | the user's role | `admin` sees reports |
| ABAC | attributes of the user, the object and the environment | a department employee sees department documents |
| ReBAC | relations between objects | a folder editor edits the files in it |

Roles answer "what is possible at all" but almost never "is this particular object allowed".

## Deny by default

In ASP.NET Core the fallback policy applies to endpoints with no requirements of their own:

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy("admin", p => p.RequireRole("admin"));
app.MapGet("/admin", () => "admin").RequireAuthorization("admin");
app.MapGet("/forgotten", () => "no attribute here");
```

```text
alice /admin: 403
anonymous /forgotten: 401
```

A forgotten attribute no longer opens an endpoint to everyone. Public addresses are marked explicitly: `AllowAnonymous()`.

## Resource-based checks

When the decision depends on the object, load it first and then ask `IAuthorizationService.AuthorizeAsync(user, order, "policy")`. The rule lives in an `AuthorizationHandler<TRequirement, TResource>` and is tested separately.

## Mass assignment

If the request body is bound straight to a model, the client can set any of its fields:

```csharp
app.MapPost("/users", (User u) => $"name={u.Name} admin={u.IsAdmin}");
app.MapPost("/users-dto", (NewUser u) => $"name={u.Name}");
app.MapPost("/users-strict", (StrictUser u) => $"name={u.Name}");

class User { public string Name { get; set; } = ""; public bool IsAdmin { get; set; } }
record NewUser(string Name);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
record StrictUser(string Name);
```

All three were sent `{"name":"eve","isAdmin":true}`:

```text
POST /users: 200 name=eve admin=True
POST /users-dto: 200 name=eve
POST /users-strict: 400
```

The first variant made the user an administrator. A DTO with only the allowed fields is the main defence; rejecting extra fields helps to notice attacks and typos.

## Best practices

- Deny by default and keep the rules in one place.
- Filter lists in the database query, not after fetching.
- Separate DTOs for input and output: extra fields leak in responses too.
- A "another user is refused" test for every endpoint with an object.
- Log access refusals and watch for spikes.

## Common mistakes

- ❌ Checking permissions on read but not on update and delete → ✅ check every operation.
- ❌ Protecting the page but not the API under it → ✅ check where the data is.
- ❌ Trusting a role in a token after it was revoked → ✅ a short lifetime or a database check.

## Related materials

- [Identity in Blazor: roles and claims](../../../blazor/recipes/identity-auth/overview.en.md)
- [PostgreSQL: security](../../../postgresql/modules/13-security/overview.en.md)

## Sources

- [ASP.NET Core: Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
- [OWASP: Mass Assignment Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Mass_Assignment_Cheat_Sheet.html)
