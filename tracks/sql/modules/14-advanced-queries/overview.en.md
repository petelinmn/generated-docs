---
title: "Advanced queries"
lang: en
track: sql
kind: module
doc: overview
slug: 14-advanced-queries
part: 3
levels: [1, 2, 3, 4]
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Advanced queries

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A set of patterns solving typical analytical tasks in a single query: top-N per group, series and gaps (gaps and islands), sessions by inactivity, pivot tables, deduplication, calendar filling, median, graph traversal and JSON building. Almost all are built from window functions, CTEs, `LATERAL` and conditional aggregation.

## Key ideas

- Top-N per group: `row_number() OVER (PARTITION BY ...)` or `LATERAL ... LIMIT`.
- Gaps and islands: date minus row number is constant within a series.
- Sessions: `lag` + `CASE` marks the start, a running sum numbers them.
- Pivot: `sum(...) FILTER (WHERE ...)`; unpivot: `LATERAL (VALUES ...)`.
- Duplicates: numbering with `row_number()` and deleting `rn > 1`.
- Time gaps: `generate_series` + `LEFT JOIN`.
- Graphs: a recursive CTE accumulating path and cost — only for small acyclic data.

## Minimal example

```sql
SELECT user_id, min(day) AS from_day, max(day) AS to_day, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) s
GROUP BY user_id, grp ORDER BY user_id, from_day;
```

```text
 user_id |  from_day  |   to_day   | days
---------+------------+------------+------
       1 | 2026-03-01 | 2026-03-03 |    3
       1 | 2026-03-05 | 2026-03-06 |    2
       1 | 2026-03-09 | 2026-03-09 |    1
       2 | 2026-03-01 | 2026-03-01 |    1
       2 | 2026-03-03 | 2026-03-04 |    2
(5 rows)
```

## When to use and when not to

- ✅ Reports and analytics: when running the logic next to the data pays off.
- ✅ One-off exports and data quality checks (duplicates, gaps).
- ❌ Complex business logic in a single unreadable query: split into CTEs.
- ❌ Traversing big graphs by recursing over all paths.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | top-N, group leader, pivot/unpivot, duplicates, median |
| [2. Advanced](advanced.en.md) | gaps and islands, sessions, time gaps |
| [3. Expert](expert.en.md) | paths in a graph, JSON aggregation, pairs and neighbors |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: schema design](../13-schema-design/overview.en.md)
- [Next module: SQL dialects](../15-dialects/overview.en.md)
- [Window functions](../08-window-functions/overview.en.md)
- [Subqueries and CTEs](../07-subqueries-and-cte/overview.en.md)
- [Algorithms: graphs](../../../algorithms/overview.en.md)
- [Track glossary](../../glossary.en.md)
