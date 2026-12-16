---
title: "Quiz: indexes"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
status: draft
updated: 2026-12-16
---

# Quiz: indexes

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `COLLSCAN` mean?

- A) All documents are read
- B) An index is used
- C) The collection is locked
- D) No data

<details><summary>Answer</summary>

**A.** There is no index.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The ESR rule starts with…

- A) Projection
- B) Equality
- C) Range
- D) Sort

<details><summary>Answer</summary>

**B.** Then sort and range.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is multikey?

- A) Two indexes
- B) A compound `_id`
- C) An index on an array
- D) Two shard keys

<details><summary>Answer</summary>

**C.** An entry per element.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does TTL delete?

- A) Old indexes
- B) Collections
- C) Duplicates
- D) Expired documents

<details><summary>Answer</summary>

**D.** By a date field.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 A covered query shows…

- A) `totalDocsExamined: 0`
- B) `COLLSCAN`
- C) `SORT`
- D) `keys 0`

<details><summary>Answer</summary>

**A.** Documents are not read.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 When is a partial index used?

- A) Never without sort
- B) The query falls in its condition
- C) Always
- D) Only with `hint`

<details><summary>Answer</summary>

**B.** Otherwise documents could be missed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is there a `SORT` in ERS?

- A) A hint error
- B) Because of projection
- C) After the range the user order is not kept
- D) No index

<details><summary>Answer</summary>

**C.** ESR is needed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does collation strength 2 with unique give?

- A) Encryption
- B) TTL
- C) Sorting by length
- D) Case-insensitive uniqueness

<details><summary>Answer</summary>

**D.** Case is not distinguished.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Does `{a:1,b:1}` help a sort `{a:1,b:-1}`?

- A) Not without a separate sort
- B) Yes
- C) Only with hint
- D) Only unique

<details><summary>Answer</summary>

**A.** Directions matter.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Two arrays in one compound index?

- A) Only partial
- B) Not for one document
- C) Always allowed
- D) Only hashed

<details><summary>Answer</summary>

**B.** A multikey restriction.
→ [Expert](expert.en.md)

</details>
