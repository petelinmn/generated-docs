---
title: "Materialized views and projections: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Materialized views and projections: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An incremental view runs inside the insert pipeline: the block written to the source takes the place of the table in the view query, and the result goes to the target. Other tables in the query are read in full at that moment. There is no connection to the data already in the source, hence all the limitations.

Writing to the source and to the targets is not one transaction. If the view query fails, the client gets an error while the source may already hold the rows.

A projection is a nested set of parts inside each part of the table. The optimizer picks a projection if it contains the needed columns and requires less reading (`optimize_use_projections = 1` by default).

## Reference

### Syntax

| Construct | Meaning |
|---|---|
| `CREATE VIEW v AS …` | a saved query |
| `CREATE MATERIALIZED VIEW mv TO t AS …` | an insert trigger writing into `t` |
| `… ENGINE = … AS …` without `TO` | a hidden target is created |
| `POPULATE` | process existing rows at creation |
| `REFRESH EVERY / AFTER interval` | a refreshable view |
| `APPEND`, `DEPENDS ON` | appending and refresh order |
| `ALTER TABLE mv MODIFY QUERY …` | change the query |
| `ADD / MATERIALIZE / DROP PROJECTION` | manage projections |

### Settings

| Setting | Default | Meaning |
|---|---|---|
| `optimize_use_projections` | 1 | use projections |
| `materialized_views_ignore_errors` | 0 | do not fail the insert on a view error |
| `deduplicate_blocks_in_dependent_materialized_views` | 1 | deduplicate in targets too |
| `lightweight_mutation_projection_mode` | `throw` | what `DELETE` does with projections |
| `deduplicate_merge_projection_mode` | `throw` | projections on combining engines |

## Gotchas

### A join fires only for the left table

```sql
CREATE TABLE o (id UInt8, customer UInt8) ENGINE = MergeTree ORDER BY id;
CREATE TABLE c (customer UInt8, name String) ENGINE = MergeTree ORDER BY customer;
CREATE TABLE named (id UInt8, name String) ENGINE = MergeTree ORDER BY id;

CREATE MATERIALIZED VIEW named_mv TO named AS
SELECT o.id AS id, c.name AS name
FROM o LEFT JOIN c USING (customer);

INSERT INTO o VALUES (1, 7);
INSERT INTO c VALUES (7, 'Ann');
INSERT INTO o VALUES (2, 7);

SELECT id, name FROM named ORDER BY id;
```

```text
┌─id─┬─name─┐
│  1 │      │
│  2 │ Ann  │
└────┴──────┘
```

An insert into the reference table `c` triggers nothing, so the first row stays nameless for ever. Use refreshable views or dictionaries for such marts.

### Deleting in the source does not change the aggregate

```sql
CREATE TABLE sales (v UInt32) ENGINE = MergeTree ORDER BY v;
CREATE TABLE sales_total (k UInt8, total UInt64) ENGINE = SummingMergeTree ORDER BY k;
CREATE MATERIALIZED VIEW sales_mv TO sales_total AS
SELECT 1 AS k, sum(v) AS total FROM sales;

INSERT INTO sales VALUES (10), (20);
ALTER TABLE sales DELETE WHERE v = 20 SETTINGS mutations_sync = 2;

SELECT (SELECT sum(v) FROM sales) AS source,
       (SELECT sum(total) FROM sales_total) AS aggregate;
```

```text
┌─source─┬─aggregate─┐
│     10 │        30 │
└────────┴───────────┘
```

Corrections must be applied to the target too, for example by rebuilding a partition from the source.

### A view error does not undo the source insert

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP VIEW IF EXISTS demo_fail_mv")
client.command("CREATE OR REPLACE TABLE demo_in (x UInt8) ENGINE = MergeTree ORDER BY x")
client.command("CREATE OR REPLACE TABLE demo_out (y UInt8) ENGINE = MergeTree ORDER BY y")
client.command("CREATE MATERIALIZED VIEW demo_fail_mv TO demo_out AS "
               "SELECT x + throwIf(x = 2) AS y FROM demo_in")

for value in [1, 2]:
    try:
        client.command(f"INSERT INTO demo_in VALUES ({value})")
        print(value, "ok")
    except Exception:
        print(value, "error")

for table in ["demo_in", "demo_out"]:
    print(table, client.query(f"SELECT count() FROM {table}").result_rows[0][0])
```

```text
1 ok
2 error
demo_in 2
demo_out 1
```

The source and the target have diverged. Retrying the insert with deduplication allows finishing the job; test view queries against unexpected data.

### DELETE is forbidden with projections

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_proj (a UInt8, b UInt8) ENGINE = MergeTree "
               "ORDER BY a")
client.command("ALTER TABLE demo_proj ADD PROJECTION by_b (SELECT * ORDER BY b)")
try:
    client.command("DELETE FROM demo_proj WHERE a = 1")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
SUPPORT_IS_DISABLED
```

The `lightweight_mutation_projection_mode` table setting lets projections be dropped or rebuilt instead of failing.

## Trade-offs and alternatives

- A view gives full control over the target (engine, key, TTL), a projection transparency and consistency with the table.
- Every view and every projection adds insert work and storage.
- Incremental computation is fresh but limited to the new block; refreshable is complete but lags.
- A pre-aggregate keeps only the chosen dimensions: a new question needs the raw rows.

## Interview questions

**1. What is an incremental materialized view in ClickHouse?**

<details><summary>Answer</summary>

An insert trigger: a query over the new block writing the result into a target table.

</details>

**2. Does existing data get into it?**

<details><summary>Answer</summary>

No, unless `POPULATE` or a separate backfill is used.

</details>

**3. Why use `AggregatingMergeTree` for the target rather than `MergeTree`?**

<details><summary>Answer</summary>

It combines states with equal keys during merges, reducing the volume.

</details>

**4. What are `uniqState` and `uniqMerge` for?**

<details><summary>Answer</summary>

To keep a mergeable state: distinct counts of different blocks cannot be added as numbers.

</details>

**5. What happens if a source row is updated?**

<details><summary>Answer</summary>

The target does not change.

</details>

**6. How does a view with a `JOIN` behave?**

<details><summary>Answer</summary>

It fires only on inserts into the left table and reads the right one as it is at that moment.

</details>

**7. How does a projection differ from a view?**

<details><summary>Answer</summary>

A projection lives inside the table, is maintained and chosen automatically; a view writes into a separate table that is queried explicitly.

</details>

**8. When is a refreshable view needed?**

<details><summary>Answer</summary>

When the computation needs the whole table or joins and a lag of one interval is acceptable.

</details>

**9. How do you backfill safely?**

<details><summary>Answer</summary>

Split by time: the view takes rows after the cutoff, a separate `INSERT SELECT` those before it.

</details>

**10. How do you know a projection was used?**

<details><summary>Answer</summary>

`EXPLAIN` shows the read from the projection; `system.query_log` lists the used ones in the `projections` column.

</details>

## Cheat sheet

| I want | How |
|---|---|
| Pre-aggregate with uniques | `AggregatingMergeTree` + `uniqState` / `uniqMerge` |
| Sums only | `SummingMergeTree` |
| Scheduled computation | `REFRESH EVERY 1 HOUR` |
| Refresh now | `SYSTEM REFRESH VIEW v` |
| A different lookup order | `ADD PROJECTION p (SELECT * ORDER BY col)` |
| Apply to old parts | `MATERIALIZE PROJECTION p` |

## Related materials

- [Loading data](../05-inserting-data/expert.en.md): the path of a block on insert
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: CREATE VIEW](https://clickhouse.com/docs/sql-reference/statements/create/view)
- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: Refreshable materialized views](https://clickhouse.com/docs/materialized-view/refreshable-materialized-view)
- [ClickHouse: Projections](https://clickhouse.com/docs/data-modeling/projections)
- [ClickHouse: AggregatingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/aggregatingmergetree)
