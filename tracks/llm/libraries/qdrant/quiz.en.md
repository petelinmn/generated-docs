---
title: "Quiz: Qdrant"
lang: en
track: llm
kind: library
doc: quiz
slug: qdrant
part: 2
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Quiz: Qdrant

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is set when creating a collection?

- A) A mandatory payload schema
- B) The dimension and metric
- C) The list of all documents
- D) The embedding model

<details><summary>Answer</summary>

**B.** Qdrant does not know the model.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a payload?

- A) Only the HTTP body
- B) An index
- C) Arbitrary data of a point
- D) The vector itself

<details><summary>Answer</summary>

**C.** JSON next to the vector.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Who computes embeddings in the basic scenario?

- A) Qdrant always, from text
- B) The HNSW index
- C) A browser client
- D) Your application

<details><summary>Answer</summary>

**D.** Vectors are sent to the database.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `:memory:` for?

- A) Learning and tests without a server
- B) A production cluster
- C) Backups
- D) Speeding up a server

<details><summary>Answer</summary>

**A.** Data dies with the process.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 An `upsert` with a one-field payload. What of the old fields?

- A) An error
- B) Gone
- C) Kept
- D) Merged

<details><summary>Answer</summary>

**B.** Use `set_payload` to change a part.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A user must not see others' documents. Where is the filter?

- A) A model instruction
- B) A score threshold
- C) The application server adds it to every query
- D) The client sends a trusted filter

<details><summary>Answer</summary>

**C.** Rights cannot be left to the client.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why RRF rather than summing scores?

- A) RRF is always more accurate
- B) Summing is technically impossible
- C) It indexes faster
- D) Scores of different searches are not comparable

<details><summary>Answer</summary>

**D.** Only ranks are used.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to walk a whole collection?

- A) `scroll` with an offset
- B) `query_points` with a huge limit, always
- C) `count`
- D) `delete`

<details><summary>Answer</summary>

**A.** `scroll` pages by id.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The model was replaced by one of the same dimension. What happens?

- A) Same as before
- B) No errors, meaningless results
- C) A dimension error
- D) Automatic reindexing

<details><summary>Answer</summary>

**B.** The spaces differ.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Approximate search misses a known point. What to check?

- A) Change the id
- B) Restart the client
- C) Compare with exact search and raise `hnsw_ef`
- D) Delete the payload

<details><summary>Answer</summary>

**C.** It separates an index problem from an embedding one.
→ [Expert theory](expert.en.md)

</details>
