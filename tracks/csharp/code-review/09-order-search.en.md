---
title: "09 · Searching orders by number"
lang: en
track: csharp
kind: code-review
doc: task
slug: 09-order-search
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 09 · Searching orders by number 🟡

🌐 [Русский](09-order-search.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds order search to a multi-tenant application on EF Core.

- A user sees only orders of customers of their own organization (`tenantId` comes from the token).
- Orders whose number starts with `prefix` are found; the user types `prefix`.
- The result is sorted by number, pages are numbered **from 1**.
- If there are enough matching orders, a page has exactly `pageSize` items.
- The orders table is large. `ShopContext` comes from DI, one per HTTP request.

## Code

`OrderSearch.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop.Search;

public class Customer
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = "";
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string Number { get; set; } = "";
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
}

public sealed record OrderItem(string Number, string CustomerName);

public sealed class OrderSearch(ShopContext db)
{
    public async Task<List<OrderItem>> FindAsync(
        int tenantId, string prefix, int page, int pageSize, CancellationToken ct = default)
    {
        var orders = await db.Orders
            .FromSqlRaw($"SELECT * FROM Orders WHERE Number LIKE '{prefix}%'")
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var result = new List<OrderItem>();

        foreach (var order in orders)
        {
            var customer = await db.Customers.FirstAsync(c => c.Id == order.CustomerId, ct);

            if (customer.TenantId == tenantId)
            {
                result.Add(new OrderItem(order.Number, customer.Name));
            }
        }

        return result;
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**5 problems:** 2 blockers and 3 important ones. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 34 · blocker · SQL injection**

`prefix` is put into the query text. The input `' OR 1=1 --` cancels the condition, and from there other tables can be read and data changed. The compiler warns about it (`EF1002`).

Fix: LINQ (`o.Number.StartsWith(prefix)`) or `FromSql` with interpolation, which turns values into parameters.

**PR comment:** "Blocker: SQL injection through `prefix`. Rewrite it in LINQ."

</details>

<details><summary>Problem 2</summary>

**Lines 34–36 · important · pagination without `OrderBy`**

Without sorting the database promises no row order: pages may overlap and skip records, and the requirement "sorted by number" is not met. A reliable order must be unique: the number and then `Id`.

There is no test for this: on a small database the order happens to match.

**PR comment:** "`Skip`/`Take` without `OrderBy` gives unstable pages. Add `OrderBy(Number).ThenBy(Id)`."

</details>

<details><summary>Problem 3</summary>

**Line 35 · important · the first page is skipped**

Pages are numbered from 1, and `Skip(page * pageSize)` skips `pageSize` records on the first page.

Fix: `Skip((page - 1) * pageSize)` and a check that `page >= 1`.

**PR comment:** "Pages start at one: it should be `(page - 1) * pageSize`."

</details>

<details><summary>Problem 4</summary>

**Lines 41–48 · blocker · the tenant filter comes after pagination**

A page is filled with orders of all organizations, and only then the foreign ones are dropped. The user sees partial or empty pages although their orders exist. And data isolation rests on a check in a loop that is easy to lose in an edit.

Fix: a condition on `TenantId` in the query itself, before `Skip`/`Take`. The most reliable way is a global query filter.

**PR comment:** "Blocker: the tenant filter is applied after pagination, pages will be empty. Move it into the query."

</details>

<details><summary>Problem 5</summary>

**Line 43 · important · the N+1 query problem**

A separate customer query runs for every order of the page: 51 trips to the database for 50 records.

Fix: the projection `Select(o => new OrderItem(o.Number, o.Customer.Name))` gives one query with a `JOIN`.

**PR comment:** "N+1: the customer is loaded in a loop. A single projection solves it."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 16.** `Customer Customer { get; set; } = null!;` is the usual way to describe a required navigation with nullable reference types on.
- **Line 28.** `OrderSearch` does not dispose `ShopContext`. That is right: the DI container creates and disposes it.

</details>

<details><summary>Remarks that do not count</summary>

Read-only queries load tracked entities: `AsNoTracking` or a projection removes that. `pageSize` is not limited: a client can request the whole table.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/OrderSearch.cs](code/Fixed/OrderSearch.cs), [code/Tests/SearchTests.cs](code/Tests/SearchTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~SearchTests"
```

</details>

<details><summary>Related materials</summary>

- [15 · EF Core](../modules/15-ef-core/overview.en.md)
- [Pagination and filtering](../recipes/pagination-filtering/overview.en.md)
- [07 · LINQ](../modules/07-linq/overview.en.md)

</details>

<details><summary>Sources</summary>

- [EF Core: SQL queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [EF Core: pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)
- [EF Core: global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)

</details>
