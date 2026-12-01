---
title: "Dapper: expert"
lang: en
track: mssql
kind: library
doc: expert
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Dapper builds and caches mapping code for a combination of query and types. So SQL glued together with inline values bloats the cache and opens injection: use parameters.

## Gotchas

- A string parameter goes as `nvarchar` by default; for a `varchar` column use `DbString { IsAnsi = true }`.
- The transaction must be passed as `transaction:`.
- `IN @ids` expands into separate parameters: pass large lists as a table-valued parameter.
- `QuerySingleAsync` throws `InvalidOperationException` when there are several rows.

## Trade-offs

| | Dapper | EF Core |
|---|---|---|
| SQL | you write it | generated from LINQ |
| object changes | not tracked | tracked |
| migrations | none | yes |

## Interview questions

**1. What is a micro-ORM?**

<details><summary>Answer</summary>

Mapping results without a model or tracking.

</details>

**2. Does Dapper protect from injection?**

<details><summary>Answer</summary>

Only if values are passed as parameters.

</details>

**3. `Single` versus `First`?**

<details><summary>Answer</summary>

The former demands uniqueness.

</details>

**4. How do you pass a list?**

<details><summary>Answer</summary>

`IN @ids` or a table-valued parameter.

</details>

**5. Is `QueryAsync` buffered?**

<details><summary>Answer</summary>

Yes by default.

</details>

**6. What is `splitOn`?**

<details><summary>Answer</summary>

The boundary between objects in a row.

</details>

**7. Who opens the connection?**

<details><summary>Answer</summary>

Dapper, if it is closed.

</details>

**8. Trick: is `ExecuteAsync` with an array a bulk load?**

<details><summary>Answer</summary>

No, the command runs per element; for volume use `SqlBulkCopy`.

</details>

**9. Where is the transaction?**

<details><summary>Answer</summary>

The `transaction` parameter.

</details>

**10. When do you choose EF Core?**

<details><summary>Answer</summary>

When you need a model, tracking and migrations.

</details>

## Cheat sheet

- Parameters only.
- Pick the method by expected row count.
- Large volumes not through `ExecuteAsync`.

## Sources

- [Dapper README](https://github.com/DapperLib/Dapper)

## Related materials

- [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
