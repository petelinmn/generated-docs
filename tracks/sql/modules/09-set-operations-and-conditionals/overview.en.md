---
title: "Set operations and conditional expressions"
lang: en
track: sql
kind: module
doc: overview
slug: 09-set-operations-and-conditionals
part: 2
levels: [1, 2, 3, 4]
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Set operations and conditional expressions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`UNION`, `INTERSECT` and `EXCEPT` combine query results as sets (with `ALL` versions that account for repeats). `CASE`, `COALESCE`, `NULLIF`, `greatest`/`least` express logic inside a query. And again the main source of errors is `NULL`: it falls into `ELSE`, is not equal to itself in `WHERE`, but is "the same" when comparing sets.

## Key ideas

- `UNION` removes duplicates, `UNION ALL` does not and is faster.
- `INTERSECT`/`EXCEPT` compare sets of rows; `NULL`s are treated as equal.
- Sets must match in column count and type compatibility.
- `INTERSECT` has higher precedence than `UNION`; parentheses change meaning.
- `CASE` is an expression; without `ELSE` it gives `NULL`, a condition with `NULL` goes to `ELSE`.
- `COALESCE` substitutes a value for `NULL`, `NULLIF` creates `NULL`.
- `IS DISTINCT FROM` is a `NULL`-safe comparison.

## Minimal example

```sql
SELECT v FROM a UNION SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 3
 4

(5 rows)
```

## When to use and when not to

- ✅ Gluing same-shaped selections (different tables, periods): `UNION ALL`.
- ✅ "What is in A and not in B": `EXCEPT` or `NOT EXISTS`.
- ❌ `UNION` where duplicates are impossible: extra sort/hash.
- ❌ `CASE` on a nullable column without a thought-out `ELSE`.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `UNION`/`INTERSECT`/`EXCEPT` and their `ALL` forms, type rules |
| [2. Advanced](advanced.en.md) | `CASE`, `COALESCE`, `NULLIF`, `greatest`/`least` |
| [3. Expert](expert.en.md) | precedence, `NULL` gotchas, plans |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: window functions](../08-window-functions/overview.en.md)
- [Next module: indexes](../10-indexes/overview.en.md)
- [Relational model and NULL](../01-relational-model/overview.en.md)
- [SQL dialects](../15-dialects/overview.en.md)
- [Subqueries and CTEs](../07-subqueries-and-cte/overview.en.md)
- [Track glossary](../../glossary.en.md)
