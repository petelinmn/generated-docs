---
title: "Database internals"
lang: en
track: databases-internals
kind: track
doc: overview
slug: databases-internals
tags: [databases-internals, storage-engine, btree, lsm-tree, mvcc, wal]
versions: "PostgreSQL 17.5"
default_level: 4
status: draft
updated: 2026-12-28
---

# Database internals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The track explains how databases work inside: how data lies on disk, how indexes work, how a write-ahead log protects against failures, how MVCC provides consistent snapshots and how the optimizer picks a plan. It is the theoretical basis for [PostgreSQL](../postgresql/overview.en.md), [SQL Server](../mssql/overview.en.md), [ClickHouse](../clickhouse/overview.en.md) and [Redis](../redis/overview.en.md): comparing them shows which trade-offs each one made.

**Prerequisites:** [SQL](../sql/overview.en.md), [Operating systems](../operating-systems/overview.en.md), [Algorithms](../algorithms/overview.en.md).

## Environment

| What | Tool |
|---|---|
| Examples | diagrams, step-by-step traces and arithmetic; SQL and SQLite where the behaviour of a real DBMS matters. Executable code is only in the project of module 15 (Python) |
| Observing a real database | PostgreSQL in a container (`pageinspect`, `EXPLAIN`) |
| The `code/` folder | not used at levels 1–4; everything is inside the documents |

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Storage and pages](modules/01-storage-and-pages/overview.en.md) — disk, pages, heap files, the buffer pool
- [02 · B-trees](modules/02-btree/overview.en.md) — structure, insertion and splitting, B+ trees
- [03 · LSM trees](modules/03-lsm/overview.en.md) — memtable, SSTable, compaction, Bloom filters
- [04 · WAL and recovery](modules/04-wal-and-recovery/overview.en.md) — the write-ahead log, checkpoints, ARIES
- [05 · Query execution](modules/05-query-execution/overview.en.md) — parser, optimizer, operators, the Volcano model

### Part 2. Advanced topics

- [06 · Transactions and ACID](modules/06-transactions-and-acid/overview.en.md) — atomicity, isolation, durability, serializability
- [07 · MVCC](modules/07-mvcc/overview.en.md) — row versions, snapshots, vacuum, comparing implementations
- [08 · Locking and isolation](modules/08-locking-and-isolation/overview.en.md) — 2PL, predicate locks, SSI, deadlocks
- [09 · Joins and the optimizer](modules/09-joins-and-optimizer/overview.en.md) — nested loop, hash and merge joins, cardinality estimation
- [10 · Columnar storage](modules/10-columnar-storage/overview.en.md) — compression, vectorised execution, comparison with row storage

### Part 3. Expert topics

- [11 · Replication](modules/11-replication/overview.en.md) — physical and logical, lag, failover
- [12 · Partitioning and sharding](modules/12-partitioning-and-sharding/overview.en.md) — strategies, rebalancing, distributed queries
- [13 · Distributed transactions](modules/13-distributed-transactions/overview.en.md) — 2PC, Spanner, Calvin
- [14 · Other index structures](modules/14-other-index-structures/overview.en.md) — hash, GIN and GiST, R-trees, bitmap, full-text
- [15 · A toy database](modules/15-toy-database/overview.en.md) — your own key-value store with a WAL (a project)

## Related tracks

- [SQL](../sql/overview.en.md) — the language the database executes
- [PostgreSQL](../postgresql/overview.en.md) — MVCC, WAL, plans
- [Microsoft SQL Server](../mssql/overview.en.md) — locking and plans
- [ClickHouse](../clickhouse/overview.en.md) — columnar storage
- [Redis](../redis/overview.en.md) — an in-memory store
- [Kafka](../kafka/overview.en.md) — the log as a data structure
- [Distributed systems](../distributed-systems/overview.en.md) — replication and consensus
- [Operating systems](../operating-systems/overview.en.md) — file systems and memory
- [Glossary](glossary.en.md) — short explanations of concepts used in the track
- [MongoDB](../mongodb/overview.en.md)

## Sources

- [PostgreSQL documentation: Concurrency Control (MVCC)](https://www.postgresql.org/docs/current/mvcc.html)
- [PostgreSQL documentation: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/current/wal.html)
- Alex Petrov. Database Internals (O'Reilly)
