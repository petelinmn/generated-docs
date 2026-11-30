---
title: "Project: inventory service"
lang: en
track: postgresql
kind: project
doc: overview
slug: inventory-service
part: 2
tags: [inventory,transactions,schema-design,backup]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Project: inventory service

🌐 [Русский](overview.ru.md) · **English**

> We build a PostgreSQL service that tracks goods in warehouses: a schema, queries, transactions that never make stock negative, and a verified restore from backup.

**Uses modules:** [03 · DDL](../../modules/03-data-modeling-ddl/overview.en.md), [04 · Joins](../../modules/04-joins-and-subqueries/overview.en.md), [05 · Indexes](../../modules/05-indexes/overview.en.md), [06 · Transactions](../../modules/06-transactions/overview.en.md), [12 · Backups](../../modules/12-backups-and-recovery/overview.en.md)
**Time:** ~12 h

## Requirements

### Mandatory

- Products, warehouses, stock levels and a movement journal (receipt, issue, transfer).
- Stock can never go negative, and the database guarantees it.
- A transfer is atomic and safe under concurrent calls.
- A repeated request with the same idempotency key is not applied twice.
- Reports: stock by warehouse, products below minimum, a paginated product history.
- Migrations in the repository; an application role that cannot change the schema.
- A backup script and a restore script with verification.

### Extra

- A movement event through a [transactional outbox](../../recipes/outbox/overview.en.md).
- [Partitioning](../../modules/10-partitioning/overview.en.md) of the journal by month.
- A replica for reports.

## Architecture

```mermaid
flowchart LR
  C["CLI or HTTP API"] --> S["service layer"]
  S --> DB[("PostgreSQL")]
  DB --> B["pg_dump backups"]
  DB --> O["outbox relay (extra)"]
```

## Stages

1. Schema and constraints, test data.
2. Receipt and issue in a transaction.
3. Transfer and a concurrency test.
4. Idempotency.
5. Reports, indexes and plan checks.
6. Roles, migrations, backup and restore.

## Definition of done

- Tests pass, including the concurrent one: total stock is preserved and none is negative.
- `EXPLAIN` of the reports shows no needless full scans on a large data set.
- A restore from backup has been done and compared.
- A README with run instructions.

## Hints

<details><summary>Stuck on stage 1</summary>

Stock is a table with primary key `(warehouse_id, product_id)` and `CHECK (quantity >= 0)`.

</details>

<details><summary>Stuck on stage 3</summary>

Lock stock rows in the same order so that opposite transfers cannot deadlock.

</details>

<details><summary>Stuck on stage 4</summary>

A unique idempotency key in an operations table and `ON CONFLICT DO NOTHING` in the same transaction.

</details>

## Solution

Your code goes to [src/](src/).
