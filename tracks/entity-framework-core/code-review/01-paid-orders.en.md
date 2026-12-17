---
title: "01 · A report of paid orders"
lang: en
track: entity-framework-core
kind: code-review
doc: task
slug: 01-paid-orders
part: 1
tags: [code-review]
versions: ".NET 11, EF Core 11, SQLite, xUnit v3"
status: draft
updated: 2026-12-16
---


# 01 · A report of paid orders 🟢

🌐 [Русский](01-paid-orders.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A report for a "Large orders" page. Requirements:

- `PaidOrdersOver(minTotal)` returns the paid orders with a total of at least `minTotal` (in cents): the order number, the customer name, the total. The largest first.
- The orders table holds millions of rows while only dozens of orders match: filtering and sorting happen in the database, in a single query.
- The data is only read.

## Code

`PaidOrders.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

namespace Review.PaidOrders;

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public long TotalCents { get; set; }
    public bool Paid { get; set; }
}

public sealed record OrderRow(int OrderId, string Customer, long TotalCents);

public sealed class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
}

public static class Reports
{
    public static List<OrderRow> PaidOrdersOver(ShopDb db, long minTotal)
    {
        var rows = new List<OrderRow>();
        foreach (var order in db.Orders.ToList())
        {
            if (order.Paid && order.TotalCents >= minTotal)
            {
                var customer = db.Customers.Find(order.CustomerId)!;
                rows.Add(new OrderRow(order.Id, customer.Name, order.TotalCents));
            }
        }
        return rows.OrderByDescending(r => r.TotalCents).ToList();
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 32 · blocker · the whole table is loaded into memory**

`ToList()` runs a query with no conditions and brings in all millions of orders, while the `Paid` and `TotalCents` checks happen in the application. The conditions must be part of the query (`Where` before `ToList`) so the database applies them and indexes work.

**PR comment:** "Blocker: filtering after `ToList()`"

</details>

<details><summary>Problem 2</summary>

**Line 32 · important · the loaded entities are tracked**

The report only reads, yet every entity goes into the `ChangeTracker` and the context keeps its snapshots. A projection into a DTO is not tracked; for entities use `AsNoTracking()`.

**PR comment:** "No tracking needed: a projection or `AsNoTracking`"

</details>

<details><summary>Problem 3</summary>

**Line 36 · blocker · a query per customer (N+1)**

`Find` goes to the database whenever the customer is not yet in the context: a report over N customers costs N+1 queries and the time grows with the number of results. Fetch the related data in one query: a `Select` projection with `o.Customer.Name`, or `Include`.

**PR comment:** "Blocker: N+1, project through the navigation"

</details>

<details><summary>Problem 4</summary>

**Line 40 · important · sorting in memory**

The sort runs over data that is already loaded. `OrderByDescending` must come before materialization, where it turns into the database's `ORDER BY`.

**PR comment:** "`OrderByDescending` before `ToList()`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 15.** An amount in `long` cents rather than `decimal` or `double` is the right choice: integers accumulate no error, and the SQLite provider cannot sort `decimal` in `ORDER BY`.

</details>

<details><summary>Comments that do not count</summary>

The query needs an index on `(Paid, TotalCents)`; without it the database still scans the table, though it no longer ships it over the wire.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/PaidOrders.cs](code/Fixed/PaidOrders.cs), [code/Tests/PaidOrdersTests.cs](code/Tests/PaidOrdersTests.cs).

```bash
cd tracks/entity-framework-core/code-review/code
dotnet test --filter "FullyQualifiedName~PaidOrdersTests"
```

</details>

<details><summary>Related materials</summary>

- [Querying with LINQ](../modules/03-querying-with-linq/overview.en.md)
- [Loading related data](../modules/07-loading-related-data/overview.en.md)
- [Performance](../modules/13-performance/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Efficient querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)
- [Tracking vs. no-tracking queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Loading related data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)

</details>
