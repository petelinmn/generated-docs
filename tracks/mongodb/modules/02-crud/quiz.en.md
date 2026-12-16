---
title: "Quiz: cRUD"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
status: draft
updated: 2026-12-16
---

# Quiz: cRUD

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to increase a field by 1?

- A) `$set`
- B) `$push`
- C) `$add`
- D) `$inc`

<details><summary>Answer</summary>

**D.** An atomic increment.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What adds to an array?

- A) `$push`
- B) `$inc`
- C) `$unset`
- D) `$rename`

<details><summary>Answer</summary>

**A.** Or `$addToSet`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 The second argument of `find`?

- A) An index
- B) A projection
- C) A sort
- D) A limit

<details><summary>Answer</summary>

**B.** Which fields to return.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `deleteMany({})` delete?

- A) One
- B) The collection with indexes
- C) All documents
- D) Nothing

<details><summary>Answer</summary>

**C.** An empty filter matches all.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `$setOnInsert` do?

- A) Always sets a field
- B) Removes a field
- C) Renames
- D) Acts only on an upsert insert

<details><summary>Answer</summary>

**D.** Handy for creation dates.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happened to `age` after `replaceOne`?

- A) It disappeared
- B) It stayed
- C) It became null
- D) It became 0

<details><summary>Answer</summary>

**A.** The whole document was replaced.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the second `sell()` return?

- A) The same document
- B) `null`
- C) A negative stock
- D) An error

<details><summary>Answer</summary>

**B.** The condition is not met.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many are inserted with `ordered: true` and a duplicate second?

- A) Three
- B) Zero
- C) One
- D) Two

<details><summary>Answer</summary>

**C.** It stops at the error.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does a reader see during `updateMany`?

- A) Only all or nothing
- B) An error
- C) Always old ones
- D) Part of the changes

<details><summary>Answer</summary>

**D.** Atomicity is per document.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why a unique index with upsert?

- A) Not to insert a duplicate in a race
- B) To speed writes
- C) For projection
- D) For sorting

<details><summary>Answer</summary>

**A.** The server detects the conflict.
→ [Expert](expert.en.md)

</details>
