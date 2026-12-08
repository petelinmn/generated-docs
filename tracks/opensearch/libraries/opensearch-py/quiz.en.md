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
updated: 2026-12-08
---

# Quiz: opensearch-py

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `client.get` do for a missing document?

- A) `False`
- B) Raises `NotFoundError`
- C) Returns `None`
- D) An empty dict

<details><summary>Answer</summary>

**B.** Status 404 becomes an exception.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `client.create` do with an existing `_id`?

- A) Creates a copy
- B) Silently skips
- C) Raises `ConflictError`
- D) Overwrites

<details><summary>Answer</summary>

**C.** `create` only creates.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How many documents does a search without `size` return?

- A) All
- B) 100
- C) 10000
- D) Up to 10

<details><summary>Answer</summary>

**D.** The default is 10.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How are request bodies given?

- A) As dictionaries
- B) SQL
- C) XML
- D) Only DSL classes

<details><summary>Answer</summary>

**A.** It is the same JSON.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `helpers.bulk` do when one document fails, by default?

- A) Ignores it
- B) Raises `BulkIndexError`
- C) Returns `False`
- D) Rolls the batch back

<details><summary>Answer</summary>

**B.** `raise_on_error=True`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happens if the `parallel_bulk` result is never read?

- A) An error
- B) Half is written
- C) Nothing is written
- D) It writes in the background

<details><summary>Answer</summary>

**C.** The generator is lazy.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why set `_id` when loading?

- A) Otherwise it fails
- B) Search gets twice as fast
- C) It enables compression
- D) A retry creates no duplicates

<details><summary>Answer</summary>

**D.** Idempotency.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What to change for a threaded application?

- A) `pool_maxsize`
- B) `chunk_size`
- C) `scroll`
- D) `ignore`

<details><summary>Answer</summary>

**A.** Otherwise connections are re-created.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `retry_on_timeout=True` risky?

- A) It is not
- B) A write may apply twice
- C) It disables TLS
- D) It shrinks the pool

<details><summary>Answer</summary>

**B.** The server may have done it already.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Can `Document.init` change a field's type?

- A) Only for numbers
- B) Yes, with `refresh`
- C) No, a new index is needed
- D) Yes

<details><summary>Answer</summary>

**C.** An existing field mapping is fixed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why is the sync client bad in asyncio?

- A) It cannot do JSON
- B) It has no bulk
- C) It needs Linux
- D) It blocks the event loop

<details><summary>Answer</summary>

**D.** Its calls are not awaitable.
→ [Expert theory](expert.en.md)

</details>
