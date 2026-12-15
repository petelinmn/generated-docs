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
updated: 2026-12-15
---

# Exercises: mVCC

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Rollback in the model

In the `Store` model a transaction that wrote a value and aborted must not leave a visible version. Check this and show that `vacuum` removes it.

<details><summary>Hint</summary>

`abort` adds the `xid` to `aborted`; the creator's visibility is checked against the snapshot.

</details>

<details><summary>Solution</summary>

The creator of an aborted transaction is in no snapshot, so the version is invisible; `vacuum` treats versions of aborted transactions as dead (`v[0] in self.aborted`) and removes them.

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
