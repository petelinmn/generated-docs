---
title: "06 · Databases: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-08
---

# 06 · Databases: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Designing for the platform.

## Connections and identity

- Connect with a [managed identity](../02-identity-and-access/basics.en.md) and Entra ID authentication instead of a password in the connection string.
- Use connection pooling and do not hold one connection for the application's lifetime.
- `CosmosClient` is meant to be a single instance per application.
- Close public access and use a [private endpoint](../05-networking/advanced.en.md).

> ⚠️ Check: These practices are given as common ones and were not verified on the real services.

## Data modelling in Cosmos DB

- List the queries first, then choose the key and the document shape.
- Keep together what is read together (denormalise), but do not let a document grow without bound.
- Transactions are scoped to one logical partition.
- A second access pattern is often served by a copy with another key built from the change feed.
- A hot key is split with a composite value such as `deviceId-day`.

> ⚠️ Check: Transactions, the change feed and composite keys were not exercised.

## AWS and Google Cloud equivalents

| Azure | AWS | Google Cloud |
|---|---|---|
| Azure SQL Database | RDS for SQL Server | Cloud SQL for SQL Server |
| Azure Database for PostgreSQL | RDS for PostgreSQL | Cloud SQL for PostgreSQL |
| Cosmos DB | DynamoDB | Firestore, Bigtable |

The mappings are approximate: consistency, key and billing models differ.

## Interview questions

<details><summary>1. Managed Instance versus SQL Database?</summary>

It is a near-complete SQL Server instance.

→ [basics](basics.en.md#relational-services)

</details>

<details><summary>2. What is a point read?</summary>

A read by `id` and partition key.

→ [basics](basics.en.md#cosmos-db)

</details>

<details><summary>3. Where does Azure SQL restore to?</summary>

A new database.

→ [basics](basics.en.md#what-the-platform-does-with-backups)

</details>

<details><summary>4. Signs of a good partition key?</summary>

Many values and even load.

→ [advanced](advanced.en.md#the-partition-key)

</details>

<details><summary>5. Can the partition key be changed?</summary>

Only by moving to a new container.

→ [advanced](advanced.en.md#the-partition-key)

</details>

<details><summary>6. Why is a query without the key expensive?</summary>

It visits every partition.

→ [advanced](advanced.en.md#request-units)

</details>

<details><summary>7. What does Session guarantee?</summary>

A client sees its own writes.

→ [advanced](advanced.en.md#consistency-levels)

</details>

<details><summary>8. What does `40613` mean?</summary>

The database is temporarily unavailable; retry.

→ [advanced](advanced.en.md#transient-errors)

</details>

<details><summary>9. What is the scope of Cosmos DB transactions?</summary>

One logical partition.

→ [expert](expert.en.md#data-modelling-in-cosmos-db)

</details>

<details><summary>10. How to connect without a password?</summary>

Managed identity with Entra ID.

→ [expert](expert.en.md#connections-and-identity)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
