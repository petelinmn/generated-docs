---
title: "Product analytics"
lang: en
track: clickhouse
kind: recipe
doc: overview
slug: product-analytics
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, product-analytics, funnel, retention, dau]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Product analytics

🌐 [Русский](overview.ru.md) · **English**

> User events in ClickHouse: active users, funnels, cohort retention, sessions and dashboard summaries.

## In short

Product analytics answers "how many people use the product", "where do they drop off" and "do they come back". All of it is computed from a "who, what, when" events table. ClickHouse has special aggregate functions for this: `windowFunnel` for funnels, `retention` for retention, `sequenceMatch` for sequences, and approximate `uniq` for unique users. The recipe builds the solution from an events table up to cohorts, sessions and summary tables. All queries were run on ClickHouse 26.8.

## Key ideas

- Events and users are different metrics: `count()` versus `uniqExact(user_id)`.
- A funnel is `windowFunnel` per user, without a `JOIN`.
- Retention is computed per cohort; the first `retention` condition defines the whole cohort.
- Unique counts do not add up: WAU ≠ the sum of DAU; summary tables store `uniqState` states.
- Sessions are computed with window functions from the pause between events.
- At large volumes use approximate `uniq`/`uniqCombined`.

## Minimal example

```sql
CREATE TABLE events (ts DateTime, user_id UInt32, event LowCardinality(String))
ENGINE = MergeTree ORDER BY (event, ts);

INSERT INTO events VALUES
    ('2026-12-01 10:00:00', 1, 'view_item'), ('2026-12-01 10:01:00', 1, 'add_to_cart'), ('2026-12-01 10:03:00', 1, 'purchase'),
    ('2026-12-01 11:00:00', 2, 'view_item'), ('2026-12-01 11:02:00', 2, 'add_to_cart'),
    ('2026-12-01 12:00:00', 3, 'view_item');

SELECT
    countIf(level >= 1) AS viewed,
    countIf(level >= 2) AS carted,
    countIf(level >= 3) AS purchased
FROM
(
    SELECT user_id, windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
);
```

```text
┌─viewed─┬─carted─┬─purchased─┐
│      3 │      2 │         1 │
└────────┴────────┴───────────┘
```

## When to use it and when not

| Need | Tool |
|---|---|
| Custom metrics over raw events, large volumes, joins with other data | ClickHouse |
| Ready-made reports without development | PostHog, Amplitude, Mixpanel |
| Transactional order and user data | an OLTP database (for example, [PostgreSQL](../../../postgresql/overview.en.md)) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | events table, DAU, funnel, retention, conversion and revenue |
| [2. Advanced](advanced.en.md) | cohorts, sessions, approximate uniques, a summary table, sequences, funnel breakdowns |
| [3. Expert](expert.en.md) | function reference, internals, pitfalls, alternatives, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn clickhouse product-analytics level 5` |
| 6. Tests | not created yet — `/learn clickhouse product-analytics level 6` |

## Related materials

- [04 · Queries and aggregations](../../modules/04-queries-and-aggregations/overview.en.md); [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md); [07 · JOINs and dictionaries](../../modules/07-joins-and-dictionaries/overview.en.md).
- Nearby: [log analytics](../log-analytics/overview.en.md); [clickhouse-connect](../../libraries/clickhouse-connect/overview.en.md) — reports in pandas.
