---
title: "Quiz: the document model"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
status: draft
updated: 2026-12-16
---

# Quiz: the document model

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What corresponds to a table row?

- A) A document
- B) A collection
- C) A database
- D) An index

<details><summary>Answer</summary>

**A.** One object.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens if `_id` is not given?

- A) It is 0
- B) An `ObjectId` is added
- C) An error
- D) The field stays empty

<details><summary>Answer</summary>

**B.** The driver or server creates it.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 May documents of a collection differ in fields?

- A) Only with an index
- B) Only in Atlas
- C) Yes
- D) No

<details><summary>Answer</summary>

**C.** The schema is flexible.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 The storage format?

- A) XML
- B) CSV
- C) Parquet
- D) BSON

<details><summary>Answer</summary>

**D.** Binary JSON with types.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 The duplicate key error code?

- A) 11000
- B) 404
- C) 1
- D) 50

<details><summary>Answer</summary>

**A.** E11000.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 The type for money?

- A) `bool`
- B) `decimal`
- C) `double`
- D) `string`

<details><summary>Answer</summary>

**B.** Exact decimal arithmetic.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `{x: null}` find?

- A) Only missing
- B) Nothing
- C) Where `x` is null or missing
- D) Only null

<details><summary>Answer</summary>

**C.** `$exists` distinguishes.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is in the first 4 bytes of ObjectId?

- A) The database name
- B) A counter
- C) An IP
- D) Time

<details><summary>Answer</summary>

**D.** Seconds since 1970.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Are `{a:1,b:2}` and `{b:2,a:1}` equal as values?

- A) No
- B) Yes
- C) Only with an index
- D) Only in `$in`

<details><summary>Answer</summary>

**A.** Field order counts.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 The maximum document size?

- A) Unlimited
- B) 16 MiB
- C) 1 MiB
- D) 4 GiB

<details><summary>Answer</summary>

**B.** A hard limit.
→ [Expert](expert.en.md)

</details>
