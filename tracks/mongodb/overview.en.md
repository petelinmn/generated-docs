---
title: "MongoDB"
lang: en
track: mongodb
kind: track
doc: overview
slug: mongodb
tags: [mongodb, nosql, document-database, aggregation, replication]
versions: ""
default_level: 4
status: draft
updated: 2026-12-15
---

# MongoDB

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

MongoDB is a document database: records are stored as JSON-like documents (BSON) in collections, the schema is flexible and related data is often embedded. The track shows when the document model beats the relational one, how to model data, build indexes and aggregation pipelines, and how the database scales and stays consistent.

**Prerequisites:** [SQL](../sql/overview.en.md) or [PostgreSQL](../postgresql/overview.en.md) for comparison; examples in [Python](../python/overview.en.md).

## Environment

| What | Tool |
|---|---|
| Server | MongoDB in a container (a replica set for transactions and change streams) |
| Client | `mongosh`, the `pymongo` driver |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The document model](modules/01-document-model/overview.en.md) — BSON, collections, comparison with the relational model
- [02 · CRUD](modules/02-crud/overview.en.md) — `insert`, `find`, `update`, `delete`, operators
- [03 · Querying](modules/03-querying/overview.en.md) — filters, projections, sorting, cursors, pagination
- [04 · Data modelling](modules/04-data-modeling/overview.en.md) — embedding or referencing, patterns, document limits
- [05 · Indexes](modules/05-indexes/overview.en.md) — single, compound, multikey, TTL, partial, the ESR rule

### Part 2. Advanced topics

- [06 · The aggregation pipeline](modules/06-aggregation/overview.en.md) — stages, `$lookup`, `$group`, `$facet`
- [07 · Query plans](modules/07-query-plans/overview.en.md) — `explain`, the profiler, optimisation
- [08 · Transactions and consistency](modules/08-transactions-and-consistency/overview.en.md) — multi-document transactions, write and read concern
- [09 · Replication](modules/09-replication/overview.en.md) — replica sets, elections, the oplog, read preference
- [10 · Schema validation and evolution](modules/10-schema-validation/overview.en.md) — JSON Schema, document versioning
- [11 · Change streams](modules/11-change-streams/overview.en.md) — events, resume tokens, CDC

### Part 3. Expert topics

- [12 · Sharding](modules/12-sharding/overview.en.md) — the shard key, chunks, the balancer
- [13 · The storage engine](modules/13-storage-engine/overview.en.md) — WiredTiger: cache, journal, compression
- [14 · Security and operations](modules/14-security-and-operations/overview.en.md) — authentication, roles, encryption, backups
- [15 · Search and time series](modules/15-search-and-time-series/overview.en.md) — full-text and vector search, time series collections
- [16 · MongoDB in applications](modules/16-mongodb-in-applications/overview.en.md) — drivers for C# and Python, patterns, the EF Core provider

## Related tracks

- [SQL](../sql/overview.en.md) — the relational model for comparison
- [PostgreSQL](../postgresql/overview.en.md) — JSONB and documents in a relational database
- [Redis](../redis/overview.en.md) — a different NoSQL model
- [OpenSearch](../opensearch/overview.en.md) — documents and search
- [Database internals](../databases-internals/overview.en.md) — B-trees, replication, MVCC
- [Distributed systems](../distributed-systems/overview.en.md) — consistency and consensus
- [Kafka](../kafka/overview.en.md) — CDC and event streams
- [Glossary](glossary.en.md) — short explanations of the track terms

## Sources

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Aggregation Pipeline](https://www.mongodb.com/docs/manual/core/aggregation-pipeline/)
- [PyMongo documentation](https://pymongo.readthedocs.io/en/stable/)
