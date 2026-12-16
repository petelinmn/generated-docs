---
title: "Quiz: search and time series"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
status: draft
updated: 2026-12-16
---

# Quiz: search and time series

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is required for a time series?

- A) `expireAfterSeconds`
- B) A manual `_id`
- C) `timeField`
- D) `metaField`

<details><summary>Answer</summary>

**C.** The measurement time.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is put into buckets?

- A) All collections
- B) Indexes
- C) Users
- D) Points of one source for a period

<details><summary>Answer</summary>

**D.** And compressed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which index for `$text`?

- A) text
- B) hashed
- C) TTL
- D) 2dsphere

<details><summary>Answer</summary>

**A.** One per collection.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to exclude a word in `$search`?

- A) `~`
- B) `-word`
- C) `!word`
- D) `not:`

<details><summary>Answer</summary>

**B.** A minus.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `weights` do?

- A) Sets TTL
- B) Shards
- C) Changes the importance of fields
- D) Speeds writes

<details><summary>Answer</summary>

**C.** The title matters more.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to search a phrase?

- A) With `+`
- B) Always a regex
- C) It cannot be done
- D) In quotes

<details><summary>Answer</summary>

**D.** `"replica sets"`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where does `$vectorSearch` work?

- A) Where there is mongot (Atlas)
- B) In any mongod
- C) Only in mongosh
- D) In the driver

<details><summary>Answer</summary>

**A.** A separate process.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is a high cardinality `metaField` bad?

- A) No TTL
- B) Many small buckets
- C) An insert error
- D) No indexes

<details><summary>Answer</summary>

**B.** Compression is lost.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where may `$text` stand in a pipeline?

- A) After `$group`
- B) Only at the end
- C) In the first `$match` stage
- D) Anywhere

<details><summary>Answer</summary>

**C.** A server limit.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What can the built-in text search not do?

- A) Phrases
- B) Weights
- C) Exclusions
- D) Typos and autocomplete

<details><summary>Answer</summary>

**D.** That is Atlas Search.
→ [Expert](expert.en.md)

</details>
