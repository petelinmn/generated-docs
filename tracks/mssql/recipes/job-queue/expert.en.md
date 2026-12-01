---
title: "A job queue: scale and alternatives"
lang: en
track: mssql
kind: recipe
doc: expert
slug: job-queue
part: 2
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# A job queue: scale and alternatives

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Gotchas

- `READPAST` skips locked rows: processing order is not strictly FIFO.
- Without an index on ready jobs a claim reads and locks more than needed.
- `READPAST` has isolation-level restrictions: with RCSI the `READCOMMITTEDLOCK` hint may be needed, check on your database.
- A table with constant inserts and deletes needs watching for fragmentation and growth.

## When to take a broker

| Sign | Solution |
|---|---|
| jobs are born in the same transaction as data | a table (transactional outbox) |
| many consumers of different kinds, large flow | [Kafka](../../../kafka/overview.en.md) or [RabbitMQ](../../../rabbitmq/overview.en.md) |
| the database's built-in queue | Service Broker |

The advantage of a table: the job and the business change commit atomically.

## Interview questions

**1. How do you avoid giving a job to two workers?**

<details><summary>Answer</summary>

Claim in one statement with `UPDLOCK`.

</details>

**2. Why `READPAST`?**

<details><summary>Answer</summary>

Not to wait on others' rows.

</details>

**3. Why not hold a transaction through processing?**

<details><summary>Answer</summary>

Locks, log growth, connection loss.

</details>

**4. What is a lease?**

<details><summary>Answer</summary>

Temporary ownership with an expiry.

</details>

**5. Is it exactly-once?**

<details><summary>Answer</summary>

No, at least once; idempotency is needed.

</details>

**6. What about a poison job?**

<details><summary>Answer</summary>

Limit attempts and mark it `failed`.

</details>

**7. Trick: is order guaranteed?**

<details><summary>Answer</summary>

No.

</details>

**8. What is an outbox?**

<details><summary>Answer</summary>

Writing a message in the same transaction for later sending.

</details>

**9. What do you monitor?**

<details><summary>Answer</summary>

Queue age and errors.

</details>

**10. Which index is needed?**

<details><summary>Answer</summary>

One filtered to ready jobs.

</details>

## Cheat sheet

- Claim: `UPDLOCK, READPAST, ROWLOCK` + `OUTPUT`.
- Lease and return.
- An idempotent handler.

## Sources

- [Table hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)
- [Service Broker](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-service-broker?view=sql-server-ver16)

## Related materials

- [System design](../../../system-design/overview.en.md)
