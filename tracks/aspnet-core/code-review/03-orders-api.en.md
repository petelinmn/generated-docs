---
title: "03 · An orders API and access control"
lang: en
track: aspnet-core
kind: code-review
doc: task
slug: 03-orders-api
part: 3
tags: [code-review]
versions: ".NET 11, xUnit v3"
status: draft
updated: 2026-12-16
---


# 03 · An orders API and access control 🔴

🌐 [Русский](03-orders-api.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An orders API. Authentication is configured in the application. Requirements:

- All endpoints require an authenticated user (`401` without one).
- A user sees only their own orders in the list; someone else's order by id is `404` (not `403`, so its existence is not revealed). The `Admin` role sees all orders.
- `DELETE /orders/{id}` is for `Admin` only (`403` for others); success is `204`.

## Code

`OrdersApi.cs`:

```csharp
using System.Security.Claims;

namespace Review.Orders;

public sealed record Order(int Id, string Owner, decimal Total);

public sealed class OrderStore(IEnumerable<Order> orders)
{
    private readonly List<Order> _orders = orders.ToList();

    public IReadOnlyList<Order> All() => _orders;

    public Order? Find(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public bool Remove(int id) => _orders.RemoveAll(o => o.Id == id) > 0;
}

public static class OrdersApi
{
    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder app, OrderStore store)
    {
        var group = app.MapGroup("/orders");

        group.MapGet("/", () => store.All());

        group.MapGet("/{id:int}", (int id) =>
            store.Find(id) is { } order ? Results.Ok(order) : Results.NotFound())
            .RequireAuthorization();

        group.MapDelete("/{id:int}", (int id, ClaimsPrincipal user) =>
            user.IsInRole("admin") && store.Remove(id) ? Results.NoContent() : Results.Forbid());

        return app;
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 3 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 24 · blocker · the list has no authentication and no owner filter**

This endpoint was forgotten when `RequireAuthorization()` was added, so anybody can call it, and it returns the orders of **all** users. It is safer to require authorization on the group (`MapGroup(...).RequireAuthorization()`): a new endpoint is then not open by oversight. The list is filtered by owner.

**PR comment:** "Blocker: open to everyone and returns everything"

</details>

<details><summary>Problem 2</summary>

**Line 27 · blocker · access to someone else's order by id**

Being authenticated is enough to read any order: ids are enumerated in sequence (IDOR, an insecure direct object reference). Check the owner (or the `Admin` role) on every object access and answer `404` for someone else's.

**PR comment:** "Blocker: IDOR, the owner is not checked"

</details>

<details><summary>Problem 3</summary>

**Line 30 · important · authorization inside the handler**

The delete endpoint does not require authentication and decides by itself what to answer. An anonymous caller gets `403` rather than `401`, and "no such order" cannot be told from "no rights". Authorization should be declared on the endpoint (a policy) and the handler answers only for the business result.

**PR comment:** "A policy on the endpoint instead of a check in code"

</details>

<details><summary>Problem 4</summary>

**Line 31 · blocker · the role name does not match**

The role is called `Admin` and the comparison with `"admin"` is case-sensitive: an administrator cannot delete anything. The role string should be one constant shared by all checks. A role check is better expressed as a policy: `RequireAuthorization(p => p.RequireRole(...))`.

**PR comment:** "Blocker: the `Admin` role is not recognised"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 9.** The copy of the list in the constructor protects the store from outside changes. Thread safety of the list is deliberately out of scope: the real store is a database.

</details>

<details><summary>Comments that do not count</summary>

A handler-level owner check is easily forgotten; it is safer in the data query (`WHERE Owner = @user`) or in a policy with resource-based authorization (`IAuthorizationService`).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/OrdersApi.cs](code/Fixed/OrdersApi.cs), [code/Tests/OrdersApiTests.cs](code/Tests/OrdersApiTests.cs).

```bash
cd tracks/aspnet-core/code-review/code
dotnet test --filter "FullyQualifiedName~OrdersApiTests"
```

</details>

<details><summary>Related materials</summary>

- [Authorization](../modules/10-authorization/overview.en.md)
- [Authentication](../modules/09-authentication/overview.en.md)
- [Minimal APIs](../modules/04-minimal-apis/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased)
- [OWASP: Broken Access Control](https://owasp.org/Top10/A01_2021-Broken_Access_Control/)

</details>
