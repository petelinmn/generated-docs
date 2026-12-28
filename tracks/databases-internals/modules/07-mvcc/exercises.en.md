---
title: "Exercises: mVCC"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
status: draft
updated: 2026-12-28
---

# Exercises: mVCC

🌐 [Русский](exercises.ru.md) · **English**

Analysis and database tasks; answers are under spoilers.

## 1. An aborted transaction

A transaction wrote a value and aborted. Why will nobody see this version by the visibility rules, and when does cleanup remove it?

<details><summary>Hint</summary>

The creator's visibility is checked against the set of committed transactions.

</details>

<details><summary>Solution</summary>

An aborted transaction never gets into the set of committed ones, so it is in no snapshot and the version is invisible. Cleanup treats such a version as dead at once, without waiting for old readers.

</details>

## 2. Bloat and size

Create a table of 10,000 rows, update all rows twice and compare the size before and after `VACUUM` and `VACUUM FULL` (`pg_relation_size`).

<details><summary>Hint</summary>

The size after `VACUUM` will stay large.

</details>

<details><summary>Solution</summary>

After `VACUUM` the size stays (space is reused), after `VACUUM FULL` it returns to the original; the dead version count is shown by `pgstattuple`.

</details>

## 3. The cleanup horizon

Open a `REPEATABLE READ` transaction in one session, update a table in another and run `VACUUM`. What happens to the dead versions? What changes after `COMMIT`?

<details><summary>Hint</summary>

How many dead versions will `pgstattuple` show?

</details>

<details><summary>Solution</summary>

All dead versions stay while the transaction is open; after `COMMIT` a repeated `VACUUM` removes them.

</details>

## 4. HOT or not

Create two tables and index the updated column in one. Compare `n_tup_hot_upd` in `pg_stat_user_tables`. How will `fillfactor = 100` affect it?

<details><summary>Hint</summary>

Call `pg_stat_force_next_flush()` to refresh the statistics.

</details>

<details><summary>Solution</summary>

The unindexed column gives HOT, the indexed one does not; at `fillfactor = 100` the page has no room and HOT updates become fewer.

</details>
