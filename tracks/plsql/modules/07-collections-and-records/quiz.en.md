---
title: "Quiz: collections and records"
lang: en
track: plsql
kind: module
doc: quiz
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
status: draft
updated: 2026-12-16
---

# Quiz: collections and records

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a record?

- A) A list of one type
- B) A cursor
- C) A set of fields of different types
- D) A row on disk

<details><summary>Answer</summary>

**C.** A collection is one type, a record different ones.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which collection is indexed by strings?

- A) Nested table
- B) `VARRAY`
- C) None
- D) Associative array

<details><summary>Answer</summary>

**D.** It is a dictionary.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `VARRAY` limit?

- A) The number of elements
- B) The name length
- C) The number of sessions
- D) The key type

<details><summary>Answer</summary>

**A.** The limit is in the type.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to learn the number of elements?

- A) `SIZEOF`
- B) `COUNT`
- C) `LENGTH`
- D) `SIZE`

<details><summary>Answer</summary>

**B.** A collection method.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 After `DELETE(2)` of three elements, `COUNT` and `LAST`?

- A) 3 and 3
- B) 3 and 2
- C) 2 and 3
- D) 2 and 2

<details><summary>Answer</summary>

**C.** Index 3 remains.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 `EXTEND` of an uninitialised nested table?

- A) Creates an element
- B) Nothing
- C) `NO_DATA_FOUND`
- D) `COLLECTION_IS_NULL`

<details><summary>Answer</summary>

**D.** A constructor is needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to use a collection in `FROM`?

- A) `TABLE(coll)` with a schema type
- B) `FROM coll`
- C) `SELECT coll`
- D) No way

<details><summary>Answer</summary>

**A.** A schema type is needed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `b := a` do?

- A) An error
- B) Copies the collection
- C) Creates a reference
- D) Moves it

<details><summary>Answer</summary>

**B.** Changing `b` does not touch `a`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `t_ids(1,2) = t_ids(2,1)`?

- A) `NULL`
- B) An error
- C) True
- D) False

<details><summary>Answer</summary>

**C.** Order is ignored in a nested table.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 `(1,2,2,3) MULTISET UNION (2,3,4)` gives…

- A) 1 2 3 4
- B) 2 3
- C) 1
- D) 1 2 2 3 2 3 4

<details><summary>Answer</summary>

**D.** Duplicates stay without `DISTINCT`.
→ [Expert](expert.en.md)

</details>
