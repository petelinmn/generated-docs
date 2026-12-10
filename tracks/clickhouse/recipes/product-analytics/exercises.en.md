---
title: "Exercises: product analytics"
lang: en
track: clickhouse
kind: recipe
doc: exercises
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics]
status: draft
updated: 2026-12-10
---

# Exercises: product analytics

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run in `clickhouse-client` against the server from the [track overview](../../overview.en.md), in a separate database. Hints and solutions are under spoilers.

Starter code — the table and two weeks of events from the [basics](basics.en.md#data):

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

## 1. Revenue per platform

For each platform, print the number of users, the number of paying users and the revenue.

<details><summary>Hint</summary>

`uniqExact`, `uniqExactIf` and `sum` with `GROUP BY platform`. See [conversion and revenue](basics.en.md#conversion-and-revenue).

</details>

<details><summary>Solution</summary>

```sql
SELECT
    platform,
    uniqExact(user_id) AS users,
    uniqExactIf(user_id, event = 'purchase') AS payers,
    sum(revenue) AS revenue
FROM events
GROUP BY platform
ORDER BY revenue DESC;
```

```text
┌─platform─┬─users─┬─payers─┬─revenue─┐
│ web      │   333 │    165 │    8163 │
│ ios      │   334 │    157 │    7587 │
│ android  │   333 │    155 │    7090 │
└──────────┴───────┴────────┴─────────┘
```

</details>

## 2. WAU per week

Count the active users for each week (weeks start on Monday).

<details><summary>Hint</summary>

`toMonday(ts)` and `uniqExact`. Do not add up DAU — see [the pitfall](expert.en.md#1-the-sum-of-dau-is-not-wau).

</details>

<details><summary>Solution</summary>

```sql
SELECT toMonday(ts) AS week, uniqExact(user_id) AS wau
FROM events
GROUP BY week
ORDER BY week;
```

```text
┌───────week─┬──wau─┐
│ 2026-11-23 │ 1000 │
│ 2026-11-30 │  881 │
└────────────┴──────┘
```

</details>

## 3. Conversion between funnel steps

For the "view → cart → checkout → purchase" funnel with a one-hour window, print how many users reached each step and what percentage of the previous step that is.

<details><summary>Hint</summary>

`windowFunnel` per user, then `countIf(level >= N)` for each step. See [the funnel](basics.en.md#funnel).

</details>

<details><summary>Solution</summary>

```sql
SELECT
    countIf(level >= 1) AS viewed,
    countIf(level >= 2) AS carted,
    countIf(level >= 3) AS checked_out,
    countIf(level >= 4) AS purchased,
    round(100 * carted / viewed, 1) AS cart_pct,
    round(100 * checked_out / carted, 1) AS checkout_pct,
    round(100 * purchased / checked_out, 1) AS purchase_pct
FROM
(
    SELECT user_id,
           windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'checkout', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
);
```

```text
┌─viewed─┬─carted─┬─checked_out─┬─purchased─┬─cart_pct─┬─checkout_pct─┬─purchase_pct─┐
│   1000 │    869 │         682 │       477 │     86.9 │         78.5 │         69.9 │
└────────┴────────┴─────────────┴───────────┴──────────┴──────────────┴──────────────┘
```

</details>

## 4. Day-3 retention

For the cohort that signed up on November 25, compute the share of users active three days after signing up.

<details><summary>Hint</summary>

`retention`, where the first condition is a signup **on that day**. See [retention](basics.en.md#retention) and [the cohort pitfall](expert.en.md#2-the-first-retention-condition-defines-the-cohort).

</details>

<details><summary>Solution</summary>

```sql
SELECT sum(r[1]) AS cohort, sum(r[2]) AS day_3, round(100 * day_3 / cohort, 1) AS day_3_pct
FROM
(
    SELECT user_id,
           retention(event = 'signup' AND toDate(ts) = '2026-11-25', toDate(ts) = '2026-11-28') AS r
    FROM events
    GROUP BY user_id
);
```

```text
┌─cohort─┬─day_3─┬─day_3_pct─┐
│    143 │    66 │      46.2 │
└────────┴───────┴───────────┘
```

The answer matches the November 25 cohort row in the [retention table](advanced.en.md#retention-cohorts).

</details>

## 5. Abandoned carts

How many users added an item to the cart at least once but never bought anything? And how many of them did it three or more times?

<details><summary>Hint</summary>

Group by user and compute `countIf` for each event; put the condition in `HAVING` or in an outer query.

</details>

<details><summary>Solution</summary>

```sql
SELECT count() AS abandoned, countIf(carts >= 3) AS abandoned_3_plus
FROM
(
    SELECT user_id, countIf(event = 'add_to_cart') AS carts, countIf(event = 'purchase') AS purchases
    FROM events
    GROUP BY user_id
    HAVING carts > 0 AND purchases = 0
);
```

```text
┌─abandoned─┬─abandoned_3_plus─┐
│       392 │               55 │
└───────────┴──────────────────┘
```

</details>
