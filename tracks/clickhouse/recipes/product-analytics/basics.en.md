---
title: "Product analytics: basics"
lang: en
track: clickhouse
kind: recipe
doc: basics
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics, funnel, retention, dau]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Product analytics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Queries and aggregations](../../modules/04-queries-and-aggregations/overview.en.md) · **Time:** ~45 min

The minimal working solution: an events table, daily active users, a funnel, retention and purchase conversion. All queries were run in `clickhouse-client` on ClickHouse 26.8 (the container from the [track overview](../../overview.en.md)) in a separate database.

## Events table

Product analytics is built on a stream of events: who did what and when.

```sql
CREATE TABLE events
(
    ts       DateTime('UTC'),
    user_id  UInt32,
    event    LowCardinality(String),
    platform LowCardinality(String),
    revenue  Decimal(10, 2)
)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (event, ts);
```

- **`ORDER BY (event, ts)`** — most reports start with the event type and an interval: "purchases this week", "signups yesterday".
- **`PARTITION BY toYYYYMM(ts)`** — a partition per month: there are fewer events than log lines, and they are kept for years.
- **`LowCardinality`** for the event name and platform — there are dozens of them, not millions.

## Data

Two weeks of a product's life: 1000 users sign up during the first week, and some come back on the following days. On an active day a user opens the app and views an item; some add it to the cart, check out and pay. The decisions "did they come back" and "did they reach the step" are made by the deterministic hash `cityHash64`, so the data is the same on every run:

```sql
INSERT INTO events
SELECT
    toDateTime('2026-11-23 00:00:00', 'UTC') + toIntervalDay(day) + toIntervalSecond(user_id * 37 % 36000 + step * 60) AS ts,
    user_id,
    event,
    ['web', 'ios', 'android'][user_id % 3 + 1] AS platform,
    if(event = 'purchase', toDecimal64(10 + user_id % 50, 2), 0) AS revenue
FROM (SELECT number + 1 AS user_id, arrayJoin(range(14)) AS day FROM numbers(1000))
ARRAY JOIN
    ['signup', 'session_start', 'view_item', 'add_to_cart', 'checkout', 'purchase'] AS event,
    range(6) AS step
WHERE day >= user_id % 7
  AND (day = user_id % 7 OR cityHash64(user_id, day, 'active') % 100 < greatest(15, 60 - 5 * (day - user_id % 7)))
  AND multiIf(event = 'signup', day = user_id % 7,
              event IN ('session_start', 'view_item'), 1,
              event = 'add_to_cart', cityHash64(user_id, day) % 100 < 40,
              event = 'checkout', cityHash64(user_id, day) % 100 < 25,
              cityHash64(user_id, day) % 100 < 15);

SELECT event, count() AS events, uniqExact(user_id) AS users
FROM events
GROUP BY event
ORDER BY events DESC, event;
```

```text
┌─event─────────┬─events─┬─users─┐
│ session_start │   4338 │  1000 │
│ view_item     │   4338 │  1000 │
│ add_to_cart   │   1758 │   869 │
│ checkout      │   1074 │   682 │
│ signup        │   1000 │  1000 │
│ purchase      │    645 │   477 │
└───────────────┴────────┴───────┘
```

`count()` is how many times the event happened, `uniqExact(user_id)` is how many different users did it. These are different questions: 645 purchases were made by 477 people.

## Active users

DAU (daily active users) is the number of unique users per day:

```sql
SELECT toDate(ts) AS day, uniqExact(user_id) AS dau
FROM events
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─dau─┐
│ 2026-11-23 │ 142 │
│ 2026-11-24 │ 216 │
│ 2026-11-25 │ 305 │
│ 2026-11-26 │ 354 │
│ 2026-11-27 │ 414 │
│ 2026-11-28 │ 466 │
│ 2026-11-29 │ 511 │
│ 2026-11-30 │ 397 │
│ 2026-12-01 │ 358 │
│ 2026-12-02 │ 327 │
│ 2026-12-03 │ 247 │
│ 2026-12-04 │ 230 │
│ 2026-12-05 │ 192 │
│ 2026-12-06 │ 179 │
└────────────┴─────┘
```

During the first week the audience grows through signups, then it shrinks: fewer returning users come back every day. WAU and MAU are computed the same way — by `toMonday(ts)` and `toStartOfMonth(ts)`.

## Funnel

A funnel answers the question: how many users went through the steps in order. For each user, `windowFunnel(window)` finds the longest chain of steps in the given order that fits into the window (in seconds):

```sql
SELECT level, count() AS users
FROM
(
    SELECT
        user_id,
        windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'checkout', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
)
GROUP BY level
ORDER BY level;
```

```text
┌─level─┬─users─┐
│     1 │   131 │
│     2 │   187 │
│     3 │   205 │
│     4 │   477 │
└───────┴───────┘
```

`level` is the number of the last step reached. To get the classic funnel "how many reached at least step N", sum the numbers from the end: 477 reached the purchase, 477 + 205 = 682 reached checkout, and so on.

## Retention

Retention: what share of users comes back N days after signing up. `retention(cond1, cond2, …)` returns an array for the user: whether the first condition held, and for each next one, whether it held together with the first:

```sql
SELECT
    sum(r[1]) AS signed_up,
    sum(r[2]) AS day_1,
    sum(r[3]) AS day_7,
    round(100 * day_1 / signed_up, 1) AS day_1_pct,
    round(100 * day_7 / signed_up, 1) AS day_7_pct
FROM
(
    SELECT
        user_id,
        retention(
            event = 'signup' AND toDate(ts) = '2026-11-23',
            toDate(ts) = '2026-11-24',
            toDate(ts) = '2026-11-30') AS r
    FROM events
    GROUP BY user_id
);
```

```text
┌─signed_up─┬─day_1─┬─day_7─┬─day_1_pct─┬─day_7_pct─┐
│       142 │    73 │    33 │      51.4 │      23.2 │
└───────────┴───────┴───────┴───────────┴───────────┘
```

This is the retention of a single cohort — users who signed up on November 23. A table for all cohorts at once is covered in the [advanced theory](advanced.en.md#retention-cohorts).

## Conversion and revenue

```sql
SELECT
    uniqExact(user_id) AS users,
    uniqExactIf(user_id, event = 'purchase') AS payers,
    round(100 * payers / users, 1) AS conversion_pct,
    sum(revenue) AS revenue,
    round(revenue / users, 2) AS arpu,
    round(revenue / payers, 2) AS arppu
FROM events;
```

```text
┌─users─┬─payers─┬─conversion_pct─┬─revenue─┬──arpu─┬─arppu─┐
│  1000 │    477 │           47.7 │   22840 │ 22.84 │ 47.88 │
└───────┴────────┴────────────────┴─────────┴───────┴───────┘
```

The `-If` combinator turns any aggregate function into a conditional one: `uniqExactIf`, `sumIf`, `countIf`. ARPU is revenue per user, ARPPU is revenue per paying user.

## Common mistakes

- ❌ `count()` instead of `uniqExact(user_id)` for "how many users" → ✅ events and users are different metrics.
- ❌ A funnel by `JOIN`ing the events table to itself → ✅ `windowFunnel` in one pass.
- ❌ Retention as a ratio of DAU on different days → ✅ retention is computed per cohort: the same users.
- ❌ The sum of DAU over a week as WAU → ✅ `uniqExact` over the week: one person is active on several days ([expert theory](expert.en.md#1-the-sum-of-dau-is-not-wau)).
- ❌ Money in `Float64` → ✅ `Decimal`.

## Related materials

- Next: [advanced theory](advanced.en.md) — cohorts, sessions, approximate uniques, summary tables, sequences.
- [04 · Queries and aggregations](../../modules/04-queries-and-aggregations/overview.en.md); [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md).
- Nearby: [log analytics](../log-analytics/overview.en.md).
