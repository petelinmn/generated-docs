---
title: "Quiz: integrations"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Quiz: integrations

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `SELECT … FROM s3(…)` do?

a) loads the file into a table
b) reads the object in place
c) creates an `S3` engine

<details><summary>Answer</summary>

**b.** Nothing is stored.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where do you look at data that came from Kafka?

a) in the `Kafka` table
b) in the target table of the view
c) in `system.kafka_consumers`

<details><summary>Answer</summary>

**b.** The queue is only consumed; the system table holds consumer state.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does an `INSERT` into a `Kafka` engine table do?

a) fails
b) produces messages to the topic
c) writes to a local buffer

<details><summary>Answer</summary>

**b.** The table can be a producer too.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How do you read a public S3 bucket without keys?

a) write `NOSIGN` instead of keys
b) write nothing: the server uses its own keys
c) give the user an empty password

<details><summary>Answer</summary>

**a.** By default queries may not use the server's own credentials.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which part of `WHERE id > 5 AND name LIKE 'A%' ORDER BY id LIMIT 10` through `postgresql()` runs in PostgreSQL?

a) everything
b) `id > 5`
c) `ORDER BY` and `LIMIT`

<details><summary>Answer</summary>

**b.** Simple comparisons are sent; ClickHouse does the rest.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A failure happens after the block is inserted but before the offset commit. What follows?

a) messages are lost
b) the block is read again
c) the pipeline is removed

<details><summary>Answer</summary>

**b.** Hence the need to tolerate repeats.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the mistake: to change a target table, one of the two views of a queue was detached.

<details><summary>Answer</summary>

The other view keeps consuming and committing, so the detached one misses those messages. Detach all of them.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is true of the `ordered` mode of `S3Queue`? (several)

a) keeps less in Keeper
b) can skip a file with a smaller name
c) remembers every file
d) needs growing names

<details><summary>Answer</summary>

**a, b, d.** It is `unordered` that remembers every file.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A Kafka pipeline stopped loading and `system.kafka_consumers` shows a parse error. What happened and how do you fix it?

<details><summary>Answer</summary>

A bad message is read over and over. Detach the views and recreate the queue with `kafka_handle_error_mode = 'stream'` and an error table (or temporarily `kafka_skip_broken_messages`).
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: order events go through Kafka, the customer directory lives in PostgreSQL, and a partner drops files into S3 daily. Design the ingestion.

<details><summary>Key points of a good answer</summary>

- Events: `Kafka` → MV → `ReplacingMergeTree`, with origin columns and an error table.
- Customers: a dictionary from PostgreSQL with `LIFETIME`.
- Files: `S3Queue` (`unordered` if names do not grow) or a scheduled `INSERT SELECT FROM s3`.
- Secrets in named collections, lag and error monitoring.

→ [Expert](expert.en.md)

</details>
