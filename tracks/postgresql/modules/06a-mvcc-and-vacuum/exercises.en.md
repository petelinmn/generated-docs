---
title: "Exercises: MVCC and VACUUM"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Exercises: MVCC and VACUUM

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Find the garbage

**Task:** list the five tables with the most dead rows.

**Expected result:** name, live, dead, time of the last autovacuum.

<details><summary>Hint</summary>

`pg_stat_user_tables`.

</details>

<details><summary>Solution</summary>

```sql
SELECT relname, n_live_tup, n_dead_tup, last_autovacuum
FROM pg_stat_user_tables
ORDER BY n_dead_tup DESC
LIMIT 5;
```

</details>

## 2. 🟡 Who holds the horizon

**Task:** find the sessions with the oldest snapshot.

**Expected result:** pid, state, snapshot age.

<details><summary>Hint</summary>

`age(backend_xmin)`.

</details>

<details><summary>Solution</summary>

```sql
SELECT pid, state, age(backend_xmin) AS xmin_age, now() - xact_start AS xact_duration, query
FROM pg_stat_activity
WHERE backend_xmin IS NOT NULL
ORDER BY age(backend_xmin) DESC;
```

</details>

## 3. 🔴 A threshold for a hot table

**Task:** make `stock` vacuum after 1 % dead rows and check the setting.

**Expected result:** the parameters are visible in `reloptions`.

<details><summary>Hint</summary>

`ALTER TABLE ... SET`.

</details>

<details><summary>Solution</summary>

```sql
ALTER TABLE stock SET (autovacuum_vacuum_scale_factor = 0.01, autovacuum_vacuum_threshold = 1000);
SELECT relname, reloptions FROM pg_class WHERE relname = 'stock';
```

</details>
