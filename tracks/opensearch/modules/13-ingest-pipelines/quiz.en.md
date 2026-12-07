---
title: "Quiz: Ingest pipelines"
lang: en
track: opensearch
kind: module
doc: quiz
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Quiz: Ingest pipelines

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is an ingest pipeline?

- A) A field type
- B) Processors applied to a document before indexing
- C) A queue of searches
- D) A backup

<details><summary>Answer</summary>

**B.** It runs on a node.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to test a pipeline without writing?

- A) `_count`
- B) `_cat`
- C) `_simulate`
- D) `_validate` the index

<details><summary>Answer</summary>

**C.** It returns transformed documents.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 In what order do processors run?

- A) Alphabetically
- B) In parallel
- C) Randomly
- D) In list order

<details><summary>Answer</summary>

**D.** Each sees the previous result.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to choose a pipeline in a request?

- A) With the `pipeline` parameter
- B) The `Host` header
- C) A `_source` field
- D) The index name

<details><summary>Answer</summary>

**A.** Or an index setting.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Grok did not match and there is no `on_failure`. The document:

- A) is queued
- B) is rejected with an error
- C) is written unchanged
- D) is half written

<details><summary>Answer</summary>

**B.** The client gets an error.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A bulk returned HTTP 200. Were all documents written?

- A) Yes if there was a pipeline
- B) No, none
- C) Not necessarily: check `errors` and statuses
- D) Yes

<details><summary>Answer</summary>

**C.** The overall status does not reflect items.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A `pipeline=_none` request to an index with a final_pipeline:

- A) nothing runs
- B) is an error
- C) runs the default
- D) the final one still runs

<details><summary>Answer</summary>

**D.** Final cannot be disabled.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to remove health-check documents?

- A) `drop` with an `if` condition
- B) `remove` the path field
- C) `ignore_failure`
- D) `trim`

<details><summary>Answer</summary>

**A.** `remove` deletes only a field.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The pipeline changed. What of documents written before?

- A) Recomputed at search time
- B) Unchanged without reindexing
- C) Recomputed automatically
- D) Deleted

<details><summary>Answer</summary>

**B.** Processing happens at write time.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is a filtering search pipeline not protection?

- A) It is slow
- B) It is write-only
- C) A client may omit it
- D) The filter does not work

<details><summary>Answer</summary>

**C.** Rights come from roles.
→ [Expert theory](expert.en.md)

</details>
