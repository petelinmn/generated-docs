---
title: "Quiz: loading data"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: loading data

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is best for 100,000 rows?

a) 100 000 запросов по строке / 100,000 single-row requests
b) один или несколько крупных пакетов / one or a few large batches
c) 1000 запросов по 100 строк параллельно / 1000 parallel requests of 100 rows

<details><summary>Answer</summary>

**b.** Fewer parts and less overhead. Asynchronous inserts soften small requests, but they remain costlier.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```sql
CREATE TABLE q (a UInt8, b UInt8) ENGINE = MergeTree ORDER BY a;
INSERT INTO q SELECT 1 AS b, 2 AS a;
SELECT a, b FROM q;
```

<details><summary>Answer</summary>

`1` and `2`: columns are matched by position, aliases are ignored.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the client get from an insert of invalid data with `wait_for_async_insert = 0`?

a) ошибку разбора / a parsing error
b) успех / success
c) таймаут / a timeout

<details><summary>Answer</summary>

**b.** Parsing happens at flush time, after the response.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens by default to an extra field in `JSONEachRow`?

a) ошибка / an error
b) пропускается / it is skipped
c) создаётся колонка / a column is created

<details><summary>Answer</summary>

**b.** `input_format_skip_unknown_fields = 1`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 An `INSERT SELECT` of a billion rows failed midway. What is in the table?

a) ничего / nothing
b) уже записанные блоки / the blocks already written
c) все строки / all rows

<details><summary>Answer</summary>

**b.** A block is atomic, not the whole query.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is needed for deduplication in a plain `MergeTree`?

a) ничего, включена / nothing, it is on
b) первичный ключ / a primary key
c) `non_replicated_deduplication_window`

<details><summary>Answer</summary>

**c.** The window is 0 by default. A primary key does not enforce uniqueness.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: on retry the application recomputes the `inserted_at = now()` column of a batch.

<details><summary>Answer</summary>

The block content changes, the hash differs, and the retry is written as a duplicate. Fix the values when the batch is built, or pass a token.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Two different batches are sent with the same `insert_deduplication_token`. What is written?

a) оба / both
b) только первый / only the first
c) только второй / only the second

<details><summary>Answer</summary>

**b.** The token defines the identity of a batch.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why did `SETTINGS insert_deduplicate = 0` not keep two identical batches?

<details><summary>Answer</summary>

In 26.8 `deduplicate_insert = enable` is in charge and overrides it. Use `deduplicate_insert = 'disable'`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: design loading from Kafka into ClickHouse so that reprocessing yields no duplicates.

<details><summary>Key points of a good answer</summary>

- A batch is defined by a partition offset range, and the deduplication token is derived from it.
- The same range always yields the same block and row order.
- Offsets are committed only after the insert is acknowledged (`wait_for_async_insert = 1`).
- The deduplication window exceeds the possible replay depth.
- For duplicates beyond the window: an event identifier plus `ReplacingMergeTree` or aggregation on read.

→ [Expert](expert.en.md)

</details>
