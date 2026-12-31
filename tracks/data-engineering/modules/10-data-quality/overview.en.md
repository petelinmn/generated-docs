---
title: "Data quality"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 10-data-quality
part: 3
levels: [1, 2, 3, 4]
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data quality

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A pipeline can run without errors and deliver wrong data. Quality checks are queries that look for bad rows and stop publication or warn.

## Key ideas

- A successful run does not mean correct data.
- Uniqueness, completeness, ranges, links, freshness and volume are checked.
- An empty table passes almost all row checks.
- For every check it is decided what to do on failure.

## Minimal example

```sql
SELECT id FROM orders GROUP BY id HAVING count(*) > 1;
```

## When you need it

- ✅ Whenever decisions are made from data.
- ❌ Hundreds of checks nobody reacts to.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | quality dimensions, checks, reaction to failure |
| [2. Advanced](advanced.en.md) | contracts, volume anomalies, quarantine |
| [3. Expert](expert.en.md) | priorities, incidents, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 10-data-quality level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 10-data-quality level 6` |

## Related materials

- Before: [06 · dbt](../06-transformations-with-dbt/overview.en.md)
- Next: [11 · Governance and cost](../11-governance-and-cost/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [05 · Data cleaning (pandas)](../../../pandas/modules/05-cleaning/overview.en.md)
- [12 · Reliable pipelines (pandas)](../../../pandas/modules/12-reliable-pipelines/overview.en.md)
