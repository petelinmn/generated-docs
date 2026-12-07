---
title: "06 · Databases"
lang: en
track: cloud
kind: module
doc: overview
slug: 06-databases
part: 2
levels: [1, 2, 3, 4]
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-04
---

# 06 · Databases

🌐 [Русский](overview.ru.md) · **English**

> A managed database in Azure takes installation, patching and backups off your hands, but not the design of schemas, keys and queries.

## In short

The three main options are Azure SQL Database, Azure Database for PostgreSQL and Cosmos DB. The real services were not run here: behaviour follows the documentation, and the code consists of models showing the effect of key distribution and retries.

## Key ideas

- A relational database is the default; NoSQL fits known access patterns.
- In Cosmos DB the partition key decides scalability and cannot be changed in place.
- Everything in Cosmos DB costs request units.
- Transient errors are normal in the cloud: retry with backoff.
- A backup is unproven until you have restored from it.

## Minimal example

```console
$ az sql db create -g learn --server learn-sql -n shop --compute-model Serverless --edition GeneralPurpose
$ az cosmosdb sql container create -g learn -a learn-cosmos -d shop -n orders --partition-key-path /customerId
```

## When to use and when not

| Need | Service |
|---|---|
| Transactions, relations, T-SQL | Azure SQL Database |
| The PostgreSQL ecosystem | Azure Database for PostgreSQL |
| Global distribution, low-latency keyed reads | Cosmos DB |
| A cache | Azure Managed Redis |
| Full control of the DBMS | a database on a virtual machine |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | choosing a service, Azure SQL, PostgreSQL, Cosmos DB |
| [2. Advanced theory](advanced.en.md) | partition keys, request units, consistency, transient errors |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 06-databases level 5` |
| 6. Tests | not created yet — `/learn cloud 06-databases level 6` |

## Related materials

- [04 · Storage](../../modules/04-storage/overview.en.md)
- [Replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Consistency](../../../system-design/modules/07-consistency-and-cap/overview.en.md)
- [Microsoft SQL Server](../../../mssql/modules/01-mssql-basics/overview.en.md)
- [Cloud: messaging](../07-messaging/overview.en.md)
