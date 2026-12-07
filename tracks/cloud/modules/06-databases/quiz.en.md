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
updated: 2026-12-07
---

# Quiz: 06 · Databases

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The cheapest read in Cosmos DB:

- A) Scanning the change feed
- B) Point read
- C) A cross-partition query
- D) `SELECT *`

<details><summary>Answer</summary>

**B.** 1 RU for a 1 KB item.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The Cosmos DB for NoSQL item size limit:

- A) 100 MB
- B) Unlimited
- C) 2 MB
- D) 64 KB

<details><summary>Answer</summary>

**C.** Keep large data in Blob.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Point-in-time restore covers by default:

- A) 1 day
- B) 35 days
- C) 10 years
- D) 7 days

<details><summary>Answer</summary>

**D.** Configurable from 1 to 35.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A "current date" partition key is bad because:

- A) All writes hit one partition
- B) Dates cannot be stored
- C) Too many values
- D) The platform forbids it

<details><summary>Answer</summary>

**A.** A hot partition.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A consistency level where reads cost about twice:

- A) Consistent prefix
- B) Strong
- C) Session
- D) Eventual

<details><summary>Answer</summary>

**B.** Like Bounded staleness.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The first connection to a paused serverless database:

- A) Creates a new database
- B) Connects instantly
- C) Returns an error and wakes the database
- D) Always waits silently

<details><summary>Answer</summary>

**C.** A retry is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The right retry delays for Azure SQL:

- A) No delay
- B) Always 100 ms
- C) Once after an hour
- D) 5 s, then exponential up to 60 s

<details><summary>Answer</summary>

**D.** Do not hammer a busy service.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Atomically change documents in two partitions:

- A) A Cosmos DB transaction cannot do it
- B) A normal transaction
- C) Strong consistency does it
- D) Raise the RUs

<details><summary>Answer</summary>

**A.** Rethink the key or use a saga.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The `COMMIT` outcome is unknown after a drop. Safe:

- A) Assume success
- B) Retry only an idempotent operation
- C) Always retry
- D) Never retry anything

<details><summary>Answer</summary>

**B.** Otherwise a duplicate is possible.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What do automatic backups not guarantee?

- A) That a log exists
- B) That full backups exist
- C) That restore is rehearsed and meets the deadline
- D) That copies are taken

<details><summary>Answer</summary>

**C.** Test the restore.
→ [Expert theory](expert.en.md)

</details>
