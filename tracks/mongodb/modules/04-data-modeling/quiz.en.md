---
title: "Quiz: data modeling"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
status: draft
updated: 2026-12-16
---

# Quiz: data modeling

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a schema built from?

- A) Only an ER diagram
- B) The application queries
- C) The alphabet of fields
- D) The number of servers

<details><summary>Answer</summary>

**B.** Access patterns.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the customer name in an order?

- A) An index
- B) A trigger
- C) A copy at order time
- D) A foreign key

<details><summary>Answer</summary>

**C.** History does not change.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to join collections?

- A) `$join`
- B) Always `$union`
- C) `$merge` on read
- D) `$lookup`

<details><summary>Answer</summary>

**D.** An aggregation stage.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is bad about an endless array?

- A) The document grows to the limit
- B) It cannot be indexed at all
- C) A syntax error
- D) Nothing

<details><summary>Answer</summary>

**A.** And an expensive rewrite.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `$slice: -3` do?

- A) Splits into 3
- B) Keeps the last three
- C) Removes three
- D) Takes the first three

<details><summary>Answer</summary>

**B.** Together with `$each`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why bucket?

- A) For encryption
- B) For `$lookup`
- C) Fewer documents and indexes
- D) For transactions

<details><summary>Answer</summary>

**C.** It groups records.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where to compute an often read average rating?

- A) Aggregate every time
- B) In the client over all
- C) Do not
- D) Maintain it on write

<details><summary>Answer</summary>

**D.** The computed pattern.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens on renaming an author with copies?

- A) The copies must be updated
- B) They update themselves
- C) Nothing
- D) An error

<details><summary>Answer</summary>

**A.** There are no triggers on copies.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What guarantees referential integrity?

- A) The BSON schema
- B) The application or transactions
- C) The server through FK
- D) An index

<details><summary>Answer</summary>

**B.** There are no FKs.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is the outlier pattern?

- A) A second index
- B) Replication
- C) Special handling of rare huge documents
- D) Removing outliers

<details><summary>Answer</summary>

**C.** The rest stay simple.
→ [Expert](expert.en.md)

</details>
