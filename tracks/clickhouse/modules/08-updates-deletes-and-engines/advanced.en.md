---
title: "Changing data and MergeTree engines: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Changing data and MergeTree engines: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Tracking mutations

Mutations run in order and are listed in `system.mutations`. An error inside a mutation **is not returned to the client** of an asynchronous command: the mutation stays unfinished and is retried. You have to find it and kill it.

```sql
CREATE TABLE acc (id UInt32, v UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO acc SELECT number, 0 FROM numbers(10);

ALTER TABLE acc UPDATE v = throwIf(id = 5) + 1 WHERE 1;
SELECT sleep(1) FORMAT Null;

SELECT command, is_done, latest_fail_reason != '' AS failing
FROM system.mutations
WHERE database = currentDatabase() AND table = 'acc';

SELECT sum(v) AS total FROM acc;

KILL MUTATION WHERE database = currentDatabase() AND table = 'acc' FORMAT Null;
SELECT count() AS mutations FROM system.mutations
WHERE database = currentDatabase() AND table = 'acc';
```

```text
┌─command──────────────────────────────────┬─is_done─┬─failing─┐
│ (UPDATE v = throwIf(id = 5) + 1 WHERE 1) │       0 │       1 │
└──────────────────────────────────────────┴─────────┴─────────┘
┌─total─┐
│     0 │
└───────┘
┌─mutations─┐
│         0 │
└───────────┘
```

`mutations_sync = 1` waits for completion on this server, `2` on all replicas; then the error does reach the client.

## Lightweight UPDATE

`UPDATE … SET … WHERE` does not rewrite parts; it creates a small **patch part** with the changed values which queries apply on the fly. The documentation marks the feature as beta. The table needs two service columns enabled by settings.

```sql
CREATE TABLE stock (id UInt32, qty UInt32) ENGINE = MergeTree ORDER BY id
SETTINGS enable_block_number_column = 1, enable_block_offset_column = 1;
INSERT INTO stock SELECT number, 10 FROM numbers(1000);

UPDATE stock SET qty = 0 WHERE id = 7;

SELECT qty FROM stock WHERE id = 7;
SELECT startsWith(name, 'patch-') AS patch, rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'stock' AND active
ORDER BY patch;
```

```text
┌─qty─┐
│   0 │
└─────┘
┌─patch─┬─rows─┐
│     0 │ 1000 │
│     1 │    1 │
└───────┴──────┘
```

This `UPDATE` is meant for a small share of rows (the documentation suggests up to about 10% of the table). Patches add work to every read until merges fold them into regular parts; batch frequent small updates into one query.

## A delete flag in ReplacingMergeTree

The second parameter is a `UInt8` column: a row with `1` and the greatest version means the key is deleted. A deletion then arrives from the source as an ordinary insert.

```sql
CREATE TABLE users (id UInt32, name String, ver UInt64, is_deleted UInt8)
ENGINE = ReplacingMergeTree(ver, is_deleted) ORDER BY id;

INSERT INTO users VALUES (1, 'Ann', 1, 0), (2, 'Bob', 1, 0);
INSERT INTO users VALUES (2, '', 2, 1);

SELECT id, name FROM users FINAL;
SELECT count() AS stored FROM users;
```

```text
┌─id─┬─name─┐
│  1 │ Ann  │
└────┴──────┘
┌─stored─┐
│      3 │
└────────┘
```

## Collapsing engines

`CollapsingMergeTree(sign)` cancels a row with a pair: the old version is inserted with sign `-1`, the new one with `1`. Aggregates multiplied by the sign are correct **before and after** a merge without `FINAL`.

```sql
CREATE TABLE balance (account UInt32, amount Int64, sign Int8)
ENGINE = CollapsingMergeTree(sign) ORDER BY account;

INSERT INTO balance VALUES (1, 100, 1);
INSERT INTO balance VALUES (1, 100, -1), (1, 150, 1);

SELECT account, sum(amount * sign) AS amount, sum(sign) AS rows
FROM balance
GROUP BY account
HAVING rows > 0;
```

```text
┌─account─┬─amount─┬─rows─┐
│       1 │    150 │    1 │
└─────────┴────────┴──────┘
```

The requirement: the writer has to know the previous value of the row. If rows may arrive out of order, use `VersionedCollapsingMergeTree(sign, version)`:

```sql
CREATE TABLE vbalance (account UInt32, amount Int64, sign Int8, version UInt32)
ENGINE = VersionedCollapsingMergeTree(sign, version) ORDER BY account;

INSERT INTO vbalance VALUES (1, 100, -1, 1);
INSERT INTO vbalance VALUES (1, 100, 1, 1), (1, 150, 1, 2);

SELECT account, amount, version FROM vbalance FINAL;
```

```text
┌─account─┬─amount─┬─version─┐
│       1 │    150 │       2 │
└─────────┴────────┴─────────┘
```

## Partial updates

`CoalescingMergeTree` combines rows with the same key taking for each column the latest non-`NULL` value. You can send only the changed fields.

```sql
CREATE TABLE device (id UInt32, firmware Nullable(String), battery Nullable(UInt8))
ENGINE = CoalescingMergeTree ORDER BY id;

INSERT INTO device VALUES (1, 'v2', NULL);
INSERT INTO device VALUES (1, NULL, 80);

SELECT * FROM device FINAL;
```

```text
┌─id─┬─firmware─┬─battery─┐
│  1 │ v2       │      80 │
└────┴──────────┴─────────┘
```

## What FINAL costs

`FINAL` merges parts by the sorting key during the query: it reads the key and version columns even if the answer does not need them. To make it cheaper:

- filter by a prefix of the sorting key;
- do not split the table into needless partitions;
- if a row never changes partition, enable `do_not_merge_across_partitions_select_final`;
- do not schedule `OPTIMIZE … FINAL` on a big table: it rewrites the whole partition.

## Best practices

- Design for inserts: a new row version instead of a change.
- The version must grow monotonically and come from the source.
- The partition key of a row must not change.
- Monitor `system.mutations`.
- One mutation over many rows beats many single-row ones.

## Common mistakes

- `ReplacingMergeTree` without a version column with out-of-order inserts.
- Missing a stuck mutation: the later ones queue behind it.
- Relying on `OPTIMIZE FINAL` as a uniqueness guarantee.
- Writing a `-1 / 1` pair with inexact old values: the sums drift for good.

## Comparison with other tracks

| | Mutation | `DELETE FROM` | `UPDATE` (patches) | New version |
|---|---|---|---|---|
| Visible | after the rewrite | at once | at once | at once with `FINAL` |
| Write cost | high | medium | low | an insert |
| Read cost | none | a mask | applying patches | `FINAL` or `argMax` |
| Frequency | rare | rare | moderate | constant |

## Related materials

- Next: [expert theory](expert.en.md)
- [Materialized views](../06-materialized-views-and-projections/advanced.en.md): they do not see changes

## Sources

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Avoid mutations](https://clickhouse.com/docs/best-practices/avoid-mutations)
- [ClickHouse: Lightweight UPDATE](https://clickhouse.com/docs/sql-reference/statements/update)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
- [ClickHouse: CollapsingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/collapsingmergetree)
- [ClickHouse: VersionedCollapsingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/versionedcollapsingmergetree)
- [ClickHouse: CoalescingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/coalescingmergetree)
