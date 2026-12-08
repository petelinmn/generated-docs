---
title: "Materialized views and projections: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Materialized views and projections: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Aggregate states

Sums can be added, averages and distinct counts cannot. For those the target stores **states**: written with `…State` functions, read with `…Merge`. For simple functions (`sum`, `max`) there is `SimpleAggregateFunction`, which stores the value itself.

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

INSERT INTO hits
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number * 10,
       ['shop', 'blog'][number % 2 + 1],
       number % 500
FROM numbers(20000);

SELECT site, sum(views) AS views, uniqMerge(users) AS users
FROM daily
GROUP BY site
ORDER BY site;
```

```text
┌─site─┬─views─┬─users─┐
│ blog │ 10000 │   250 │
│ shop │ 10000 │   250 │
└──────┴───────┴───────┘
```

The result matches the computation over the raw rows while far less is read:

```sql
SELECT site, count() AS views, uniq(user_id) AS users
FROM hits
GROUP BY site
ORDER BY site;

SELECT table, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND active AND table IN ('hits', 'daily')
GROUP BY table
ORDER BY table;
```

```text
┌─site─┬─views─┬─users─┐
│ blog │ 10000 │   250 │
│ shop │ 10000 │   250 │
└──────┴───────┴───────┘
┌─table─┬──rows─┐
│ daily │     6 │
│ hits  │ 20000 │
└───────┴───────┘
```

## Backfilling history

A reliable order: pick a cutoff in the future, create the view with `WHERE ts >= cutoff`, wait for it and load the older data with `INSERT INTO target SELECT … WHERE ts < cutoff`. No row is then counted twice or lost.

```sql
CREATE TABLE log (ts DateTime('UTC'), v UInt32) ENGINE = MergeTree ORDER BY ts;
INSERT INTO log VALUES ('2026-12-01 10:00:00', 1), ('2026-12-02 10:00:00', 2);

CREATE TABLE log_total (day Date, total UInt64) ENGINE = SummingMergeTree ORDER BY day;

CREATE MATERIALIZED VIEW log_mv TO log_total AS
SELECT toDate(ts) AS day, sum(v) AS total
FROM log
WHERE ts >= '2026-12-08 00:00:00'
GROUP BY day;

INSERT INTO log VALUES ('2026-12-08 09:00:00', 10);

INSERT INTO log_total
SELECT toDate(ts) AS day, sum(v) AS total
FROM log
WHERE ts < '2026-12-08 00:00:00'
GROUP BY day;

SELECT day, sum(total) AS total FROM log_total GROUP BY day ORDER BY day;
```

```text
┌────────day─┬─total─┐
│ 2026-12-01 │     1 │
│ 2026-12-02 │     2 │
│ 2026-12-08 │    10 │
└────────────┴───────┘
```

The `POPULATE` modifier processes old rows at creation, but the documentation advises against it: rows inserted meanwhile can be lost.

## Refreshable views

`REFRESH EVERY …` or `AFTER …` runs the whole query on a schedule and replaces the result. It suits joins and complex computations where freshness of minutes or hours is enough. With `APPEND` the result is added instead of replacing the previous one.

```sql
CREATE TABLE items (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO items VALUES (1), (2);

CREATE MATERIALIZED VIEW item_count
REFRESH EVERY 1 HOUR
ENGINE = MergeTree ORDER BY c
AS SELECT count() AS c FROM items;

SYSTEM WAIT VIEW item_count;
SELECT c AS after_creation FROM item_count;

INSERT INTO items VALUES (3);
SELECT c AS before_refresh FROM item_count;

SYSTEM REFRESH VIEW item_count;
SYSTEM WAIT VIEW item_count;
SELECT c AS after_refresh FROM item_count;
```

```text
┌─after_creation─┐
│              2 │
└────────────────┘
┌─before_refresh─┐
│              2 │
└────────────────┘
┌─after_refresh─┐
│             3 │
└───────────────┘
```

Refresh status and errors are in `system.view_refreshes`.

## Projections

A projection is stored inside the table parts and maintained automatically. There are two kinds: with a different `ORDER BY` (speeds up filters) and with `GROUP BY` (stores a pre-aggregate). The query is written against the table itself.

```sql
CREATE TABLE visits (id UInt32, city LowCardinality(String), ms UInt32)
ENGINE = MergeTree ORDER BY id;

INSERT INTO visits
SELECT number, ['a', 'b', 'c', 'd'][number % 4 + 1], number FROM numbers(1000000);

ALTER TABLE visits ADD PROJECTION by_ms (SELECT * ORDER BY ms);
ALTER TABLE visits MATERIALIZE PROJECTION by_ms SETTINGS mutations_sync = 2;

SELECT * FROM (EXPLAIN indexes = 1 SELECT id FROM visits WHERE ms = 500000)
FORMAT TSVRaw;
```

```text
Output: id

ReadFromMergeTree (by_ms)
   Read type: Default
   Parts: 1 | Granules: 1
   Output: ms, id
   Prewhere filter
   Prewhere filter column:  ms = 500000
   Indexes:
     PrimaryKey
       Keys:
         ms
       Condition: (ms in [500000, 500000])
       Parts: 1/1
       Granules: 1/122
       Search Algorithm: binary search
     Ranges: 1
```

`ADD PROJECTION` applies to new parts; existing ones need `MATERIALIZE PROJECTION`. An aggregating projection:

```sql
ALTER TABLE visits ADD PROJECTION by_city (SELECT city, sum(ms) GROUP BY city);
ALTER TABLE visits MATERIALIZE PROJECTION by_city SETTINGS mutations_sync = 2;

SELECT name, sum(rows) AS rows
FROM system.projection_parts
WHERE database = currentDatabase() AND table = 'visits' AND active
GROUP BY name
ORDER BY name;
```

```text
┌─name────┬────rows─┐
│ by_city │       4 │
│ by_ms   │ 1000000 │
└─────────┴─────────┘
```

A fully re-sorted projection nearly doubles the table size; the aggregating one here is four rows.

## Best practices

- Always use `TO` with an explicit target table.
- The target `ORDER BY` is exactly the grouping dimensions.
- Read the target with aggregation.
- Backfill with an explicit cutoff.
- Check with `EXPLAIN` that the projection is actually used.

## Common mistakes

- Computing uniques in the target by summing finished numbers.
- Expecting a delete in the source to fix the aggregate.
- Forgetting `MATERIALIZE PROJECTION` and seeing no effect.
- Carrying the `REFRESH MATERIALIZED VIEW` habit over to incremental views.

## Comparison with other tracks

| | Incremental view | Refreshable view | Projection | PostgreSQL matview |
|---|---|---|---|---|
| Computed | on insert | on a schedule | on insert and merge | on `REFRESH` |
| Sees | the new block | the whole table | its part | the whole table |
| Queried through | the target | the view | the source table | the view |

## Related materials

- Next: [expert theory](expert.en.md)
- [Views in PostgreSQL](../../../postgresql/modules/07-views-functions/advanced.en.md)

## Sources

- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: Refreshable materialized views](https://clickhouse.com/docs/materialized-view/refreshable-materialized-view)
- [ClickHouse: AggregatingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/aggregatingmergetree)
- [ClickHouse: Backfilling data](https://clickhouse.com/docs/data-modeling/backfilling)
- [ClickHouse: Projections](https://clickhouse.com/docs/data-modeling/projections)
