---
title: "Querying with LINQ: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, expression-tree, query-translation, query-cache, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Querying with LINQ: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`IQueryable` operators take not delegates but **expression trees** (`Expression<Func<...>>`): the C# compiler turns a lambda into a data structure that can be taken apart. A query goes through a pipeline:

```mermaid
flowchart LR
    A["LINQ expression tree"] --> B["Preprocessing<br/>parameters, navigation expansion"]
    B --> C["Translation<br/>to relational expressions"]
    C --> D["Postprocessing<br/>optimisations"]
    D --> E["SQL generation<br/>(provider)"]
    E --> F["Execution and shaper<br/>(materialisation)"]
```

- **Parameterisation.** Closure values (`limit`, `maxPrice`) are extracted from the tree and become command parameters. The query shape stays the same while values change — that is why such a query can be cached.
- **The query cache.** A compiled query (SQL and shaper) is cached by the shape of the tree. Repeated execution skips the expensive translation; for hot paths there are explicit compiled queries ([module 13](../../overview.en.md#part-2-advanced-topics)).
- **Navigation expansion.** An access `p.Category!.Name` turns into a `JOIN`; `o.Lines.Any(...)` into `EXISTS`.
- **Client evaluation.** Only the outermost projection (the final `Select`) may contain code EF Core cannot translate: it runs in the shaper, on the client. Everything else (filters, sorting, grouping) must translate, otherwise an exception.
- **The shaper** is compiled code that reads `DbDataReader` rows and creates objects or tuples.

## Reference

### Operators

| Group | Operators | SQL |
|---|---|---|
| Filter | `Where`, `OfType` | `WHERE` |
| Projection | `Select`, `SelectMany` | a column list, `JOIN`/`CROSS APPLY` |
| Order | `OrderBy`, `ThenBy`, `Reverse` (limited) | `ORDER BY` |
| Pages | `Skip`, `Take` | `LIMIT/OFFSET` or `OFFSET/FETCH` |
| Uniqueness | `Distinct` | `DISTINCT` |
| Grouping | `GroupBy` + aggregates | `GROUP BY`, `HAVING` |
| Aggregates | `Count`, `LongCount`, `Sum`, `Average`, `Min`, `Max` | aggregate functions |
| Quantifiers | `Any`, `All`, `Contains` | `EXISTS`, `NOT EXISTS`, `IN` |
| Element | `First`, `Single`, `Last`, `ElementAt` (+ `OrDefault`) | `LIMIT 1/2` |
| Joins | `Join`, `GroupJoin`, `LeftJoin`, `RightJoin` | `JOIN` |
| Sets | `Union`, `Concat`, `Intersect`, `Except` | `UNION [ALL]`, `INTERSECT`, `EXCEPT` |

### Functions in expressions

| Area | What translates |
|---|---|
| Strings | `Contains`, `StartsWith`, `EndsWith`, `Length`, `ToUpper`, `ToLower`, `Trim`, `Substring`, `IndexOf`, `Replace`, `string.IsNullOrEmpty`, `string.Concat`/`+` |
| Numbers | arithmetic, `%`, `Math.Abs/Round/Floor/Ceiling/Pow` (the set depends on the provider) |
| Date and time | the properties `Year`, `Month`, `Day`, addition (`AddDays`…), `DateTime.UtcNow` (note: not parameterised) |
| `EF.Functions` | `Like`, `Collate`, `Random`, date functions, full-text search (by provider) |
| `EF.Property<T>(e, "Name")` | a property by name, including a shadow one |
| Comparison with `null` | `== null` → `IS NULL` |

### Diagnostics

| Tool | What for |
|---|---|
| `ToQueryString()` | SQL without running |
| `TagWith("...")` | a comment in the SQL that helps find the query in logs |
| `LogTo` | commands and time |
| `ConfigureWarnings` | turn warnings (for example, about paging without ordering) into errors |

## Gotchas

### Gotcha 1. Your own method in `Where`

```csharp
context.Products.Where(p => IsRound(p.Price))   // InvalidOperationException
```

Result: `The LINQ expression 'DbSet<Product>() .Where(p => IsRound(p.Price))' could not be translated.` The exception is thrown at enumeration, not at building. EF Core has no silent client evaluation in `Where`.

### Gotcha 2. A closure is read at execution time

The result of a run: `(5, 2)` for the same `IQueryable` before and after changing the variable. A query is not a snapshot of values but an expression with a reference to a variable; the value is taken at every execution.

### Gotcha 3. `ToList()` before `Where`

In the example `6` rows were loaded to keep `4`. On a table of a million rows that is a million objects in memory. Filter before `ToList()`.

### Gotcha 4. `Contains` on a list and the SQL size

`ids.Contains(p.Id)` on SQLite turns into `IN (@ids1, @ids2, @ids3)` — a parameter per element. A very long list runs into the provider's parameter limits, so for thousands of values use a temporary table, a provider's collection parameter or batching. The translation differs between providers.

### Gotcha 5. Sorting after a projection into a `record`

```csharp
context.Products.GroupBy(p => p.Category!.Name)
    .Select(g => new CategoryStat(g.Key, g.Count(), g.Max(p => p.Price)))
    .OrderBy(s => s.Category);       // InvalidOperationException ... could not be translated
```

In this scenario the run ended with the exception `The LINQ expression 'DbSet<Product>() .OrderBy(e0 => e0.Category)' could not be translated`. The fix was checked: order the groups **before** the projection — `.GroupBy(...).OrderBy(g => g.Key).Select(...)`.

### Gotcha 6. `decimal` in SQLite

A comparison turns into `ef_compare(...)`, sorting into `COLLATE "EF_DECIMAL"`, a maximum into `ef_max(...)`: SQLite stores `decimal` as text, and EF Core adds user-defined functions. It works, but the SQL differs from what you will get on SQL Server or PostgreSQL — plans and indexes behave differently there.

### Gotcha 7. `SingleOrDefault` is not about "the first"

`SingleOrDefault(p => p.Price > 0)` with six rows → `InvalidOperationException`; for a missing row — `null`. If you need "any one" — `FirstOrDefault` with `OrderBy`.

## Code review checklist

- [ ] Filters, ordering and paging run on the server: no `ToList()` before `Where`/`OrderBy`.
- [ ] For reading there is a projection (`Select`) into the needed shape, not whole entities.
- [ ] No calls to methods and properties that do not translate to SQL; client evaluation is deliberate.
- [ ] Paging is stable: `Skip`/`Take` has a deterministic order.
- [ ] No query in a loop: related data comes in a single query.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| LINQ | type safety, composition | not everything translates, SQL must be checked |
| `FromSql` | full control over SQL | composition is lost in parts, strings |
| Compiled queries | less overhead on hot paths | more code |
| Dapper | simplicity and read speed | no tracking and navigations |

## Interview questions

**1. What is the difference between `IEnumerable<T>` and `IQueryable<T>`?**

<details><summary>Answer</summary>

`IEnumerable` takes delegates and runs in memory; `IQueryable` takes expression trees, and the provider translates them into a query to the source. A `Where().Select()` chain over `IQueryable` is one SQL, over `IEnumerable` it is filtering in memory.

</details>

**2. When does an EF Core query run?**

<details><summary>Answer</summary>

At enumeration (`ToList`, `foreach`, `First`, `Count`, `Any`…), not at building. Checked: `(0, 1, 2)` commands for "build", "enumerate", "enumerate twice".

</details>

**3. What happens if you call your own method inside `Where`?**

<details><summary>Answer</summary>

`InvalidOperationException: ... could not be translated`. Fix: rewrite with translatable expressions or narrow the selection and go to `AsEnumerable()`.

</details>

**4. How does `AsEnumerable()` differ from `ToList()`?**

<details><summary>Answer</summary>

Both move further processing into memory. `AsEnumerable()` is lazy: rows are read as they are enumerated; `ToList()` loads everything into a list at once.

</details>

**5. Why does SQL get a parameter and not the value?**

<details><summary>Answer</summary>

EF Core extracts closure values from the tree and passes them as parameters: this protects against SQL injection and lets the compiled query be cached by shape.

</details>

**6. (Trick) What does `query.Count()` return before and after changing a variable captured in the query?**

<details><summary>Answer</summary>

Different values: `(5, 2)` in the example. A closure value is read at every execution.

</details>

**7. Why is `ThenBy(p => p.Id)` needed in paging?**

<details><summary>Answer</summary>

To make the order stable: with equal values of the main sort key the database may return rows in any order, and pages may overlap or lose rows.

</details>

**8. Why is `Any()` better than `Count() > 0`?**

<details><summary>Answer</summary>

`Any()` translates to `EXISTS` and stops at the first row, while `Count()` counts all of them.

</details>

**9. What is a projection and why does it speed up reading?**

<details><summary>Answer</summary>

`Select` into a new type or an anonymous object: only the needed columns are selected, `JOIN`s are built over navigations, and the objects are not tracked. Less data over the network and less tracker work.

</details>

**10. (Trick) Where is code that EF Core cannot translate allowed?**

<details><summary>Answer</summary>

Only in the outermost `Select` projection: it runs on the client. In `Where`, `OrderBy`, `GroupBy` and other operators untranslatable code gives an exception.

</details>

**11. How is `Contains` on a list translated to SQL and what is the risk?**

<details><summary>Answer</summary>

To `IN (...)` with a parameter per element (SQLite). With very large lists you can hit parameter and query size limits; the translation differs between providers.

</details>

**12. (Trick) Why should `DateTime.Now` not be left inside a query?**

<details><summary>Answer</summary>

Such a value is computed on the database side or at translation time, and the query stops being reproducible. Take the time into a variable before the query: you get a parameter, and tests can be made deterministic.

</details>

## Cheat sheet

```text
IQueryable      a description of a query; runs at enumeration
Closure         the value is read at every execution
Untranslatable  your own method in Where → AsEnumerable() after server conditions
Select          the outer projection may run on the client
Paging          OrderBy + ThenBy(Id) + Skip/Take
Checking        ToQueryString(), LogTo, TagWith
```

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert theory](../../../csharp/modules/15-ef-core/expert.en.md)
- [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Client vs. Server Evaluation](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
- [Query Tags](https://learn.microsoft.com/en-us/ef/core/querying/tags)
- [Function Mappings](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/functions)
