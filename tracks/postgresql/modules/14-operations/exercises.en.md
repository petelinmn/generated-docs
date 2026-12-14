---
title: "Exercises: operations"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: operations

🌐 [Русский](exercises.ru.md) · **English**

> Work as a superuser in an empty lab database.

## 1. 🟢 Which needs a restart?

**Task:** show the context of `shared_buffers`, `work_mem` and `max_connections`.

<details><summary>Hint</summary>

`pg_settings`.

</details>

<details><summary>Solution</summary>

```sql
SELECT name, setting, unit, context FROM pg_settings
WHERE name IN ('shared_buffers', 'work_mem', 'max_connections');
```

`postmaster` for `shared_buffers` and `max_connections`.

</details>

## 2. 🟢 The largest tables

**Task:** the five largest tables including indexes.

<details><summary>Hint</summary>

`pg_total_relation_size`.

</details>

<details><summary>Solution</summary>

```sql
SELECT relname, pg_size_pretty(pg_total_relation_size(relid)) AS total
FROM pg_stat_user_tables ORDER BY pg_total_relation_size(relid) DESC LIMIT 5;
```

The result is empty in an empty database; create a table and repeat.

</details>

## 3. 🟡 Who blocks whom

**Task:** show blocked sessions and who holds them.

<details><summary>Hint</summary>

`pg_blocking_pids`.

</details>

<details><summary>Solution</summary>

```sql
SELECT pid, pg_blocking_pids(pid) AS blocked_by, left(query, 60) AS query
FROM pg_stat_activity WHERE cardinality(pg_blocking_pids(pid)) > 0;
```

To see a row, lock it in one session (`BEGIN; UPDATE ...`) and update it from another.

</details>

## 4. 🟡 Protect the application role

**Task:** give the role `webapp` three timeouts.

<details><summary>Hint</summary>

`ALTER ROLE ... SET`.

</details>

<details><summary>Solution</summary>

```sql
CREATE ROLE webapp LOGIN;
ALTER ROLE webapp SET statement_timeout = '5s';
ALTER ROLE webapp SET lock_timeout = '2s';
ALTER ROLE webapp SET idle_in_transaction_session_timeout = '30s';
SELECT rolconfig FROM pg_roles WHERE rolname = 'webapp';
```

The values apply to new connections of that role, and the session itself can change them.

</details>

## 5. 🔴 Tables waiting for vacuum

**Task:** show tables where dead rows exceed 10%.

<details><summary>Hint</summary>

`n_dead_tup` and `n_live_tup`.

</details>

<details><summary>Solution</summary>

```sql
SELECT relname, n_dead_tup, n_live_tup, last_autovacuum
FROM pg_stat_user_tables
WHERE n_dead_tup > 0.1 * greatest(n_live_tup, 1)
ORDER BY n_dead_tup DESC;
```

These counters are estimates, not the exact size of the bloat.

</details>
