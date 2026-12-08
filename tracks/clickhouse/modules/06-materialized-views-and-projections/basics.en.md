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
updated: 2026-12-08
---

# Materialized views and projections: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MergeTree](../03-mergetree-and-primary-key/basics.en.md), [aggregations](../04-queries-and-aggregations/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [MergeTree and the primary key](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: CREATE VIEW](https://clickhouse.com/docs/sql-reference/statements/create/view)
