---
title: "MVCC and VACUUM: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# MVCC and VACUUM: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [transactions](../06-transactions/basics.en.md) · **Time:** ~2 h

## What this module is about

The transactions module showed that a report can read orders while they are being updated. Here is how that works and what it costs. By the end you can explain why a table doubled after an update and what to do about it.

## Preparation

A PostgreSQL 17 container and `psql` from [the first module](../01-postgresql-basics/basics.en.md). The `pageinspect` extension ships with the server; it needs a superuser.

## The model: corrections without an eraser

In a ledger an entry is not erased: you strike it out and write a new one. MVCC (multiversion concurrency control) does the same.

```mermaid
flowchart LR
  V1["version 1: new<br/>xmin=740, xmax=741"] -->|UPDATE by 741| V2["version 2: paid<br/>xmin=741, xmax=0"]
  V1 -.->|no one can see it| VAC["VACUUM frees the space"]
```

## Row versions

```sql
CREATE TABLE orders (id int PRIMARY KEY, status text NOT NULL, total numeric NOT NULL)
  WITH (autovacuum_enabled = false);  -- only for the experiment
INSERT INTO orders VALUES (1,'new',500),(2,'new',700);
SELECT ctid, xmin, xmax, * FROM orders ORDER BY id;
UPDATE orders SET status='paid' WHERE id=1;
SELECT ctid, xmin, xmax, * FROM orders ORDER BY id;
```

```text
 ctid  | xmin | xmax | id | status | total
-------+------+------+----+--------+-------
 (0,1) |  740 |    0 |  1 | new    |   500
 (0,2) |  740 |    0 |  2 | new    |   700
 ctid  | xmin | xmax | id | status | total
-------+------+------+----+--------+-------
 (0,3) |  741 |    0 |  1 | paid   |   500
 (0,2) |  740 |    0 |  2 | new    |   700
```

`ctid` is the address of a version: page and number inside it. Order 1 "moved" from `(0,1)` to `(0,3)`; transaction numbers on another server will differ. The old version is physically still there:

```sql
CREATE EXTENSION pageinspect;
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('orders',0));
```

```text
 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |    740 |    741 | (0,3)
  2 |    740 |      0 | (0,2)
  3 |    741 |      0 | (0,3)
```

Row 1 has `t_xmax` filled in and `t_ctid` points to its successor.

## Bloat and VACUUM

```sql
CREATE TABLE stock (id int PRIMARY KEY, qty int NOT NULL, note text NOT NULL)
  WITH (autovacuum_enabled = false);
INSERT INTO stock SELECT g, 0, repeat('x',50) FROM generate_series(1,100000) g;
VACUUM ANALYZE stock;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 9096 kB
UPDATE stock SET qty = qty + 1;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
VACUUM stock;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
UPDATE stock SET qty = qty + 1;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
```

Walkthrough:

1. Updating all rows doubled the table: old and new versions sit side by side.
2. `VACUUM` did not shrink the file — it marked the space free.
3. The second `UPDATE` used that space and the table did not grow.

So "extra" space is not always a problem. It is a problem when it keeps growing.

## Which command when

| Command | What it does | Blocks reads and writes |
|---|---|---|
| autovacuum | the same as `VACUUM` and `ANALYZE`, in the background | no |
| `VACUUM t` | frees space inside the file | no |
| `VACUUM FULL t` | rewrites the table, returns space to the OS | yes, completely |
| `ANALYZE t` | refreshes planner statistics | no |

In the experiment `VACUUM FULL` brought the table back to 9096 kB, but held an exclusive lock the whole time and needed room for a copy.

## Try it yourself

<details>
<summary>Run <code>DELETE FROM stock</code> and look at the size before and after <code>VACUUM</code>.</summary>

The size does not change after `DELETE`. `VACUUM` can cut off empty pages at the end of the file — if all are empty the table shrinks.

</details>

<details>
<summary>Turn autovacuum back on and repeat the <code>UPDATE</code>.</summary>

`ALTER TABLE stock RESET (autovacuum_enabled)`. Within about a minute (`autovacuum_naptime`) `last_autovacuum` gets a value.

</details>

## Beginner mistakes

- ❌ Turning autovacuum off "so it does not get in the way" → dead rows pile up.
- ❌ `VACUUM FULL` on a schedule.
- ❌ Expecting `DELETE` to free disk space.

## Summary

- `UPDATE` and `DELETE` leave dead versions.
- `VACUUM` makes their space reusable.
- Autovacuum usually copes by itself; watch it rather than disable it.

**Next:** what stops VACUUM and how to tune autovacuum — in [advanced theory](advanced.en.md).

## Related materials

- [Operations](../14-operations/basics.en.md)

## Sources

- [MVCC](https://www.postgresql.org/docs/17/mvcc-intro.html)
- [Routine vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
