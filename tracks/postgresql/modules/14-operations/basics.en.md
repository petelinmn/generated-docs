---
title: "Operations: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-postgresql-basics/basics.en.md), [performance](../09-performance-explain/basics.en.md) · **Time:** ~2 h

## Why it matters

A production server has to be configured, observed and maintained: know where a setting's value comes from, what is running now, whether the disk is enough and whether `autovacuum` works.

## Settings

Values are visible in `pg_settings`. The `context` column says when a change takes effect:

| `context` | How to apply |
|---|---|
| `postmaster` | restart only |
| `sighup` | reload the configuration |
| `superuser`, `user` | can be changed in a session |

`ALTER SYSTEM` writes to `postgresql.auto.conf`, and `pg_reload_conf()` rereads the files:

```sql
ALTER SYSTEM SET work_mem = '8MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SHOW work_mem;

ALTER SYSTEM SET shared_buffers = '256MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SELECT name, setting, pending_restart FROM pg_settings WHERE name = 'shared_buffers';
```

```text
 work_mem
----------
 8MB

      name      | setting | pending_restart
----------------+---------+-----------------
 shared_buffers | 16384   | t
```

`shared_buffers` did not change (16384 pages of 8 kB = 128 MB) and waits for a restart. Undo the trial changes:

```sql
ALTER SYSTEM RESET shared_buffers;
ALTER SYSTEM RESET work_mem;
SELECT pg_reload_conf();
```

## What is happening now

```sql
SELECT pid, state, wait_event_type, wait_event, now() - query_start AS runs, left(query, 60) AS query
FROM pg_stat_activity
WHERE backend_type = 'client backend' AND pid <> pg_backend_pid();

SELECT pg_size_pretty(pg_database_size(current_database()));
```

`pg_cancel_backend(pid)` cancels a query, `pg_terminate_backend(pid)` closes the connection. Try the first one first.

## Logs

In Docker the server logs to stderr: `docker logs learn-postgres`. It is useful to enable `log_min_duration_statement` (default `-1`, off) and `log_lock_waits` (`off`).

## Beginner mistakes

- ❌ Changing settings without measuring → ✅ find the bottleneck first.
- ❌ Turning `autovacuum` off → ✅ tune it.
- ❌ Not watching the disk → ✅ a full disk stops the server.

## Related materials

- [Performance and EXPLAIN](../09-performance-explain/overview.en.md)
- [Observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md)

## Sources

- [Setting Parameters](https://www.postgresql.org/docs/17/config-setting.html)
- [Monitoring Database Activity](https://www.postgresql.org/docs/17/monitoring-stats.html)
