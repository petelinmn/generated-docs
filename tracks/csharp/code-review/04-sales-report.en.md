---
title: "04 · Sales report for a period"
lang: en
track: csharp
kind: code-review
doc: task
slug: 04-sales-report
part: 1
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 04 · Sales report for a period 🟢

🌐 [Русский](04-sales-report.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds a sales report for a chosen period.

- Only **paid** orders dated from `from` to `to` inclusive go into the report.
- Figures: revenue, number of orders, average order value rounded to cents.
- The three best customers by the amount spent, from larger to smaller; equal amounts are ordered by name.
- If no order matches, the report consists of zeros and an empty list. This is not an error.
- `orders` is read from the database on every enumeration, so it must be enumerated once.

## Code

`SalesReport.cs`:

```csharp
namespace Shop.Reports;

public sealed record Order(string Customer, DateOnly Date, decimal Total, bool IsPaid);

public sealed record CustomerSpend(string Customer, decimal Spent);

public sealed record SalesReport(
    decimal Revenue, int Orders, decimal Average, IReadOnlyList<CustomerSpend> TopCustomers);

public static class SalesReportBuilder
{
    public static SalesReport Build(IEnumerable<Order> orders, DateOnly from, DateOnly to)
    {
        var inPeriod = orders.Where(o => o.Date >= from && o.Date <= to);

        var revenue = inPeriod.Where(o => o.IsPaid).Sum(o => o.Total);
        var count = inPeriod.Count();

        var top = inPeriod
            .Where(o => o.IsPaid)
            .GroupBy(o => o.Customer)
            .Take(3)
            .Select(g => new CustomerSpend(g.Key, g.Sum(o => o.Total)))
            .OrderByDescending(c => c.Spent)
            .OrderBy(c => c.Customer)
            .ToList();

        var average = Math.Round(revenue / count, 2, MidpointRounding.AwayFromZero);

        return new SalesReport(revenue, count, average, top);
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

**Lines 14–19 · important · the source is read three times**

`Where` is deferred: `inPeriod` is a description of a query, not its result. `Sum`, `Count` and `ToList` enumerate `orders` again, which means three trips to the database. The data may change between them, and the figures of the report will stop agreeing with each other.

Fix: materialize the selection once with `ToList()` and compute from it.

**PR comment:** "`inPeriod` is enumerated three times, that is three database queries. We need a single `ToList()`."

</details>

<details><summary>Problem 2</summary>

**Line 17 · important · unpaid orders in the order count**

Revenue is computed from paid orders, while `count` includes all orders of the period. The number of orders is too high and the average is too low.

Fix: one common filter by `IsPaid` and the date range for every figure.

**PR comment:** "`count` does not filter by `IsPaid`: the average order value comes out lower than it is."

</details>

<details><summary>Problem 3</summary>

**Line 22 · blocker · `Take(3)` comes before sorting**

The first three customers in the order of appearance are taken and only then sorted. The best customer who happens to be fourth will not make the list. With test data of three customers the error is invisible.

Fix: aggregate and sort first, then `Take(3)`.

**PR comment:** "Blocker: `Take(3)` takes an arbitrary three, not the best ones. Move it after sorting."

</details>

<details><summary>Problem 4</summary>

**Lines 24–25 · important · the second `OrderBy` replaces the first**

`OrderBy` sets a new order from scratch. As a result the list is sorted by name, and the amount matters only for equal names, which do not exist after grouping.

Fix: `.OrderByDescending(c => c.Spent).ThenBy(c => c.Customer)`.

**PR comment:** "The secondary key needs `ThenBy`, otherwise the sorting by amount is lost."

</details>

<details><summary>Problem 5</summary>

**Line 28 · blocker · division by zero for an empty period**

If there are no orders, `count` is 0 and the `decimal` division throws `DivideByZeroException`. The requirements say that an empty report is a normal case.

Fix: return an average of 0 when there are no orders.

**PR comment:** "Blocker: for a period without orders the report fails with `DivideByZeroException`."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 14.** `o.Date <= to` really does include the last day: `Date` is a `DateOnly` and has no time in it.
- **Line 16.** `Sum` over an empty sequence of `decimal` returns 0 and does not throw. Only the division needs protection.

</details>

<details><summary>Remarks that do not count</summary>

Grouping by customer name will merge two different people with the same name: the model has no customer id. This is a question about the data model, and it is worth asking the author.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/SalesReport.cs](code/Fixed/SalesReport.cs), [code/Tests/SalesTests.cs](code/Tests/SalesTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~SalesTests"
```

</details>

<details><summary>Related materials</summary>

- [07 · LINQ](../modules/07-linq/overview.en.md)
- [06 · Collections and generics](../modules/06-collections-and-generics/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Enumerable.ThenBy](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.thenby)
- [Introduction to LINQ queries](https://learn.microsoft.com/en-us/dotnet/csharp/linq/get-started/introduction-to-linq-queries)

</details>
