---
title: "Quiz: querying with LINQ"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, iqueryable]
status: draft
updated: 2026-12-15
---

# Quiz: querying with LINQ

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When does the query go to the database?

```csharp
IQueryable<Product> q = context.Products.Where(p => p.Price > 10);   // 1
q = q.OrderBy(p => p.Name);                                           // 2
List<Product> list = q.ToList();                                      // 3
```

- A) on line 1
- B) on line 2
- C) on line 3
- D) on all three

<details><summary>Answer</summary>

**C.** `Where` and `OrderBy` over `IQueryable` only build a description; the SQL goes out at `ToList()`. Checked by counting commands: "build" — `0`, "enumerate" — `1`.
→ [Basics](basics.en.md#deferred-execution)

</details>

## 2. 🟢 What does `SingleOrDefault(p => p.Price > 0)` return with six matching rows?

- A) the first row
- B) `null`
- C) `InvalidOperationException`
- D) a list of six rows

<details><summary>Answer</summary>

**C.** `Single`/`SingleOrDefault` allow at most one row. For zero rows `SingleOrDefault` returns `null`. If you need "any" row — `FirstOrDefault` with `OrderBy`.
→ [Basics](basics.en.md#operators-that-run-the-query)

</details>

## 3. 🟢 What does the code print?

```csharp
decimal limit = 10m;
IQueryable<Product> query = context.Products.Where(p => p.Price > limit);
int first = query.Count();
limit = 40m;
int second = query.Count();
Console.WriteLine((first, second));
```

<details><summary>Answer</summary>

```text
(5, 2)
```

A variable from the closure is read at every execution of the query. At `10` five products match, at `40` two.
→ [Basics](basics.en.md#deferred-execution)

</details>

## 4. 🟢 Select all correct statements

- [ ] A) `Select` into a DTO reads only the needed columns
- [ ] B) `ToList()` before `Where` does not affect the amount of loaded data
- [ ] C) the value of `maxPrice` goes to SQL as a parameter
- [ ] D) `First()` without `OrderBy` guarantees "the earliest" row

<details><summary>Answer</summary>

**A, C.** B is wrong: `ToList()` loads the whole table (6 rows to keep 4 in the example). D is wrong: without sorting the "first" row is undefined.
→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

## 5. 🟡 What happens?

```csharp
static bool IsRound(decimal price) => price % 10 == 0;
context.Products.Where(p => IsRound(p.Price)).ToList();
```

- A) products with a round price are returned
- B) `InvalidOperationException ... could not be translated`
- C) `NullReferenceException`
- D) the filter runs in memory without an error

<details><summary>Answer</summary>

**B.** EF Core does not stay silent and does not fall back to client evaluation in `Where`. Solutions: rewrite the condition into a translatable one (`p.Price % 10 == 0` translates) or narrow the selection and call `AsEnumerable()`.
→ [Advanced](advanced.en.md#what-translates-and-what-does-not)

</details>

## 6. 🟡 What does the query return?

```csharp
context.Products
    .Where(p => p.Stock > 0)
    .AsEnumerable()
    .Where(p => IsRound(p.Price))
    .Select(p => p.Name)
    .ToList();
```

<details><summary>Answer</summary>

```text
["Chess"]
```

The database selects products in stock, the rest happens in memory. The round prices are `50` and `30`, but the product at `50` (`EF Core in Action`) is not in stock.
→ [Advanced](advanced.en.md#what-translates-and-what-does-not)

</details>

## 7. 🟡 Why is `ThenBy(p => p.Id)` used in paging?

- A) without it `Skip` does not work
- B) to make the order stable when the main key values are equal
- C) so that the query is cached
- D) it is a mandatory requirement of SQLite

<details><summary>Answer</summary>

**B.** With equal sort values the database may return rows in a different order, and pages will overlap or lose rows.
→ [Advanced](advanced.en.md#paging)

</details>

## 8. 🟡 Select all correct statements

- [ ] A) `ids.Contains(p.Id)` translates to `IN`
- [ ] B) `EF.Functions.Like` gives `LIKE` in SQL
- [ ] C) `Count() > 0` is better than `Any()`
- [ ] D) a condition on an aggregate after `GroupBy` turns into `HAVING`

<details><summary>Answer</summary>

**A, B, D.** C is wrong: `Any()` translates to `EXISTS` and stops at the first row.
→ [Advanced](advanced.en.md#contains-like-and-string-comparison)

</details>

## 9. 🔴 Find the problem

```csharp
var list = context.Orders.ToList();
var big = list.Where(o => o.Lines.Count > 5).ToList();
```

<details><summary>Answer</summary>

`ToList()` loads all orders into memory and only then is the filter applied. On top of that `Lines` is not loaded (no `Include`), so the condition is always false. The correct way is to filter in the query: `context.Orders.Where(o => o.Lines.Count > 5).ToList()` — EF Core translates `Count` into a subquery, without loading all orders.
→ [Expert](expert.en.md#gotcha-3-tolist-before-where)

</details>

## 10. 🔴 Open question

Describe what happens to an EF Core query from the lambda to the objects.

<details><summary>Key points of a good answer</summary>

- The lambda is compiled into an expression tree, and `IQueryable` accumulates operators.
- At enumeration closure values are extracted into parameters.
- Navigations are expanded, the tree is translated into relational expressions, the provider generates SQL.
- The compiled query is cached by the tree shape.
- The shaper reads `DbDataReader` and materialises objects; the outer projection may run on the client.

→ [Expert](expert.en.md#under-the-hood)

</details>
