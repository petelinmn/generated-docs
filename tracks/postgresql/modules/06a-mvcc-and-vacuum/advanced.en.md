---
title: "MVCC and VACUUM: advanced"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# MVCC and VACUUM: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A long transaction holds the garbage

`VACUUM` cannot remove a version that someone's snapshot can still see. The first session:

```sql
BEGIN ISOLATION LEVEL REPEATABLE READ;
SELECT sum(qty) FROM stock;   -- 200000
SELECT pg_sleep(8);
SELECT sum(qty) FROM stock;   -- still 200000
COMMIT;
```

The second session during the pause:

```sql
UPDATE stock SET qty = qty + 1 WHERE id <= 10000;
SELECT sum(qty) FROM stock;   -- 210000
VACUUM (VERBOSE) stock;
```

```text
tuples: 0 removed, 109040 remain, 10000 are dead but not yet removable
```

The first session sees the old sum, so 10000 old versions cannot be removed. The cleanup horizon is shared by the database: a transaction that never read this table gets in the way too.

| What holds the horizon | Where to look |
|---|---|
| long and `idle in transaction` | `pg_stat_activity.backend_xmin`, `xact_start` |
| replication slots | `pg_replication_slots.xmin`, `catalog_xmin` |
| prepared transactions | `pg_prepared_xacts` |
| `hot_standby_feedback` on a replica | `pg_stat_replication.backend_xmin` |

The protection is `idle_in_transaction_session_timeout` (default 0, off).

## When autovacuum fires

A table is vacuumed when dead rows exceed `autovacuum_vacuum_threshold + autovacuum_vacuum_scale_factor × reltuples`, by default 50 + 20 %. For a 100 million row table that is 20 million dead versions. Large tables get their own threshold:

```sql
ALTER TABLE stock SET (autovacuum_vacuum_scale_factor = 0.01,
                       autovacuum_vacuum_threshold = 1000);
```

| Setting | Default in 17 |
|---|---|
| `autovacuum_naptime` | 60 s |
| `autovacuum_max_workers` | 3 |
| `autovacuum_vacuum_cost_delay` | 2 ms |
| `vacuum_cost_limit` | 200 |
| `autovacuum_analyze_scale_factor` | 0.1 |
| `autovacuum_vacuum_insert_threshold` / `_scale_factor` | 1000 / 0.2 |

If autovacuum falls behind, raise `vacuum_cost_limit` or lower the delay: the limit is shared among running workers.

## HOT updates

HOT (heap-only tuple) is a new version on the same page without new index entries. Conditions: no indexed column changed (except summarizing indexes such as BRIN) and the page has room.

```sql
CREATE TABLE hot (id int PRIMARY KEY, qty int, tag text)
  WITH (fillfactor = 80, autovacuum_enabled = false);
CREATE INDEX ON hot (tag);
INSERT INTO hot SELECT g, 0, 't' FROM generate_series(1,1000) g;
UPDATE hot SET qty = 1 WHERE id <= 20;
UPDATE hot SET tag = 'u' WHERE id BETWEEN 500 AND 519;
SELECT pg_sleep(1.5);
SELECT n_tup_upd, n_tup_hot_upd FROM pg_stat_user_tables WHERE relname = 'hot';
```

```text
 n_tup_upd | n_tup_hot_upd
-----------+---------------
        40 |            20
```

Updates of `qty` were HOT, updates of the indexed `tag` were not. `fillfactor` leaves spare room on a page.

## The visibility map and index-only scans

`VACUUM` marks pages where all versions are visible to everyone. Then an index need not look into the table:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM stock WHERE id < 1000;
```

```text
 Index Only Scan using stock_pkey on stock (actual rows=999 loops=1)
   Index Cond: (id < 1000)
   Heap Fetches: 0
```

After `UPDATE stock SET qty=qty WHERE id < 1000` the same plan shows `Heap Fetches: 1990`: the pages are no longer "all visible". The plan was obtained with `enable_seqscan` and `enable_bitmapscan` off.

## Best practices

- Watch `n_dead_tup`, transaction age and `age(datfrozenxid)`.
- Keep transactions short.
- Tune thresholds for large and hot tables, not globally.
- Replace mass deletes with [partitioning](../10-partitioning/overview.en.md) and dropping a partition.

## Common mistakes

- ❌ Raising `autovacuum_max_workers` without raising the cost limit.
- ❌ Blaming autovacuum when a forgotten `BEGIN` holds it.
- ❌ Indexing a frequently changing column without need.

## Comparison with other tracks

In [Oracle](../../../oracle/overview.en.md) old versions live in undo, in SQL Server in the version store in `tempdb` (or in the database itself with ADR): the table does not bloat, but those stores have limits of their own.

## Related materials

- [Replication](../11-replication/overview.en.md)

## Sources

- [Autovacuum settings](https://www.postgresql.org/docs/17/runtime-config-autovacuum.html)
- [HOT](https://www.postgresql.org/docs/17/storage-hot.html)
- [Visibility map](https://www.postgresql.org/docs/17/storage-vm.html)
