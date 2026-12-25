---
title: "Operations: expert"
lang: en
track: postgresql
kind: module
doc: expert
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Operations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Besides the backends serving clients there are background processes: checkpointer, background writer, walwriter, autovacuum launcher and workers. A checkpoint flushes modified pages to disk; it starts on `checkpoint_timeout` (5 minutes) or on WAL volume (`max_wal_size`, 1 GB).

Transaction IDs are 32-bit and wrap around, so old rows must be frozen. When the age reaches `autovacuum_freeze_max_age` (200 million), a forced autovacuum starts.

## Reference

### Default settings

| Setting | Default | `context` |
|---|---|---|
| `max_connections` | 100 | postmaster |
| `shared_buffers` | 128MB | postmaster |
| `work_mem` | 4MB | user |
| `maintenance_work_mem` | 64MB | user |
| `effective_cache_size` | 4GB | user |
| `random_page_cost` | 4 | user |
| `max_wal_size` | 1GB | sighup |
| `checkpoint_timeout` | 5min | sighup |
| `autovacuum_max_workers` | 3 | postmaster |
| `autovacuum_naptime` | 1min | sighup |
| `log_autovacuum_min_duration` | 10min | sighup |
| `log_checkpoints` | on | sighup |
| `track_io_timing` | off | superuser |
| `deadlock_timeout` | 1s | superuser |

These are the values of the `postgres:17-alpine` image. `effective_cache_size` is not memory but a hint to the planner.

### Views

| View | Shows |
|---|---|
| `pg_stat_activity` | sessions and waits |
| `pg_locks` | locks |
| `pg_stat_database` | transactions, cache hits, deadlocks, temporary files |
| `pg_stat_user_tables` | scans, dead rows, vacuum times |
| `pg_stat_user_indexes` | index usage |
| `pg_stat_io` | I/O by process type |
| `pg_stat_checkpointer` (17) | checkpoints |
| `pg_stat_progress_vacuum`, `..._create_index` | progress of long operations |
| `pg_file_settings`, `pg_hba_file_rules` | parsed configuration files |

### Extensions and modules

`pg_available_extensions` lists what can be installed: for example `pgcrypto`, `pg_trgm`, `btree_gist`, `pg_buffercache`, `postgres_fdw`. `auto_explain` is not an extension but a module: load it with `shared_preload_libraries` or `LOAD`.

```sql
SELECT datname, age(datfrozenxid) AS xid_age FROM pg_database ORDER BY 2 DESC;
```

## Diagnostics

| Symptom | Look at |
|---|---|
| everything is slow | `pg_stat_activity` (waits), `pg_stat_statements` |
| queries hang | `pg_blocking_pids(pid)` |
| disk grows | dead rows, inactive slots, WAL archive, temporary files |
| frequent checkpoints | `pg_stat_checkpointer.num_requested`, `max_wal_size` |
| out of connections | a pool, `idle in transaction` |

## Autovacuum after inserts

Besides the dead row threshold there is one for inserted rows: `autovacuum_vacuum_insert_threshold` (1000) plus `autovacuum_vacuum_insert_scale_factor` (0.2). So insert-only tables are vacuumed regularly too, which updates the visibility map and freezes rows.

## Gotchas

### A "successful" reload that applies nothing

`pg_reload_conf()` returns `t` even for a setting that needs a restart. Look at `pending_restart` and `pg_file_settings`:

```sql
ALTER SYSTEM SET shared_buffers = '256MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SELECT setting, applied, error FROM pg_file_settings WHERE name = 'shared_buffers' ORDER BY seqno;
ALTER SYSTEM RESET shared_buffers;
SELECT pg_reload_conf();
```

```text
 setting | applied |            error
---------+---------+------------------------------
 128MB   | f       |
 256MB   | f       | setting could not be applied
```

### Statistics are not instant

Processes flush `pg_stat_*` counters with a delay, hence `pg_stat_force_next_flush()` and a pause in the examples.

### VACUUM keeps what someone can still see

An old open transaction, an inactive replication slot or `hot_standby_feedback` holds the horizon back. In `VACUUM (VERBOSE)` output it is the `are dead but not yet removable` line.

## Trade-offs and alternatives

| Option | Plus | Minus |
|---|---|---|
| Your own server | full control | all maintenance is yours |
| Managed service | backups and failover included | limits on extensions and settings |
| Kubernetes operator | automation | you also need Kubernetes |

## Interview questions

**1. How do you know a restart is needed?**

<details><summary>Answer</summary>

`context = postmaster`; after a change, `pending_restart`.

</details>

**2. Cancelling a query versus ending a session?**

<details><summary>Answer</summary>

`pg_cancel_backend` and `pg_terminate_backend`.

</details>

**3. Why is `VACUUM` needed?**

<details><summary>Answer</summary>

To reuse dead row space, update the visibility map and freeze old rows.

</details>

**4. What is wraparound?**

<details><summary>Answer</summary>

32-bit transaction IDs cycling; freezing prevents it.

</details>

**5. Trick: `work_mem` 64 MB and 100 connections, so at most 6.4 GB?**

<details><summary>Answer</summary>

No, it can be more: the limit is per operation, a query has several, and there are parallel workers.

</details>

**6. Why is `VACUUM FULL` risky?**

<details><summary>Answer</summary>

It rewrites the table under `ACCESS EXCLUSIVE` and needs free space.

</details>

**7. Why a connection pool?**

<details><summary>Answer</summary>

A connection is a process; thousands of processes are expensive.

</details>

**8. Where do you find the most expensive queries?**

<details><summary>Answer</summary>

`pg_stat_statements`, by total time.

</details>

**9. Why does a table grow while autovacuum runs?**

<details><summary>Answer</summary>

Long transactions or slots hold the horizon; thresholds are too high; updates outpace cleanup.

</details>

**10. What triggers a checkpoint?**

<details><summary>Answer</summary>

The timeout, WAL volume, the `CHECKPOINT` command, some maintenance operations.

</details>

## Code review checklist

- For a changed parameter it is stated whether a restart is needed, and the applied value is checked.
- `statement_timeout`, `lock_timeout` and `idle_in_transaction_session_timeout` are set for application roles.
- The connections of all instances, pool included, fit into `max_connections`.
- Autovacuum is not disabled, large frequently changed tables have their own thresholds.
- There are alerts on long transactions, dead rows, inactive slots and free space.

## Cheat sheet

- `pg_settings`, `ALTER SYSTEM`, `pg_reload_conf()`.
- `pg_stat_activity`, `pg_stat_statements`, `pg_stat_user_tables`.
- Timeouts on the application role.

## Related materials

- [Observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md)
- [Backups](../12-backups-and-recovery/overview.en.md)

## Sources

- [Server Configuration](https://www.postgresql.org/docs/17/runtime-config.html)
- [The Cumulative Statistics System](https://www.postgresql.org/docs/17/monitoring-stats.html)
- [Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [auto_explain](https://www.postgresql.org/docs/17/auto-explain.html)
