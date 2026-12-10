---
title: "Product analytics: expert"
lang: en
track: clickhouse
kind: recipe
doc: expert
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics, funnel, retention, hyperloglog]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Product analytics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md) · **Time:** ~1.5 h

Scale, edge cases and alternatives. The queries were run on ClickHouse 26.8 on the data from the [basics](basics.en.md#data):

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
```

## Function reference

| Function | What it computes | Notes |
|---|---|---|
| `uniqExact(x)` | the exact number of distinct values | memory grows with the number of values |
| `uniq(x)` | approximate, adaptive sampling | a sample of at most 65,536 hashes; error is a fraction of a percent |
| `uniqCombined(x)`, `uniqCombined64(x)` | array → hash table → HyperLogLog | less memory than `uniq`; `64` is for more than 2³² values |
| `uniqHLL12(x)` | HyperLogLog, 2¹² cells | larger error than `uniq` (2.7% in the [example](advanced.en.md#approximate-uniques)); the docs recommend `uniq` or `uniqCombined` |
| `windowFunnel(window[, modes])(time, c1, …)` | the highest chain step reached | modes `strict_deduplication`, `strict_order`, `strict_increase` |
| `retention(c1, c2, …)` | an array of flags: c1, and c1 together with cN | the first condition defines the cohort |
| `sequenceMatch(pattern)(time, c1, …)`, `sequenceCount` | whether / how many times a sequence occurred | `(?N)`, `.`, `.*`, `(?t<=seconds)` |
| `groupBitmap(x)`, `groupBitmapAnd/Or` | exact user sets in a Roaring bitmap | audience intersections, segments |
| `-If`, `-State`, `-Merge` | combinators: condition, intermediate state, merge | work with any aggregate function |

## Internals

- **`uniq`** keeps a sample of value hashes — at most 65,536. When the sample overflows, the function keeps only hashes divisible by a growing power of two and multiplies their count back when counting. While there are few distinct values, the sample holds all hashes and the result is practically exact — like DAU in the [summary table](advanced.en.md#summary-table-for-dashboards).
- **`windowFunnel`** collects, for each user, the events matching the conditions, sorts them by time and walks through them, remembering the chain start time for each step. A step counts if no more than the window has passed since the start of the chain.
- **`-State` states** are a serialized intermediate aggregate value. `AggregatingMergeTree` stores them and combines them during merges, so late events of the same day simply add another state, and the total stays correct.

## Pitfalls

### 1. The sum of DAU is not WAU

```sql
SELECT
    sum(dau) AS sum_of_dau,
    (SELECT uniqExact(user_id) FROM events WHERE toDate(ts) BETWEEN '2026-11-30' AND '2026-12-06') AS wau
FROM
(
    SELECT toDate(ts) AS day, uniqExact(user_id) AS dau
    FROM events
    WHERE day BETWEEN '2026-11-30' AND '2026-12-06'
    GROUP BY day
);
```

```text
┌─sum_of_dau─┬─wau─┐
│       1930 │ 881 │
└────────────┴─────┘
```

**Why:** a person active five days out of seven is counted five times in the sum of DAU and once in WAU. Unique counts do not add up — they are combined: again over raw data or via `uniqMerge` from states.

### 2. The first `retention` condition defines the cohort

```sql
SELECT sum(r[1]) AS base, sum(r[2]) AS active_next_day
FROM
(
    SELECT user_id, retention(event = 'signup', toDate(ts) = '2026-11-24') AS r
    FROM events
    GROUP BY user_id
);
```

```text
┌─base─┬─active_next_day─┐
│ 1000 │             216 │
└──────┴─────────────────┘
```

**Why:** the first condition has no signup date, so the "base" became all 1000 users, and "returned the next day" became everyone active on November 24, including those who signed up that day. Hence 216 instead of 73 from the [correct query](basics.en.md#retention). The first condition must describe the cohort completely: the event **and** the date.

### 3. Equal timestamps and the window in a funnel

```sql
CREATE TABLE funnel_demo (user_id UInt32, ts DateTime('UTC'), event String) ENGINE = Memory;
INSERT INTO funnel_demo VALUES
    (1, '2026-12-01 10:00:00', 'view_item'), (1, '2026-12-01 10:00:00', 'add_to_cart'),
    (2, '2026-12-01 10:00:00', 'view_item'), (2, '2026-12-01 12:00:00', 'add_to_cart');

SELECT
    user_id,
    windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart') AS default_mode,
    windowFunnel(3600, 'strict_increase')(ts, event = 'view_item', event = 'add_to_cart') AS strict_increase
FROM funnel_demo
GROUP BY user_id
ORDER BY user_id;
```

```text
┌─user_id─┬─default_mode─┬─strict_increase─┐
│       1 │            2 │               1 │
│       2 │            1 │               1 │
└─────────┴──────────────┴─────────────────┘
```

**Why:** user 1 has both events in the same second. By default the step counts, although the order within the second is unknown; `strict_increase` requires strictly increasing time. User 2 added to the cart two hours after the view — outside the one-hour window, so they stayed at step 1. The window is counted from the **first** step of the chain, not between adjacent steps.

### 4. Anonymous users and logging in

Before login, events are written with a device identifier, after it with `user_id`. If they are not linked, one person is counted twice, and the "view → purchase" funnel breaks at login. The usual solution is a `device_id → user_id` mapping table on `ReplacingMergeTree` with a dictionary on top: queries normalize the identifier with `dictGetOrDefault` ([07 · JOINs and dictionaries](../../modules/07-joins-and-dictionaries/overview.en.md)).

### 5. The sorting key and per-user queries

`ORDER BY (event, ts)` is good for reports by event type, but a single user's event timeline reads the whole table. If both kinds of queries are needed, add a projection sorted by `user_id` ([06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md)) or put `user_id` in the key after the event type.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| Your own queries in ClickHouse | flexibility, raw events at hand, cheap at large volumes | dashboards, cohorts and funnels have to be built yourself |
| PostHog (stores events in ClickHouse) | ready-made funnels, retention, session recordings | less control over the schema |
| Amplitude, Mixpanel | a finished product, convenient reports | cost grows with event volume, data lives with the vendor |
| BigQuery, Snowflake | SQL, integration with the data warehouse | higher latency and cost for interactive queries |

## Interview questions

<details><summary>1. How do you compute WAU if you have a DAU table?</summary>

You cannot if only numbers are stored: unique counts do not add up. You need raw events or daily `uniqState` states combined with `uniqMerge`.

</details>

<details><summary>2. How does `uniq` differ from `uniqExact`?</summary>

`uniqExact` stores all values and is exact; `uniq` keeps a sample of at most 65,536 hashes, so its memory is bounded, and on large sets its error is a fraction of a percent.

</details>

<details><summary>3. How do you build a funnel without a JOIN?</summary>

`windowFunnel(window)(ts, cond1, …)` with `GROUP BY user_id` gives the highest step reached; then `countIf(level >= N)` for each step.

</details>

<details><summary>4. What does the window in `windowFunnel` mean, and what is it counted from?</summary>

The maximum time in seconds from the first step of the chain to the last counted one. A step later than the window does not count.

</details>

<details><summary>5. Trap: day-1 retention is 100%. What is wrong?</summary>

Most likely the first `retention` condition does not restrict the cohort by date, and everyone active on the given day counts as "returned", including those who just signed up.

</details>

<details><summary>6. How do you count sessions if the client does not mark them?</summary>

Window functions: `lagInFrame(ts)` per user, a "pause longer than 30 minutes" flag, and a running `sum` of the flags as the session number.

</details>

<details><summary>7. How do you make a fast DAU-per-platform dashboard?</summary>

A materialized view into `AggregatingMergeTree` with `uniqState(user_id)` per day and platform; the dashboard reads `uniqMerge` with the grouping it needs.

</details>

<details><summary>8. What do you do with events that arrive a day late?</summary>

Store states, not ready numbers: a late event adds its state to the right day, and `-Merge` takes it into account. Ready numbers would have to be recomputed.

</details>

<details><summary>9. How do you link anonymous events to a user after login?</summary>

A `device_id → user_id` mapping table (`ReplacingMergeTree`) and a dictionary; queries normalize the identifier with `dictGetOrDefault`.

</details>

<details><summary>10. How do you find users who added an item to the cart and bought within 10 minutes?</summary>

`sequenceMatch('(?1)(?t<=600)(?2)')(ts, event = 'add_to_cart', event = 'purchase')` with `GROUP BY user_id`.

</details>

<details><summary>11. Why do events in the same second give unexpected funnel results?</summary>

By default `windowFunnel` counts steps with equal timestamps, although their order is unknown. `strict_increase` requires strictly increasing time.

</details>

<details><summary>12. When should you compute product analytics yourself, and when take a ready-made product?</summary>

Yourself — when there are many events, you need non-standard metrics and joins with other data. A ready-made product — when getting reports quickly matters more than control and cost.

</details>

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md); [07 · JOINs and dictionaries](../../modules/07-joins-and-dictionaries/overview.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md).

## Sources

- [Parametric aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions)
- [uniq](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/uniq)
- [uniqCombined](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/uniqcombined)
- [Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [groupBitmap](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/groupbitmap)
