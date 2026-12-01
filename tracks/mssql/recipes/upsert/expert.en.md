---
title: "Upsert: scale and alternatives"
lang: en
track: mssql
kind: recipe
doc: expert
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Upsert: scale and alternatives

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Options

| Approach | Pros | Cons |
|---|---|---|
| `UPDATE` + `INSERT` with locks | clear and predictable | two statements |
| `MERGE WITH (HOLDLOCK)` | one statement, batches | more complex, many subtleties |
| insert and catch 2627 | simple with rare conflicts | exceptions as control flow |
| append event rows and sum | no contention for a row | needs aggregation |

## A hot row

All calls for one key queue up. Batching, splitting a counter into several rows or storing events help.

## Gotchas

- `HOLDLOCK` without a key index locks far more.
- Triggers fire on `MERGE` for each action performed.
- `WHEN NOT MATCHED BY SOURCE` without a filter affects the whole target table.

## Interview questions

**1. Why is `IF EXISTS` + `INSERT` wrong?**

<details><summary>Answer</summary>

Someone slips in between check and insert.

</details>

**2. Why `SERIALIZABLE` when the row is absent?**

<details><summary>Answer</summary>

To lock the range.

</details>

**3. Is `MERGE` race-safe?**

<details><summary>Answer</summary>

Not without `HOLDLOCK`.

</details>

**4. What does `$action` give?**

<details><summary>Answer</summary>

The performed action.

</details>

**5. What about duplicates in the source?**

<details><summary>Answer</summary>

An error; aggregate first.

</details>

**6. What is a hot row?**

<details><summary>Answer</summary>

A key everyone competes for.

</details>

**7. Is a unique index needed?**

<details><summary>Answer</summary>

Yes.

</details>

**8. How do you handle a deadlock?**

<details><summary>Answer</summary>

Retry.

</details>

**9. Trick: `NOT MATCHED BY SOURCE`?**

<details><summary>Answer</summary>

It concerns every target row without a match.

</details>

**10. Is there `ON CONFLICT`?**

<details><summary>Answer</summary>

No, that is PostgreSQL syntax.

</details>

## Cheat sheet

- `UPDLOCK, SERIALIZABLE`.
- `MERGE` only with `HOLDLOCK`.
- A unique key.

## Sources

- [MERGE](https://learn.microsoft.com/sql/t-sql/statements/merge-transact-sql?view=sql-server-ver16)

## Related materials

- [Indexes](../../modules/05-indexes/overview.en.md)
