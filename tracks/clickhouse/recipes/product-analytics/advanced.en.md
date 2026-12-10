---
title: "Product analytics: advanced"
lang: en
track: clickhouse
kind: recipe
doc: advanced
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics, cohort, sessionization, window-functions, materialized-view]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Product analytics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md); [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md) · **Time:** ~1.5 h

A production solution: retention for all cohorts, sessions via window functions, approximate uniques, a summary table for dashboards, event sequences and funnel breakdowns. The queries were run on ClickHouse 26.8 on the data from the [basics](basics.en.md#data):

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

## Retention cohorts

A cohort is the users who signed up on the same day. A retention table shows, for each cohort, the share who came back on day 1, 3 and 7. No `JOIN`: in a single pass we find each user's signup date and set of active days, then turn the days into offsets from signup:

```sql
SELECT
    cohort,
    count() AS users,
    round(100 * countIf(has(offsets, 1)) / users, 1) AS d1_pct,
    round(100 * countIf(has(offsets, 3)) / users, 1) AS d3_pct,
    round(100 * countIf(has(offsets, 7)) / users, 1) AS d7_pct
FROM
(
    SELECT
        user_id,
        minIf(toDate(ts), event = 'signup') AS cohort,
        arrayMap(d -> dateDiff('day', cohort, d), groupUniqArray(toDate(ts))) AS offsets
    FROM events
    GROUP BY user_id
)
GROUP BY cohort
ORDER BY cohort;
```

```text
┌─────cohort─┬─users─┬─d1_pct─┬─d3_pct─┬─d7_pct─┐
│ 2026-11-23 │   142 │   51.4 │   42.3 │   23.2 │
│ 2026-11-24 │   143 │   53.1 │   45.5 │   25.9 │
│ 2026-11-25 │   143 │   51.7 │   46.2 │   24.5 │
│ 2026-11-26 │   143 │   56.6 │   39.9 │   21.7 │
│ 2026-11-27 │   143 │   60.1 │   44.1 │   27.3 │
│ 2026-11-28 │   143 │   53.1 │   41.3 │   29.4 │
│ 2026-11-29 │   143 │   53.1 │   42.7 │   25.9 │
└────────────┴───────┴────────┴────────┴────────┘
```

Cohorts of the same size are retained similarly: about half come back the next day and about a quarter after a week. On real data such a table shows how a product change affected new users.

## Sessions

An event does not carry a session number — it is computed: a new session starts if more than 30 minutes have passed since the user's previous event. Window functions do this in one pass:

```sql
SELECT count() AS sessions, round(avg(duration_s)) AS avg_s, max(duration_s) AS max_s
FROM
(
    SELECT user_id, session_n, dateDiff('second', min(ts), max(ts)) AS duration_s
    FROM
    (
        SELECT user_id, ts, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session_n
        FROM
        (
            SELECT
                user_id,
                ts,
                if(dateDiff('second', lagInFrame(ts) OVER (PARTITION BY user_id ORDER BY ts), ts) > 1800, 1, 0) AS new_session
            FROM events
        )
    )
    GROUP BY user_id, session_n
);
```

```text
┌─sessions─┬─avg_s─┬─max_s─┐
│     4338 │   122 │   300 │
└──────────┴───────┴───────┘
```

`lagInFrame(ts)` returns the time of the user's previous event, and for the first event a default value (the year 1970), so the difference is huge and a session starts. The running sum of the `new_session` flags gives the session number. There are 4338 sessions here — one per active day, as in the data.

## Approximate uniques

`uniqExact` stores all values and needs gigabytes of memory for hundreds of millions of users. Approximate functions keep a compact "fingerprint" of the set:

```sql
SELECT
    uniqExact(number % 3000000) AS exact,
    uniq(number % 3000000) AS uniq,
    uniqCombined(number % 3000000) AS combined,
    uniqHLL12(number % 3000000) AS hll12
FROM numbers(10000000);
```

```text
┌───exact─┬────uniq─┬─combined─┬───hll12─┐
│ 3000000 │ 3008683 │  3020008 │ 3080882 │ -- 3.08 million
└─────────┴─────────┴──────────┴─────────┘
```

Here the error of `uniq` is 0.3%, `uniqCombined` 0.7%, `uniqHLL12` 2.7%. Dashboards usually use `uniq` or `uniqCombined`, and reports reconciled with accounting use `uniqExact`. The `-- 3.08 million` note is added by `clickhouse-client` itself for large numbers.

## Summary table for dashboards

A dashboard with DAU per platform should not read all events every time. A materialized view stores `uniq` states per day:

```sql
CREATE TABLE dau
(
    day      Date,
    platform LowCardinality(String),
    users    AggregateFunction(uniq, UInt32)
)
ENGINE = AggregatingMergeTree
ORDER BY (platform, day);

CREATE MATERIALIZED VIEW dau_mv TO dau AS
SELECT toDate(ts) AS day, platform, uniqState(user_id) AS users
FROM events
GROUP BY day, platform;

INSERT INTO dau SELECT toDate(ts), platform, uniqState(user_id) FROM events GROUP BY 1, 2;

SELECT day, uniqMerge(users) AS dau
FROM dau
WHERE day >= '2026-11-30'
GROUP BY day
ORDER BY day;

SELECT uniqMerge(users) AS wau_nov30_dec6 FROM dau WHERE day BETWEEN '2026-11-30' AND '2026-12-06';
```

```text
┌────────day─┬─dau─┐
│ 2026-11-30 │ 397 │
│ 2026-12-01 │ 358 │
│ 2026-12-02 │ 327 │
│ 2026-12-03 │ 247 │
│ 2026-12-04 │ 230 │
│ 2026-12-05 │ 192 │
│ 2026-12-06 │ 179 │
└────────────┴─────┘
┌─wau_nov30_dec6─┐
│            881 │
└────────────────┘
```

`uniq` states can be combined: daily per-platform states give DAU across all platforms and the **correct** WAU — uniques over the week, not the sum of daily values. On 1000 users `uniq` matched the exact values from the [basics](basics.en.md#active-users): small sets need no approximation.

## Sequences

`sequenceMatch(pattern)(time, cond1, cond2, …)` checks whether a user has events in the given order; the pattern can limit the time between steps:

```sql
SELECT
    countIf(any_gap) AS cart_then_purchase,
    countIf(within_1m) AS within_1_min,
    countIf(within_2m) AS within_2_min
FROM
(
    SELECT
        user_id,
        sequenceMatch('(?1).*(?2)')(ts, event = 'add_to_cart', event = 'purchase') AS any_gap,
        sequenceMatch('(?1)(?t<=60)(?2)')(ts, event = 'add_to_cart', event = 'purchase') AS within_1m,
        sequenceMatch('(?1)(?t<=120)(?2)')(ts, event = 'add_to_cart', event = 'purchase') AS within_2m
    FROM events
    GROUP BY user_id
);
```

```text
┌─cart_then_purchase─┬─within_1_min─┬─within_2_min─┐
│                477 │            0 │          477 │
└────────────────────┴──────────────┴──────────────┘
```

In the data there are exactly 2 minutes between the cart and the purchase (with the `checkout` step in between), so the one-minute limit holds for nobody. Events that match none of the conditions (`checkout`) are skipped by the function: `(?1)(?2)` means "the next of the events taken into account". `sequenceCount` with the same pattern counts how many times the sequence occurred.

## Funnel breakdowns

```sql
SELECT
    platform,
    count() AS users,
    countIf(level >= 2) AS carted,
    countIf(level = 4) AS purchased,
    round(100 * purchased / users, 1) AS conversion_pct
FROM
(
    SELECT
        user_id,
        any(platform) AS platform,
        windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'checkout', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
)
GROUP BY platform
ORDER BY platform;
```

```text
┌─platform─┬─users─┬─carted─┬─purchased─┬─conversion_pct─┐
│ android  │   333 │    283 │       155 │           46.5 │
│ ios      │   334 │    295 │       157 │             47 │
│ web      │   333 │    291 │       165 │           49.5 │
└──────────┴───────┴────────┴───────────┴────────────────┘
```

`countIf(level >= N)` gives "reached at least step N" directly. A breakdown by platform, country or app version is a field in the outer query's `GROUP BY`.

## Common mistakes

- ❌ Retention via a `JOIN` of events with signups on large data → ✅ one pass: `minIf` for the signup date and `groupUniqArray` for the days.
- ❌ A client-side session number as the only source → ✅ compute sessions on the server from the pause between events.
- ❌ `uniqExact` on dashboards over billions of events → ✅ `uniq`/`uniqCombined` and states in a summary table.
- ❌ Storing ready DAU numbers in a summary table and adding them up into WAU → ✅ store `uniqState` states and combine them with `uniqMerge`.
- ❌ Expecting a materialized view to process old data → ✅ move it with `INSERT ... SELECT`.

## Related materials

- Back: [basics](basics.en.md). Next: [expert theory](expert.en.md).
- [04 · Queries and aggregations](../../modules/04-queries-and-aggregations/overview.en.md); [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md).

## Sources

- [windowFunnel](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions#windowfunnel)
- [retention](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions#retention)
- [sequenceMatch](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions#sequencematch)
- [uniq](https://clickhouse.com/docs/sql-reference/aggregate-functions/reference/uniq)
- [Window functions](https://clickhouse.com/docs/sql-reference/window-functions)
