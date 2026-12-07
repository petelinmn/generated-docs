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
updated: 2026-12-07
---

# Quiz: Log analytics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What aggregates events into time intervals?

- A) `filter`
- B) `date_histogram`
- C) `terms`
- D) `percentiles`

<details><summary>Answer</summary>

**B.** `terms` groups by value.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How are logs older than 14 days removed?

- A) A document TTL
- B) A node restart
- C) ISM drops old indices
- D) An hourly `_delete_by_query`

<details><summary>Answer</summary>

**C.** Dropping an index is cheap.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Field type for `service` when aggregating:

- A) `text`
- B) `date`
- C) `flat_object`
- D) `keyword`

<details><summary>Answer</summary>

**D.** Whole values are needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Average 150 ms, p99 900 ms. What does it say?

- A) Some requests are very slow
- B) All requests take 150 ms
- C) A calculation error
- D) 99% take 900 ms

<details><summary>Answer</summary>

**A.** It is the tail.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A line fails to parse and there is no `on_failure`. What happens?

- A) It is retried later
- B) The document is rejected
- C) It is stored as is
- D) The pipeline is disabled

<details><summary>Answer</summary>

**B.** The client gets an error.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `default_pipeline` was set only with `put_settings`. After a rollover?

- A) The rollover fails
- B) The pipeline is deleted
- C) The new backing index has no pipeline
- D) The setting is copied

<details><summary>Answer</summary>

**C.** A new index comes from the template.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a rollover with an unmet condition do?

- A) Rolls over anyway
- B) Returns an error
- C) Deletes the index
- D) Nothing: `rolled_over: false`

<details><summary>Answer</summary>

**D.** Conditions must hold.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When do ISM transitions fire?

- A) At periodic checks
- B) Instantly
- C) Only manually
- D) On every search

<details><summary>Answer</summary>

**A.** The ISM job runs on a schedule.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why `flat_object` for context?

- A) Gives numeric ranges
- B) It keeps the mapping small
- C) Speeds up full-text search
- D) Encrypts values

<details><summary>Answer</summary>

**B.** All keys live in one field.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 100 GB of logs a day, one replica, 14 days. Rough disk usage?

- A) Exactly 1.4 TB always
- B) 30 TB
- C) About 3 TB
- D) 100 GB

<details><summary>Answer</summary>

**C.** Primaries and replicas for 14 days plus overhead.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 The cluster is down for 10 minutes. What should happen to the logs?

- A) The application blocks
- B) Losing them is fine
- C) The app restarts
- D) The agent buffers and resends

<details><summary>Answer</summary>

**D.** Delivery is decoupled from the app.
→ [Expert theory](expert.en.md)

</details>
