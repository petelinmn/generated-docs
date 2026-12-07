---
title: "Quiz: opensearch-py"
lang: en
track: opensearch
kind: library
doc: quiz
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Quiz: opensearch-py

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `client.create` do with an existing `_id`?

- A) Silently skips
- B) Raises `ConflictError`
- C) Overwrites
- D) Creates a copy

<details><summary>Answer</summary>

**B.** `create` only creates.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How many documents does a search without `size` return?

- A) 100
- B) 10000
- C) Up to 10
- D) All

<details><summary>Answer</summary>

**C.** The default is 10.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How are request bodies given?

- A) SQL
- B) XML
- C) Only DSL classes
- D) As dictionaries

<details><summary>Answer</summary>

**D.** It is the same JSON.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What does `helpers.bulk` do when one document fails, by default?

- A) Raises `BulkIndexError`
- B) Returns `False`
- C) Rolls the batch back
- D) Ignores it

<details><summary>Answer</summary>

**A.** `raise_on_error=True`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What happens if the `parallel_bulk` result is never read?

- A) Half is written
- B) Nothing is written
- C) It writes in the background
- D) An error

<details><summary>Answer</summary>

**B.** The generator is lazy.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why set `_id` when loading?

- A) Search gets twice as fast
- B) It enables compression
- C) A retry creates no duplicates
- D) Otherwise it fails

<details><summary>Answer</summary>

**C.** Idempotency.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What to change for a threaded application?

- A) `chunk_size`
- B) `scroll`
- C) `ignore`
- D) `pool_maxsize`

<details><summary>Answer</summary>

**D.** Otherwise connections are re-created.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Why is `retry_on_timeout=True` risky?

- A) A write may apply twice
- B) It disables TLS
- C) It shrinks the pool
- D) It is not

<details><summary>Answer</summary>

**A.** The server may have done it already.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Can `Document.init` change a field's type?

- A) Yes, with `refresh`
- B) No, a new index is needed
- C) Yes
- D) Only for numbers

<details><summary>Answer</summary>

**B.** An existing field mapping is fixed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is the sync client bad in asyncio?

- A) It has no bulk
- B) It needs Linux
- C) It blocks the event loop
- D) It cannot do JSON

<details><summary>Answer</summary>

**C.** Its calls are not awaitable.
→ [Expert theory](expert.en.md)

</details>
