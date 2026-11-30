---
title: "Exercises: replication"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: replication

🌐 [Русский](exercises.ru.md) · **English**

> The lab is from [basics](basics.en.md).

## 1. 🟢 Measure the lag

**Task:** on the primary, show the standby's lag in bytes.

<details><summary>Hint</summary>

`pg_wal_lsn_diff` and `pg_stat_replication.replay_lsn`.

</details>

<details><summary>Solution</summary>

```sql
SELECT application_name, pg_wal_lsn_diff(pg_current_wal_lsn(), replay_lsn) AS lag_bytes
FROM pg_stat_replication;
```

Zero or a small number means the standby has caught up.

</details>

## 2. 🟡 Find dangerous slots

**Task:** list inactive slots and the WAL they retain.

<details><summary>Hint</summary>

`pg_replication_slots`, `restart_lsn`.

</details>

<details><summary>Solution</summary>

```sql
SELECT slot_name, pg_size_pretty(pg_wal_lsn_diff(pg_current_wal_lsn(), restart_lsn)) AS retained
FROM pg_replication_slots WHERE NOT active;
```

Stop `sby`, run the query again after a few inserts and watch it grow.

</details>

## 3. 🟡 Replicate inserts only

**Task:** publish `t` so that deletes on the publisher do not delete rows on the subscriber.

<details><summary>Hint</summary>

The `publish` parameter.

</details>

<details><summary>Solution</summary>

```sql
CREATE PUBLICATION pub_inserts FOR TABLE t WITH (publish = 'insert');
```

A subscription to `pub_inserts` receives only `INSERT`s.

</details>

## 4. 🔴 A failover drill

**Task:** make sure the standby is not lagging, stop the primary and promote the standby.

<details><summary>Hint</summary>

Stop writes first, then compare LSNs.

</details>

<details><summary>Solution</summary>

On the primary run `SELECT pg_current_wal_lsn();`, on the standby wait until `pg_last_wal_replay_lsn()` is not less. Then `docker stop pri` (this fences the old primary) and on the standby:

```sql
SELECT pg_promote();
SELECT pg_is_in_recovery();
```

</details>
