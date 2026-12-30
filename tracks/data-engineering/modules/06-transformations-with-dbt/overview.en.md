---
title: "Transformations with dbt"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 06-transformations-with-dbt
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Transformations with dbt

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

dbt turns SQL transformations into a project: every table is a file with a `SELECT`, dependencies are derived from references, tests and documentation lie next to the code.

## Key ideas

- A model is one `SELECT`; dbt takes care of creating the object.
- `ref` sets both the table name and the dependency.
- A test is a query returning bad rows.
- A failed test stops dependent models.

## Minimal example

```sql
select customer, sum(total) as revenue
from {{ ref('stg_orders') }}
group by customer
```

## When you need it

- ✅ Many interconnected transformations in a warehouse.
- ❌ Extracting and loading data: dbt does not do that.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | models, ref, tests, execution order |
| [2. Advanced](advanced.en.md) | materializations, incremental models, snapshots |
| [3. Expert](expert.en.md) | project structure, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 06-transformations-with-dbt level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 06-transformations-with-dbt level 6` |

## Related materials

- Before: [03 · Warehouse modeling](../03-data-warehouse-modeling/overview.en.md), [05 · Orchestration](../05-orchestration/overview.en.md)
- Next: [07 · Distributed processing](../07-distributed-processing/overview.en.md)
