---
title: "Quiz: pgvector"
lang: en
track: llm
kind: library
doc: quiz
slug: pgvector
part: 2
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# Quiz: pgvector

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to enable pgvector?

- A) It works with no action
- B) `CREATE EXTENSION vector`
- C) `CREATE DATABASE vector`
- D) `ALTER SYSTEM vector`

<details><summary>Answer</summary>

**B.** The extension is enabled per database.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A smaller `<=>` value means:

- A) an error
- B) nothing
- C) closer
- D) farther

<details><summary>Answer</summary>

**C.** It is a distance.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens without an index?

- A) An error
- B) Approximate search
- C) An empty result
- D) Exact search by full scan

<details><summary>Answer</summary>

**D.** Slow at scale.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where is the dimension set?

- A) In the column type `vector(n)`
- B) In the query
- C) In `postgresql.conf`
- D) In the client

<details><summary>Answer</summary>

**A.** Another length is an error.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The index uses `vector_l2_ops`, the query `<=>`. What happens?

- A) L2 results
- B) The index is not used
- C) It is used
- D) An error

<details><summary>Answer</summary>

**B.** The operator class must match.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 200 rows match the filter but `LIMIT 10` returned 1. Why?

- A) `ANALYZE` is required
- B) A driver bug
- C) Filtering after the approximate index
- D) Data corruption

<details><summary>Answer</summary>

**C.** Iterative scan helps.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to raise HNSW accuracy without rebuilding?

- A) Raise `LIMIT` 100-fold
- B) Drop the index forever
- C) Change `m` in the session
- D) Raise `hnsw.ef_search`

<details><summary>Answer</summary>

**D.** `m` needs a rebuild.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why is pgvector convenient for access control?

- A) The same roles, WHERE and RLS as for data
- B) Rights are stored in the vector
- C) The model filters itself
- D) It is not

<details><summary>Answer</summary>

**A.** They are ordinary tables.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 3072-dimension embeddings need HNSW. What to do?

- A) Impossible
- B) Use `halfvec` or reduce the dimension
- C) A plain `vector`
- D) IVFFlat on `vector` without limits

<details><summary>Answer</summary>

**B.** The `vector` index limit is 2000.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `ORDER BY 1 - (embedding <=> $1) DESC LIMIT 5` is slow. Why?

- A) A `$2` is needed
- B) Cosine cannot be indexed
- C) The expression does not match the index
- D) `LIMIT` is small

<details><summary>Answer</summary>

**C.** Order ascending by the operator.
→ [Expert theory](expert.en.md)

</details>
