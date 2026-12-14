---
title: "Access control: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Access control: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP, a web app with sign-in · **Time:** ~1.5 h

## Why it matters

A user opens `/orders/1` and sees their order. They change the address to `/orders/2`. What do they see? If it is someone else's order, this is IDOR (insecure direct object reference): a direct reference to an object with no permission check.

## Authentication and authorization

| | Question | Refusal |
|---|---|---|
| authentication | who is this? | `401 Unauthorized` |
| authorization | may they? | `403 Forbidden` or `404 Not Found` |

`404` instead of `403` does not reveal whether someone else's object exists.

## Checking the object

```csharp
app.MapGet("/unsafe/{id}", (int id) => orders.TryGetValue(id, out var o) ? Results.Ok(o) : Results.NotFound());
app.MapGet("/orders/{id}", (int id, ClaimsPrincipal user) =>
    orders.TryGetValue(id, out var o) && o.Owner == user.Identity!.Name ? Results.Ok(o) : Results.NotFound());
```

Alice requests Bob's order at both addresses, then her own:

```text
alice /unsafe/2: 200 {"id":2,"owner":"bob","total":99}
alice /orders/2: 404
alice /orders/1: 200 {"id":1,"owner":"alice","total":10}
```

Both handlers require sign-in. Only the owner comparison sets them apart.

With a database it is convenient to put the owner into the query itself:

```sql
SELECT total FROM orders WHERE id = @id AND owner_id = @userId;
```

## Where identity comes from

Take the user name, role and tenant from a verified session or token, not from request parameters, hidden fields or headers that the client can send itself.

## Beginner mistakes

- ❌ Hiding the "Delete" button and not checking on the server → ✅ check on the server.
- ❌ `GET /orders?userId=5` with trust in `userId` → ✅ take the user from the session.
- ❌ Treating a GUID in the address as protection → ✅ check permissions: addresses leak through logs and links.

## Related materials

- [JWT in ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.en.md)
- [Authentication in Blazor](../../../blazor/modules/12-authentication/overview.en.md)

## Sources

- [OWASP: A01 Broken Access Control](https://owasp.org/Top10/2025/A01_2025-Broken_Access_Control/)
- [OWASP: IDOR Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Insecure_Direct_Object_Reference_Prevention_Cheat_Sheet.html)
