---
title: "Project: order service"
lang: en
track: mssql
kind: project
doc: overview
slug: order-service
part: 2
tags: [mssql,order-service,transactions,indexes,execution-plan]
versions: "SQL Server 2022 (16.x), .NET 11"
status: draft
updated: 2026-12-01
---

# Project: order service

🌐 [Русский](overview.ru.md) · **English**

> A database and a small .NET order service: a schema, checkout without overselling, fast queries and a minimum of operations.

**Uses modules:** [03 · DDL](../../modules/03-data-modeling-ddl/overview.en.md), [05 · Indexes](../../modules/05-indexes/overview.en.md), [06 · Transactions](../../modules/06-transactions/overview.en.md), [09 · Plans](../../modules/09-performance-plans/overview.en.md), [12 · Backups](../../modules/12-backups-and-recovery/overview.en.md), [Dapper](../../libraries/dapper/overview.en.md), [Job queue](../../recipes/job-queue/overview.en.md)
**Time:** ~12 h

## Requirements

### Mandatory

- Tables for products, stock, orders and lines with keys and constraints.
- Checkout in one transaction: stock never goes negative under concurrent requests.
- Idempotency by a request key.
- A customer's order list with keyset pagination.
- Outbox: an order event in the same transaction and a worker that takes it.
- The schema changes through numbered scripts.

### Extra

- Row-Level Security per customer.
- A report on columnstore.
- Backup and point-in-time restore written up as a procedure.

## Architecture

```mermaid
flowchart LR
  API[".NET API"] --> DB[("SQL Server")]
  DB --> O["outbox table"]
  W["worker"] --> O
```

## Stages

1. Schema and migration scripts.
2. Checkout and a concurrency test.
3. Pagination and indexes, measuring logical reads.
4. Outbox and a worker.
5. Backups and restore.

## Definition of done

- A test with 100 concurrent orders for 10 units gives exactly 10 successes.
- Repeating a request with the same key creates no second order.
- Plans and read counts are attached for the main queries.
- A README with running in Docker.

## Hints

<details><summary>Stuck on stage 2</summary>

`UPDATE ... SET qty -= @n WHERE id = @id AND qty >= @n` and check the row count.

</details>

<details><summary>Stuck on stage 4</summary>

Claim records with `UPDLOCK, READPAST` and make the receiver idempotent.

</details>

## Related materials

- [Payment system](../../../system-design/recipes/payment-system/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
