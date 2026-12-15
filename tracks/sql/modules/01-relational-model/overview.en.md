---
title: "The relational model"
lang: en
track: sql
kind: module
doc: overview
slug: 01-relational-model
part: 1
levels: [1, 2, 3, 4]
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# The relational model

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A relational database stores data in tables (relations): rows are facts, columns are typed attributes. Keys identify rows and link tables, constraints protect integrity. `NULL` plays a special role — "the value is unknown": it introduces three-valued logic (true, false, unknown), which trips people up most often.

## Key ideas

- A table is a set of rows of one structure; row order is not guaranteed without `ORDER BY`.
- A primary key uniquely identifies a row and is never `NULL`.
- A foreign key links tables and forbids referring to something that does not exist.
- `NULL` is not a value but "unknown": `NULL = NULL` gives `NULL`, not true.
- `WHERE` keeps only rows where the condition is true; "unknown" is dropped.
- Normalization: each fact is stored in one place.
- SQL is declarative: you describe the result, not the steps.

## Minimal example

```sql
SELECT NULL = NULL AS eq, NULL IS NULL AS is_null;
```

```text
 eq | is_null
----+---------
    | t
(1 row)
```

## When to use and when not to

- ✅ Structured data with relationships and an integrity requirement.
- ✅ Ad-hoc queries and reports over the same data.
- ❌ Storing comma-separated lists in a single column.
- ❌ Using `NULL` where a meaningful default is needed.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | tables, keys, constraints, `NULL` |
| [2. Advanced](advanced.en.md) | three-valued logic, `NOT IN`, `IS DISTINCT FROM` |
| [3. Expert](expert.en.md) | normal forms, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: SELECT](../02-select/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Track glossary](../../glossary.en.md)
