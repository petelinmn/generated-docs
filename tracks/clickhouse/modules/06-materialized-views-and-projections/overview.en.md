---
title: "Materialized views and projections"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 06-materialized-views-and-projections
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Materialized views and projections

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

So that reports do not recompute billions of rows every time, ClickHouse offers two tools. A **materialized view** is an insert trigger: it transforms every new block and writes the result into another table. A **projection** is a hidden copy of the data inside the table with a different order or pre-aggregation that the optimizer picks by itself. The module shows how to build them and where they differ from what PostgreSQL leads you to expect.

## Key ideas

- An incremental view sees only the block being inserted, not the whole table.
- The result is stored in an ordinary table, often `AggregatingMergeTree`.
- Deletes and updates of the source do not reach the view.
- A refreshable view recomputes its query as a whole on a schedule.
- A projection is transparent to queries but takes space and makes inserts costlier.

## Minimal example

```sql
CREATE TABLE hits (ts DateTime('UTC'), site LowCardinality(String), user_id UInt32)
ENGINE = MergeTree ORDER BY (site, ts);

CREATE TABLE daily
(
    day   Date,
    site  LowCardinality(String),
    views SimpleAggregateFunction(sum, UInt64),
    users AggregateFunction(uniq, UInt32)
)
ENGINE = AggregatingMergeTree ORDER BY (site, day);

CREATE MATERIALIZED VIEW daily_mv TO daily AS
SELECT toDate(ts) AS day, site, count() AS views, uniqState(user_id) AS users
FROM hits
GROUP BY day, site;

INSERT INTO hits VALUES
    ('2026-12-08 10:00:00', 'shop', 1), ('2026-12-08 11:00:00', 'shop', 2);
INSERT INTO hits VALUES
    ('2026-12-08 12:00:00', 'shop', 1), ('2026-12-08 12:30:00', 'blog', 3);

SELECT site, day, sum(views) AS views, uniqMerge(users) AS users
FROM daily
GROUP BY site, day
ORDER BY site;
```

```text
┌─site─┬────────day─┬─views─┬─users─┐
│ blog │ 2026-12-08 │     1 │     1 │
│ shop │ 2026-12-08 │     3 │     2 │
└──────┴────────────┴───────┴───────┘
```

## When to use and when not

- ✅ Frequent reports over predictable dimensions: pre-aggregate with a view.
- ✅ A second lookup order over the same rows: a projection.
- ❌ A view with a join as an "always up to date mart".
- ❌ Dozens of views on one hot table: each slows inserts down.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | what a view is, the target table, summing |
| [2. Advanced](advanced.en.md) | aggregate states, backfilling, refreshable views, projections |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 06-materialized-views-and-projections level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 06-materialized-views-and-projections level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [queries and aggregations](../04-queries-and-aggregations/overview.en.md), [loading data](../05-inserting-data/overview.en.md)
- Next: [07 · Joins and dictionaries](../07-joins-and-dictionaries/overview.en.md)
- [Views in PostgreSQL](../../../postgresql/modules/07-views-functions/overview.en.md), refreshed on command
- [Event sourcing and CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md): read models built from an event stream
- [Recipe: log analytics in ClickHouse](../../recipes/log-analytics/overview.en.md)
- [Recipe: product analytics in ClickHouse](../../recipes/product-analytics/overview.en.md)
