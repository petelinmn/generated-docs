---
title: "Changing data and MergeTree engines: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Changing data and MergeTree engines: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A mutation takes a number from the same sequence as insert blocks and applies only to parts with smaller numbers: data inserted later is untouched. Each such part is rewritten into a new one; unchanged columns are usually hard-linked rather than copied.

The mutations of a table apply strictly in order, so one poisonous mutation holds up all the later ones.

`DELETE FROM` is a mutation too, but a cheap one: it writes only the service column `_row_exists`.

```sql
CREATE TABLE t (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO t SELECT number FROM numbers(100000);
DELETE FROM t WHERE id < 10;

SELECT command FROM system.mutations
WHERE database = currentDatabase() AND table = 't';

SELECT count() AS with_deleted FROM t SETTINGS apply_deleted_mask = 0;
```

```text
┌─command────────────────────────────────┐
│ (UPDATE _row_exists = 0 WHERE id < 10) │
└────────────────────────────────────────┘
┌─with_deleted─┐
│       100000 │
└──────────────┘
```

The combining logic (`Replacing`, `Collapsing`, `Summing` and others) runs only when parts of **one partition** merge. Besides, with `optimize_on_insert = 1` it is already applied to the block being inserted:

```sql
CREATE TABLE r (id UInt8, v UInt8) ENGINE = ReplacingMergeTree ORDER BY id;
INSERT INTO r VALUES (1, 1), (1, 2), (1, 3);
SELECT * FROM r;
```

```text
┌─id─┬─v─┐
│  1 │ 3 │
└────┴───┘
```

Without a version column the row inserted last wins.

## Reference

### Commands

| Command | Meaning |
|---|---|
| `ALTER TABLE t UPDATE col = expr WHERE …` | a mutation |
| `ALTER TABLE t DELETE WHERE …` | a mutation with physical removal |
| `… IN PARTITION p` | limit a mutation to a partition |
| `DELETE FROM t WHERE …` | lightweight delete |
| `UPDATE t SET … WHERE …` | patch parts (beta) |
| `ALTER TABLE t APPLY DELETED MASK` | physically remove marked rows |
| `ALTER TABLE t APPLY PATCHES` | fold patches into parts |
| `KILL MUTATION WHERE …` | cancel an unfinished mutation |
| `OPTIMIZE TABLE t FINAL` | force a merge |
| `TRUNCATE TABLE t` | empty the table |

### Engines

| Engine | What it does on merge |
|---|---|
| `MergeTree` | only combines parts |
| `ReplacingMergeTree([ver[, is_deleted]])` | keeps the latest version of a key |
| `SummingMergeTree([columns])` | adds numeric columns |
| `AggregatingMergeTree` | merges aggregate states |
| `CoalescingMergeTree` | the latest non-`NULL` value of every column |
| `CollapsingMergeTree(sign)` | removes `1` and `-1` pairs |
| `VersionedCollapsingMergeTree(sign, ver)` | the same for any insert order |
| `GraphiteMergeTree` | thins out Graphite metrics |

### Settings

| Setting | Default | Meaning |
|---|---|---|
| `mutations_sync` | 0 | wait for a mutation: 1 here, 2 on replicas |
| `alter_update_mode` | `heavy` | how `ALTER … UPDATE` runs |
| `lightweight_delete_mode` | `alter_update` | how `DELETE FROM` runs |
| `lightweight_deletes_sync` | 2 | wait for `DELETE FROM` |
| `apply_deleted_mask` | 1 | hide marked rows |
| `enable_lightweight_update` | 1 | allow `UPDATE` |
| `final` | 0 | add `FINAL` to all tables of a query |
| `do_not_merge_across_partitions_select_final` | 0 | `FINAL` per partition |
| `optimize_on_insert` | 1 | combine already on insert |

## Gotchas

### A key in two partitions is not merged

```sql
CREATE TABLE p (id UInt8, day Date, ver UInt8)
ENGINE = ReplacingMergeTree(ver) PARTITION BY toYYYYMM(day) ORDER BY id;
INSERT INTO p VALUES (1, '2026-10-01', 1);
INSERT INTO p VALUES (1, '2026-11-01', 2);
OPTIMIZE TABLE p FINAL;

SELECT count() AS plain FROM p;
SELECT count() AS final FROM p FINAL;
SELECT count() AS per_partition FROM p FINAL
SETTINGS do_not_merge_across_partitions_select_final = 1;
```

```text
┌─plain─┐
│     2 │
└───────┘
┌─final─┐
│     1 │
└───────┘
┌─per_partition─┐
│             2 │
└───────────────┘
```

`OPTIMIZE FINAL` did not help: merges never cross partitions. `FINAL` in a query does combine across them, and the speedup setting turns that off: enable it only if a key always stays in one partition.

### Key columns cannot be changed

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_key (id UInt8, v UInt8) ENGINE = MergeTree ORDER BY id")
try:
    client.command("ALTER TABLE demo_key UPDATE id = 2 WHERE v = 0")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
CANNOT_UPDATE_COLUMN
```

To "change" a key, insert a new row and delete the old one.

### The version decides, not the insert order

```sql
CREATE TABLE late (id UInt8, name String, ver UInt8)
ENGINE = ReplacingMergeTree(ver) ORDER BY id;
INSERT INTO late VALUES (1, 'new', 2);
INSERT INTO late VALUES (1, 'old', 1);
SELECT name FROM late FINAL;
```

```text
┌─name─┐
│ new  │
└──────┘
```

This protects against late messages. But if versions are equal or come from the clocks of different machines, the result stops being meaningful.

### A value filter and FINAL

```sql
SELECT count() AS without_final FROM late WHERE name = 'old';
SELECT count() AS with_final FROM late FINAL WHERE name = 'old';
```

```text
┌─without_final─┐
│             1 │
└───────────────┘
┌─with_final─┐
│          0 │
└────────────┘
```

Without `FINAL` the filter finds outdated versions. With `FINAL` the condition is checked after combining. For the same reason, in an `argMax` query a filter on mutable fields goes into `HAVING`, not `WHERE`.

## Trade-offs and alternatives

- Combining engines give cheap writes and reads that are costly or not correct at once.
- Mutations give clean data and fast reads at the price of rewriting.
- `Collapsing` aggregates without `FINAL` but requires knowing the previous state.
- If data changes row by row often and needs transactions, that is a job for an OLTP database.

## Interview questions

**1. Why is `UPDATE` in ClickHouse unlike PostgreSQL?**

<details><summary>Answer</summary>

Parts are immutable and columnar: a change needs parts rewritten or new data added and combined later.

</details>

**2. What is a mutation?**

<details><summary>Answer</summary>

A background `ALTER TABLE UPDATE/DELETE` operation rewriting the affected parts; its state is in `system.mutations`.

</details>

**3. How does `DELETE FROM` differ from `ALTER TABLE DELETE`?**

<details><summary>Answer</summary>

The first only marks rows and hides them at once; the second rewrites parts without them.

</details>

**4. Does `ReplacingMergeTree` guarantee uniqueness?**

<details><summary>Answer</summary>

No: deduplication happens during merges at an undefined time and only within a partition.

</details>

**5. How do you get the current rows right now?**

<details><summary>Answer</summary>

`FINAL` or `GROUP BY` the key with `argMax(…, version)`.

</details>

**6. When is `CollapsingMergeTree` better than `ReplacingMergeTree`?**

<details><summary>Answer</summary>

When fast sums over the current state are needed without `FINAL` and the writer knows the old row.

</details>

**7. What do you do with a stuck mutation?**

<details><summary>Answer</summary>

Read `latest_fail_reason`, fix the cause or run `KILL MUTATION`.

</details>

**8. How do you delete user data on a legal request?**

<details><summary>Answer</summary>

`ALTER TABLE DELETE` (or `DELETE FROM` followed by `APPLY DELETED MASK`) with a completion check; do not forget view targets and backups.

</details>

**9. What is the `is_deleted` column for?**

<details><summary>Answer</summary>

To pass a deletion as an insert: `FINAL` hides a key whose latest version is marked deleted.

</details>

**10. What is a patch part?**

<details><summary>Answer</summary>

A small part with new values of the changed columns and row addresses; applied on read and later merged into the data.

</details>

## Cheat sheet

| I want | How |
|---|---|
| Replace a row | insert a new version into `ReplacingMergeTree` |
| Current state | `FINAL` or `argMax` |
| Delete a few rows | `DELETE FROM` |
| Delete physically | `ALTER TABLE … DELETE` |
| Delete a period | `DROP PARTITION` |
| Fix many rows at once | one mutation |
| Wait for it | `SETTINGS mutations_sync = 2` |
| Cancel | `KILL MUTATION` |

## Related materials

- [Reliable delivery in Kafka](../../../kafka/modules/05-delivery-semantics/expert.en.md): where duplicates come from
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Lightweight DELETE](https://clickhouse.com/docs/sql-reference/statements/delete)
- [ClickHouse: Lightweight UPDATE](https://clickhouse.com/docs/sql-reference/statements/update)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
- [ClickHouse: CollapsingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/collapsingmergetree)
- [ClickHouse: CoalescingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/coalescingmergetree)
