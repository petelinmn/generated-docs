---
title: "Quiz: Log analytics"
lang: en
track: opensearch
kind: recipe
doc: quiz
slug: log-analytics
part: 2
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Quiz: Log analytics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which field is mandatory in a data stream?

- A) `level`
- B) `@timestamp`
- C) `id`
- D) `message`

<details><summary>Answer</summary>

**B.** The stream is organised by it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What aggregates events into time intervals?

- A) `percentiles`
- B) `filter`
- C) `date_histogram`
- D) `terms`

<details><summary>Answer</summary>

**C.** `terms` groups by value.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How are logs older than 14 days removed?

- A) An hourly `_delete_by_query`
- B) A document TTL
- C) A node restart
- D) ISM drops old indices

<details><summary>Answer</summary>

**D.** Dropping an index is cheap.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Field type for `service` when aggregating:

- A) `keyword`
- B) `text`
- C) `date`
- D) `flat_object`

<details><summary>Answer</summary>

**A.** Whole values are needed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Average 150 ms, p99 900 ms. What does it say?

- A) 99% take 900 ms
- B) Some requests are very slow
- C) All requests take 150 ms
- D) A calculation error

<details><summary>Answer</summary>

**B.** It is the tail.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A line fails to parse and there is no `on_failure`. What happens?

- A) The pipeline is disabled
- B) It is retried later
- C) The document is rejected
- D) It is stored as is

<details><summary>Answer</summary>

**C.** The client gets an error.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `default_pipeline` was set only with `put_settings`. After a rollover?

- A) The setting is copied
- B) The rollover fails
- C) The pipeline is deleted
- D) The new backing index has no pipeline

<details><summary>Answer</summary>

**D.** A new index comes from the template.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does a rollover with an unmet condition do?

- A) Nothing: `rolled_over: false`
- B) Rolls over anyway
- C) Returns an error
- D) Deletes the index

<details><summary>Answer</summary>

**A.** Conditions must hold.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 When do ISM transitions fire?

- A) On every search
- B) At periodic checks
- C) Instantly
- D) Only manually

<details><summary>Answer</summary>

**B.** The ISM job runs on a schedule.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why `flat_object` for context?

- A) Encrypts values
- B) Gives numeric ranges
- C) It keeps the mapping small
- D) Speeds up full-text search

<details><summary>Answer</summary>

**C.** All keys live in one field.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 100 GB of logs a day, one replica, 14 days. Rough disk usage?

- A) 100 GB
- B) Exactly 1.4 TB always
- C) 30 TB
- D) About 3 TB

<details><summary>Answer</summary>

**D.** Primaries and replicas for 14 days plus overhead.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 The cluster is down for 10 minutes. What should happen to the logs?

- A) The agent buffers and resends
- B) The application blocks
- C) Losing them is fine
- D) The app restarts

<details><summary>Answer</summary>

**A.** Delivery is decoupled from the app.
→ [Expert theory](expert.en.md)

</details>
