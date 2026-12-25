---
title: "Materialized views and projections: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Materialized views and projections: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MergeTree](../03-mergetree-and-primary-key/basics.en.md), [aggregations](../04-queries-and-aggregations/basics.en.md) · **Time:** ~1 h

## What this module is about

The reports from [module 04](../04-queries-and-aggregations/basics.en.md) read all rows of a table and [module 03](../03-mergetree-and-primary-key/basics.en.md) showed that lookup is fast only by the start of the key. The module explains two ways to make a frequent query fast in advance. By the end of the module the reader can:

- create a materialized view with a target table and read it with aggregation;
- store intermediate aggregate states (`AggregateFunction`);
- add a projection with another order and check that it works.

## The model: work at insert instead of work at query

A **materialized view** in ClickHouse is not a snapshot but an **insert trigger**: for every block inserted into the source the query runs over that block and the result is appended to the **target table**. The analogy is a till that raises the daily total at the end of every sale instead of recounting all receipts in the evening. A **projection** is a hidden copy of a part of the table with another order or aggregates inside the same table: the optimizer chooses it itself if a query fits. An ordinary view `CREATE VIEW` stores nothing: it is a saved query.

```mermaid
flowchart LR
  I["INSERT block"] --> S["source table events"]
  S --> V["materialized view query over the block"]
  V --> T["target table daily_users"]
  S --> P["projection by_user (other order)"]
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

## An insert trigger

An incremental materialized view consists of a query and a target table (`TO`). Every time a block is inserted into the source, the query runs **over that block** and the result is appended to the target.

```sql
CREATE TABLE orders (day Date, city String, total UInt32)
ENGINE = MergeTree ORDER BY (city, day);

INSERT INTO orders VALUES ('2026-12-01', 'Oslo', 100);

CREATE TABLE revenue (city String, day Date, total UInt64)
ENGINE = SummingMergeTree ORDER BY (city, day);

CREATE MATERIALIZED VIEW revenue_mv TO revenue AS
SELECT city, day, sum(total) AS total
FROM orders
GROUP BY city, day;

INSERT INTO orders VALUES ('2026-12-01', 'Oslo', 10), ('2026-12-01', 'Oslo', 15);
INSERT INTO orders VALUES ('2026-12-01', 'Oslo', 5);

SELECT * FROM revenue ORDER BY total;
```

```text
┌─city─┬────────day─┬─total─┐
│ Oslo │ 2026-12-01 │     5 │
│ Oslo │ 2026-12-01 │    25 │
└──────┴────────────┴───────┘
```

There are two things to notice. Rows inserted **before** the view was created (100) did not reach the target. And the target has two rows for one key: `SummingMergeTree` adds them only on merge. So the target must be read with aggregation:

```sql
SELECT city, day, sum(total) AS total
FROM revenue
GROUP BY city, day
ORDER BY city;
```

```text
┌─city─┬────────day─┬─total─┐
│ Oslo │ 2026-12-01 │    30 │
└──────┴────────────┴───────┘
```

## Columns are matched by name

Unlike `INSERT SELECT`, a view places the result into target columns **by name**. If a result name is missing in the target, ClickHouse 26.8 refuses to create the view.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_src (k UInt8, v UInt32) ENGINE = MergeTree ORDER BY k")
client.command("CREATE OR REPLACE TABLE demo_dst (k UInt8, total UInt64) ENGINE = MergeTree ORDER BY k")
client.command("DROP VIEW IF EXISTS demo_bad_mv")
try:
    client.command("CREATE MATERIALIZED VIEW demo_bad_mv TO demo_dst AS "
                   "SELECT k, sum(v) AS s FROM demo_src GROUP BY k")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
THERE_IS_NO_COLUMN
```

## A plain view is another thing

`CREATE VIEW` (without `MATERIALIZED`) stores nothing: it is a saved query executed on every access.

```sql
CREATE VIEW big_orders AS SELECT * FROM orders WHERE total >= 15;
SELECT count() AS rows, sum(total) AS total FROM big_orders;
```

```text
┌─rows─┬─total─┐
│    2 │   115 │
└──────┴───────┘
```

## Beginner mistakes

- Expecting the view to process existing rows by itself.
- Reading `SummingMergeTree` without `sum` and `GROUP BY`.
- Leaving a dimension out of the target `ORDER BY`: a merge will collapse different groups.
- Creating a view without `TO` and then looking for where the data is.

## A scenario: two ways to speed up a report

One million page views are inserted into the table `events`. The materialized view accumulates daily statistics (`uniqState`, `count`) in the table `daily_users` and the projection `by_user` stores a copy of the table in another order for lookup by `user_id`. The number of rows read is compared through `system.query_log`.

```sql
CREATE TABLE events (ts DateTime, page LowCardinality(String), user_id UInt32) ENGINE = MergeTree ORDER BY (page, ts);

CREATE TABLE daily_users (day Date, page LowCardinality(String), users AggregateFunction(uniq, UInt32), views SimpleAggregateFunction(sum, UInt64))
ENGINE = AggregatingMergeTree ORDER BY (page, day);

CREATE MATERIALIZED VIEW daily_users_mv TO daily_users AS
SELECT toDate(ts) AS day, page, uniqState(user_id) AS users, count() AS views
FROM events
GROUP BY day, page;

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00') + number % 259200, ['/home', '/price', '/docs', '/blog'][1 + number % 4], cityHash64(number) % 50000
FROM numbers(1000000);

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4;

SELECT toDate(ts) AS day, page, uniq(user_id) AS users, count() AS views
FROM events
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_source';

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_view';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('from_source', 'from_view')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;

SELECT count() AS rows_in_view_table FROM daily_users;

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'no_projection';

ALTER TABLE events ADD PROJECTION by_user (SELECT * ORDER BY user_id);

ALTER TABLE events MATERIALIZE PROJECTION by_user SETTINGS mutations_sync = 2;

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'with_projection';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('no_projection', 'with_projection')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
```

```text
CREATE TABLE events (ts DateTime, page LowCardinality(String), user_id UInt32) ENGINE = MergeTree ORDER BY (page, ts);

CREATE TABLE daily_users (day Date, page LowCardinality(String), users AggregateFunction(uniq, UInt32), views SimpleAggregateFunction(sum, UInt64))
ENGINE = AggregatingMergeTree ORDER BY (page, day);

CREATE MATERIALIZED VIEW daily_users_mv TO daily_users AS
SELECT toDate(ts) AS day, page, uniqState(user_id) AS users, count() AS views
FROM events
GROUP BY day, page;

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00') + number % 259200, ['/home', '/price', '/docs', '/blog'][1 + number % 4], cityHash64(number) % 50000
FROM numbers(1000000);

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4;
   ┌────────day─┬─page───┬─users─┬─views─┐
1. │ 2026-12-01 │ /blog  │ 41212 │ 86400 │
2. │ 2026-12-01 │ /docs  │ 40989 │ 86400 │
3. │ 2026-12-01 │ /home  │ 41115 │ 86400 │
4. │ 2026-12-01 │ /price │ 41087 │ 86400 │
   └────────────┴────────┴───────┴───────┘

SELECT toDate(ts) AS day, page, uniq(user_id) AS users, count() AS views
FROM events
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_source';
   ┌────────day─┬─page───┬─users─┬─views─┐
1. │ 2026-12-01 │ /blog  │ 41212 │ 86400 │
2. │ 2026-12-01 │ /docs  │ 40989 │ 86400 │
3. │ 2026-12-01 │ /home  │ 41115 │ 86400 │
4. │ 2026-12-01 │ /price │ 41087 │ 86400 │
   └────────────┴────────┴───────┴───────┘

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_view';
   ┌────────day─┬─page───┬─users─┬─views─┐
1. │ 2026-12-01 │ /blog  │ 41212 │ 86400 │
2. │ 2026-12-01 │ /docs  │ 40989 │ 86400 │
3. │ 2026-12-01 │ /home  │ 41115 │ 86400 │
4. │ 2026-12-01 │ /price │ 41087 │ 86400 │
   └────────────┴────────┴───────┴───────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('from_source', 'from_view')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
   ┌─query───────┬─read_rows─┐
1. │ from_source │   1000000 │
2. │ from_view   │        12 │
   └─────────────┴───────────┘

SELECT count() AS rows_in_view_table FROM daily_users;
   ┌─rows_in_view_table─┐
1. │                 12 │
   └────────────────────┘

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'no_projection';
   ┌─user_42_events─┐
1. │             17 │
   └────────────────┘

ALTER TABLE events ADD PROJECTION by_user (SELECT * ORDER BY user_id);

ALTER TABLE events MATERIALIZE PROJECTION by_user SETTINGS mutations_sync = 2;

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'with_projection';
   ┌─user_42_events─┐
1. │             17 │
   └────────────────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('no_projection', 'with_projection')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
   ┌─query───────────┬─read_rows─┐
1. │ no_projection   │   1000000 │
2. │ with_projection │      8192 │
   └─────────────────┴───────────┘
```

### Walkthrough

- The view was created before the insert so inserting a million rows filled `daily_users`: it has just 12 rows (3 days times 4 pages). The state storage `AggregateFunction(uniq, UInt32)` keeps not a number but an intermediate state that `uniqMerge` finishes.
- The query to the source and the query to the view returned the same numbers but the first read 1,000,000 rows and the second 12. The calculation is done once at insert and not in every report.
- Without a projection the lookup `user_id = 42` in a table with the key `(page, ts)` read the whole million rows (17 matches). After `ADD PROJECTION` and `MATERIALIZE PROJECTION` the same query reads 8192 rows: one granule of the projection sorted by `user_id`.
- The price of both ways is disk space and work at insert: the view and the projection are recomputed for every inserted block.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| daily and hourly totals from a stream | a materialized view into `SummingMergeTree`/`AggregatingMergeTree` | recomputing raw data |
| lookup by a column outside the key | a projection with another `ORDER BY` | a second key is impossible: a projection or a skipping index is made |
| data that is often recomputed in full | an ordinary view or a query | a materialized one: it cannot be recomputed |
| totals of existing data | a manual `INSERT … SELECT` fill | waiting for the view to “catch up” |
| a rare query | raw data directly | a materialized view: extra work at every insert |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) a materialized view is a snapshot refreshed by `REFRESH`; in ClickHouse an incremental view updates itself on every insert but processes only new blocks and does not recompute everything. A projection takes the place of an ordinary PostgreSQL index: it is a copy of data and not a separate structure of pointers. For complex stream processing [Kafka](../../../kafka/overview.en.md) and stream computations outside the database are used alongside.

## Try it yourself

1. Will rows inserted before the view was created reach the target table?
2. Why is a `SummingMergeTree` target table read with `sum` and `GROUP BY`?
3. How does a projection differ from a materialized view?

<details>
<summary>Answers</summary>

1. No: the view works only on new inserts, earlier data is filled manually (section “An insert trigger”).
2. A merge adds rows with one key not at once so before the merge the table may have several rows per key (section “An insert trigger”).
3. A projection is stored inside the table and chosen by the optimizer automatically; a view writes to a separate table that is queried explicitly (scenario).

</details>

## Summary

- An incremental materialized view is a trigger on the insert of a block.
- The result columns are matched with the target table by name.
- Aggregate states are stored as `AggregateFunction` and finished with `-Merge` functions.
- A projection is a copy of data with another order chosen by the optimizer.
- Both ways reduce the number of rows read at the cost of space and work at insert.

**Next:** how to join tables and keep reference data is in [module 07](../07-joins-and-dictionaries/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [MergeTree and the primary key](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: CREATE VIEW](https://clickhouse.com/docs/sql-reference/statements/create/view)
