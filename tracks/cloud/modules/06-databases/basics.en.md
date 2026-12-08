---
title: "06 · Databases: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-08
---

# 06 · Databases: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What to choose and what the platform gives you.

## Relational services

| Service | What it is |
|---|---|
| Azure SQL Database | a managed database on the SQL Server engine |
| Azure SQL Managed Instance | a near-complete SQL Server instance, for migration |
| Azure Database for PostgreSQL (flexible server) | managed PostgreSQL |

In the vCore model Azure SQL has General Purpose (balanced), Business Critical (low I/O latency) and Hyperscale (large volumes and fast scaling) tiers; there is also the older DTU model. PostgreSQL flexible server can keep a warm standby in another zone with synchronous replication.

## Cosmos DB

Cosmos DB for NoSQL stores JSON documents in containers. The hierarchy is account → database → container → item. Each item has an `id` and a partition key value; together they give the cheapest access, a point read. An item is at most 2 MB.

## What the platform does with backups

Azure SQL Database takes full (weekly), differential (every 12 or 24 hours) and log (about every 10 minutes) backups by itself. Point-in-time restore covers 7 days by default (1 to 35 configurable); long-term retention up to 10 years. A restore creates a **new** database: the application must be repointed, and that is worth rehearsing.

> ⚠️ Check: Retention and schedules follow the Azure SQL Database documentation; no restore was performed.

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [Replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Consistency](../../../system-design/modules/07-consistency-and-cap/overview.en.md)
- [Microsoft SQL Server](../../../mssql/modules/01-mssql-basics/overview.en.md)

## Sources

- [Cosmos DB consistency levels](https://learn.microsoft.com/en-us/azure/cosmos-db/consistency-levels)
- [Request units](https://learn.microsoft.com/en-us/azure/cosmos-db/request-units)
- [Partitioning](https://learn.microsoft.com/en-us/azure/cosmos-db/partitioning-overview)
- [Cosmos DB limits](https://learn.microsoft.com/en-us/azure/cosmos-db/concepts-limits)
- [vCore service tiers](https://learn.microsoft.com/en-us/azure/azure-sql/database/service-tiers-sql-database-vcore)
- [Serverless compute](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-overview)
- [Common connection errors](https://learn.microsoft.com/en-us/azure/azure-sql/database/troubleshoot-common-errors-issues)
- [Automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [PostgreSQL flexible server](https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/overview)
