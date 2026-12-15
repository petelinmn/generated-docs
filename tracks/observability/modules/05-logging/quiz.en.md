---
title: "Quiz: Logging"
lang: en
track: observability
kind: module
doc: quiz
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Quiz: Logging

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does Loki index?

- A) All record text
- B) Stream labels
- C) Only time
- D) Only levels

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 In which format are logs best written?

<details><summary>Answer</summary>

Structured (JSON, one object per line) on stdout.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a successful `push` to Loki return?

- A) 200 and a body
- B) 204
- C) 404
- D) 500

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `|= "failed"` do?

<details><summary>Answer</summary>

It keeps lines that contain the text `failed`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `| json` do?

- A) Turns output into JSON
- B) Parses a JSON line and makes the fields query labels
- C) Compresses records
- D) Removes labels

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why must `order_id` not be a label?

<details><summary>Answer</summary>

Each value creates a new stream: a cardinality explosion.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you get the number of records by level?

- A) `count({...})`
- B) `sum by (level) (count_over_time({service="api"} | json [10m]))`
- C) `rate(level)`
- D) You cannot

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you find all records of one request?

<details><summary>Answer</summary>

Filter on a field: `| json | trace_id="aaa2"`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is `unwrap` for?

<details><summary>Answer</summary>

It takes a number from a record's field for functions like `avg_over_time`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Which queries are expensive in Loki?

<details><summary>Answer</summary>

Metric queries from logs and text search over a wide selector: they read the chunks' content.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does a query with the selector of a nonexistent stream return?

- A) An error
- B) An empty result
- C) All records
- D) A timeout

<details><summary>Answer</summary>

**B.**
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why did `avg_over_time(... | json | unwrap f [10m])` return one value per record?

<details><summary>Answer</summary>

The fields after `| json` became labels and each unique combination forms its own series. Aggregate (`avg(...)` or `by (service)`).
→ [Expert](expert.en.md)

</details>

## 13. 🔴 How does Loki differ from OpenSearch?

<details><summary>Answer</summary>

Loki indexes only labels (cheap, search by scanning); OpenSearch has a full-text index (faster and richer, but costlier).
→ [Expert](expert.en.md)

</details>
