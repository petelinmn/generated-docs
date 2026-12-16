---
title: "Oracle Database"
lang: en
track: oracle
kind: track
doc: overview
slug: oracle
tags: [oracle, transaction, index, optimizer, partitioning, backup, data-guard]
versions: "Oracle AI Database 26ai Free 23.26"
default_level: 4
status: draft
updated: 2026-12-16
---

# Oracle Database

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Oracle Database is a commercial relational database common in banking, telecom and large enterprise systems. A server consists of a database (files) and an instance (memory and processes); consistent reads are built on undo, and the redo log provides recovery. This track is about the database itself; the SQL language is in the [SQL](../sql/overview.en.md) track and the procedural language in the [PL/SQL](../plsql/overview.en.md) track.

**Prerequisites:** [SQL](../sql/overview.en.md) (modules 01–06).

## Environment

| What | Tool |
|---|---|
| Database | Oracle AI Database 26ai Free 23.26 in the container `container-registry.oracle.com/database/free:latest-lite` |
| Client | SQL\*Plus from the container: `docker exec -it learn-oracle sqlplus …`; two-session experiments need two windows |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |
| How to start | see the [basics of the architecture module](modules/01-architecture/basics.en.md) |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check, no code), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Oracle architecture](modules/01-architecture/overview.en.md) — instance and database, CDB and PDB, memory, processes, blocks and segments
- [02 · Tables and data types](modules/02-tables-and-data-types/overview.en.md) — `NUMBER`, `DATE`, `NULL` and the empty string, constraints, sequences
- [03 · Transactions and undo](modules/03-transactions-and-undo/overview.en.md) — consistent reads, locks, isolation, deadlocks, flashback
- [04 · Indexes](modules/04-indexes/overview.en.md) — B-tree, composite, function-based, bitmap, index-organized tables
- [05 · Execution plans](modules/05-execution-plans/overview.en.md) — `DBMS_XPLAN`, access paths and joins

### Part 2. Advanced topics

- [06 · Optimizer and statistics](modules/06-optimizer-and-statistics/overview.en.md) — cost, histograms, hints, plan stability
- [07 · Cursors and the Shared Pool](modules/07-cursors-and-shared-pool/overview.en.md) — parsing, bind variables, adaptive cursor sharing
- [08 · Partitioning](modules/08-partitioning/overview.en.md) — range, list, hash, interval, partition pruning
- [09 · Redo and recovery](modules/09-redo-and-recovery/overview.en.md) — logs, checkpoints, archive log mode
- [10 · Performance diagnostics](modules/10-performance-diagnostics/overview.en.md) — wait events, AWR, ASH, tracing

### Part 3. Expert topics

- [11 · Backup and RMAN](modules/11-backup-and-rman/overview.en.md) — RMAN, point-in-time recovery, Data Pump
- [12 · Data Guard](modules/12-data-guard/overview.en.md) — standby databases, switchover, protection modes
- [13 · RAC and high availability](modules/13-rac-and-availability/overview.en.md) — cluster, Cache Fusion, services
- [14 · Security](modules/14-security/overview.en.md) — users, roles, VPD, auditing, encryption
- [15 · Multitenant and upgrades](modules/15-multitenant-and-upgrades/overview.en.md) — PDB operations, resources, moving between releases

## Related tracks

- [PL/SQL](../plsql/overview.en.md) — the procedural language inside the database
- [SQL](../sql/overview.en.md) — the query language
- [Database internals](../databases-internals/overview.en.md) — pages, WAL, MVCC
- [PostgreSQL](../postgresql/overview.en.md) — comparison with an open-source database
- [Microsoft SQL Server](../mssql/overview.en.md) — another enterprise database
- [Glossary](glossary.en.md) — short explanations of the track terms

## Sources

- [Oracle AI Database 26ai Documentation](https://docs.oracle.com/en/database/oracle/oracle-database/26/index.html)
- [Database Concepts](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
