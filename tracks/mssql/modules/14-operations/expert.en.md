---
title: "Operations: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Operations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Server configuration

`sp_configure` and `RECONFIGURE` change settings; current values are in `sys.configurations`. What is looked at first:

| Setting | Why |
|---|---|
| `max server memory` | leave memory for the operating system |
| `max degree of parallelism`, `cost threshold for parallelism` | parallel plans |
| instant file initialization | fast data file growth |
| `optimize for ad hoc workloads` | many single-use queries |

## Observation reference

| DMV | What it shows |
|---|---|
| `sys.dm_exec_sessions`, `sys.dm_exec_requests` | sessions and requests |
| `sys.dm_os_waiting_tasks`, `sys.dm_os_wait_stats` | waits |
| `sys.dm_tran_locks` | locks |
| `sys.dm_io_virtual_file_stats` | I/O per file |
| `sys.dm_db_index_usage_stats` | index usage |
| `sys.dm_exec_query_stats` | queries from the plan cache |

For tracing events use **Extended Events**; the built-in `system_health` session already collects, for example, deadlock reports.

## Gotchas

- A restart "cures" but erases diagnostics.
- `KILL` of a long transaction starts a rollback that also takes time.
- Growing a file in tiny steps creates many virtual log files.
- Express and a development container lack some production features; the learning container has no Agent jobs.

## Incident order

1. What changed and when it started.
2. Active requests and blocking.
3. Waits and resources.
4. Query Store.
5. The least risky action, and record the result.

## Interview questions

**1. What is a DMV?**

<details><summary>Answer</summary>

A view of the server's state.

</details>

**2. What does `tempdb` hold?**

<details><summary>Answer</summary>

Temporary objects, query work data, row versions.

</details>

**3. Does `tempdb` survive a restart?**

<details><summary>Answer</summary>

No.

</details>

**4. Why `max server memory`?**

<details><summary>Answer</summary>

So the server does not take all of the OS memory.

</details>

**5. Why `CHECKDB`?**

<details><summary>Answer</summary>

To find corruption while good backups still exist.

</details>

**6. How do you find a blocking session?**

<details><summary>Answer</summary>

`blocking_session_id` in `sys.dm_exec_requests`.

</details>

**7. Trick: is `KILL` instant?**

<details><summary>Answer</summary>

No: a rollback runs.

</details>

**8. Why is `AUTO_SHRINK` bad?**

<details><summary>Answer</summary>

Shrink and grow cycles, fragmentation.

</details>

**9. What collects events?**

<details><summary>Answer</summary>

Extended Events.

</details>

**10. Where do you start when "everything is slow"?**

<details><summary>Answer</summary>

Active requests, blocking, waits.

</details>

## Cheat sheet

- Backups, `CHECKDB`, statistics.
- Watch space and the log.
- Collect data first, restart later.

## Sources

- [Server configuration options](https://learn.microsoft.com/sql/database-engine/configure-windows/server-configuration-options-sql-server?view=sql-server-ver16)
- [Extended Events](https://learn.microsoft.com/sql/relational-databases/extended-events/extended-events?view=sql-server-ver16)
- [system_health session](https://learn.microsoft.com/sql/relational-databases/extended-events/use-the-system-health-session?view=sql-server-ver16)
- [KILL](https://learn.microsoft.com/sql/t-sql/language-elements/kill-transact-sql?view=sql-server-ver16)

## Related materials

- [High availability](../11-high-availability/overview.en.md)
