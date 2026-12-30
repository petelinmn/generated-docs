---
title: "MVCC and VACUUM: expert"
lang: en
track: postgresql
kind: module
doc: expert
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# MVCC and VACUUM: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood: visibility

A snapshot is the bounds of transaction numbers plus the list of those unfinished when it was taken. A version is visible if the `xmin` transaction committed before the snapshot and `xmax` is empty, aborted or not yet committed. Transaction statuses live in `pg_xact`; to avoid going there again, hint bits are set in the tuple — so even a `SELECT` can modify a page.

In the experiment, after `VACUUM orders` the first line pointer became a redirect:

```text
 lp | lp_flags | lp_off | t_xmin | t_ctid
----+----------+--------+--------+--------
  1 |        2 |      3 |        |
  2 |        1 |   8152 |    740 | (0,2)
  3 |        1 |   8112 |    741 | (0,3)
```

`lp_flags = 2` (redirect) with `lp_off = 3`: the index still points to slot 1, and slot 1 to slot 3. That is a HOT chain after cleanup.

## Freezing

A transaction number is 32-bit and compared in a circle: about 2 billion numbers count as the past. An old version must be "frozen" — declared always visible.

```sql
SELECT age(relfrozenxid) FROM pg_class WHERE relname = 'stock';
VACUUM (FREEZE) stock;
```

| Setting | Default | Meaning |
|---|---|---|
| `vacuum_freeze_min_age` | 50 M | freeze versions older than |
| `autovacuum_freeze_max_age` | 200 M | forced autovacuum even if disabled |
| `vacuum_failsafe_age` | 1.6 B | emergency mode: no delays, no index cleanup |

If the reserve is nearly exhausted the server stops assigning new numbers and accepts only reads and maintenance.

## What VACUUM does step by step

```mermaid
flowchart TD
  S["scan heap, skip all-visible pages"] --> D["collect dead item ids"]
  D --> I["clean indexes"]
  I --> H["mark heap slots reusable"]
  H --> F["update FSM, visibility map, freeze"]
  F --> T["truncate empty tail pages"]
```

With very few dead pointers the index phase is skipped (`index scan bypassed` in `VERBOSE` output). PostgreSQL 17 reorganized the memory for the list of dead rows and uses it more economically.

## Diagnostics reference

| Question | Query or view |
|---|---|
| where is the garbage | `pg_stat_user_tables.n_dead_tup` |
| is vacuum running | `pg_stat_progress_vacuum` |
| is wraparound near | `age(datfrozenxid)` from `pg_database` |
| how much free space | the `pgstattuple` extension |
| the visibility map | the `pg_visibility` extension |

## Reclaiming space without a long lock

The `pg_repack` extension rewrites a table holding an exclusive lock only briefly. It is not part of the PostgreSQL distribution.

> ⚠️ Check: the behaviour of `pg_repack` is described from its documentation and was not run.

## Code review

Bad:

```sql
BEGIN;
SELECT * FROM orders WHERE status = 'new';
-- the application calls a payment service for every row here
UPDATE orders SET status = 'paid' WHERE status = 'new';
COMMIT;
```

Comments: the transaction stays open across network calls and holds the cleanup horizon; the `UPDATE` may hit orders that appeared after the `SELECT`.

Better: take a batch in a short transaction, process it outside, record the result:

```sql
UPDATE orders SET status = 'processing'
WHERE id IN (SELECT id FROM orders WHERE status = 'new'
             ORDER BY id LIMIT 100 FOR UPDATE SKIP LOCKED)
RETURNING id, total;
```

## Code review checklist

- Are there external calls inside a transaction?
- Are there mass `UPDATE`s that change nothing (`WHERE col IS DISTINCT FROM ...`)?
- Is an index on a frequently changing column needed?
- Is a mass delete split into batches or partitions?
- Are transactions closed on all error paths?

## Interview questions

**1. Why does `UPDATE` grow a table?**

<details><summary>Answer</summary>

A new row version is created and the old one stays until cleanup.

</details>

**2. Does `VACUUM` shrink the file?**

<details><summary>Answer</summary>

Usually not: it only cuts off empty pages at the end.

</details>

**3. Why is a long transaction dangerous?**

<details><summary>Answer</summary>

It holds the horizon: dead versions across the database are not removed.

</details>

**4. What is HOT?**

<details><summary>Answer</summary>

An update without new index entries.

</details>

**5. Why freezing?**

<details><summary>Answer</summary>

So that old rows do not "move into the future" after the counter wraps.

</details>

**6. Does `autovacuum_enabled = false` disable everything?**

<details><summary>Answer</summary>

No: anti-wraparound vacuum runs anyway.

</details>

**7. Why does a `SELECT` write to disk?**

<details><summary>Answer</summary>

It sets hint bits and may prune a page.

</details>

**8. Why does an index-only scan read the table?**

<details><summary>Answer</summary>

The page is not marked in the visibility map.

</details>

**9. What is `fillfactor`?**

<details><summary>Answer</summary>

How full a page is filled on insert; the reserve serves HOT.

</details>

**10. What to check when `n_dead_tup` grows?**

<details><summary>Answer</summary>

Old snapshots, replication slots, thresholds and autovacuum speed.

</details>

## Cheat sheet

- Garbage: `n_dead_tup`.
- Culprit: `backend_xmin`, slots, prepared.
- Age: `age(datfrozenxid)`.

## Related materials

- [Isolation and locking inside](../../../databases-internals/modules/08-locking-and-isolation/overview.en.md)

## Sources

- [Preventing transaction ID wraparound](https://www.postgresql.org/docs/17/routine-vacuuming.html#VACUUM-FOR-WRAPAROUND)
- [VACUUM](https://www.postgresql.org/docs/17/sql-vacuum.html)
