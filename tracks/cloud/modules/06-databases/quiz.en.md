---
title: "Quiz: 06 · Databases"
lang: en
track: cloud
kind: module
doc: quiz
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: 06 · Databases

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The default choice for transactional relational data:

- A) A cache
- B) A relational database
- C) Blob Storage
- D) A queue

<details><summary>Answer</summary>

**B.** Relations and transactions are its strength.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The cheapest read in Cosmos DB:

- A) `SELECT *`
- B) Scanning the change feed
- C) Point read
- D) A cross-partition query

<details><summary>Answer</summary>

**C.** 1 RU for a 1 KB item.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The Cosmos DB for NoSQL item size limit:

- A) 64 KB
- B) 100 MB
- C) Unlimited
- D) 2 MB

<details><summary>Answer</summary>

**D.** Keep large data in Blob.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Point-in-time restore covers by default:

- A) 7 days
- B) 1 day
- C) 35 days
- D) 10 years

<details><summary>Answer</summary>

**A.** Configurable from 1 to 35.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A "current date" partition key is bad because:

- A) The platform forbids it
- B) All writes hit one partition
- C) Dates cannot be stored
- D) Too many values

<details><summary>Answer</summary>

**B.** A hot partition.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A consistency level where reads cost about twice:

- A) Eventual
- B) Consistent prefix
- C) Strong
- D) Session

<details><summary>Answer</summary>

**C.** Like Bounded staleness.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The first connection to a paused serverless database:

- A) Always waits silently
- B) Creates a new database
- C) Connects instantly
- D) Returns an error and wakes the database

<details><summary>Answer</summary>

**D.** A retry is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The right retry delays for Azure SQL:

- A) 5 s, then exponential up to 60 s
- B) No delay
- C) Always 100 ms
- D) Once after an hour

<details><summary>Answer</summary>

**A.** Do not hammer a busy service.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Atomically change documents in two partitions:

- A) Raise the RUs
- B) A Cosmos DB transaction cannot do it
- C) A normal transaction
- D) Strong consistency does it

<details><summary>Answer</summary>

**B.** Rethink the key or use a saga.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The `COMMIT` outcome is unknown after a drop. Safe:

- A) Never retry anything
- B) Assume success
- C) Retry only an idempotent operation
- D) Always retry

<details><summary>Answer</summary>

**C.** Otherwise a duplicate is possible.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What do automatic backups not guarantee?

- A) That copies are taken
- B) That a log exists
- C) That full backups exist
- D) That restore is rehearsed and meets the deadline

<details><summary>Answer</summary>

**D.** Test the restore.
→ [Expert theory](expert.en.md)

</details>
