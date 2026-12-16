---
title: "Quiz: object types and pipelined functions"
lang: en
track: plsql
kind: module
doc: quiz
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
status: draft
updated: 2026-12-16
---

# Quiz: object types and pipelined functions

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an object type join?

- A) Attributes and methods
- B) Tables and indexes
- C) Privileges
- D) Cursors

<details><summary>Answer</summary>

**A.** Data and behaviour.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to read a collection as a table?

- A) `MAP`
- B) `TABLE(…)`
- C) `CURSOR`
- D) `PIPE`

<details><summary>Answer</summary>

**B.** The collection operator.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `PIPE ROW` do?

- A) Commits
- B) Sorts
- C) Gives a row to the consumer
- D) Inserts into a table

<details><summary>Answer</summary>

**C.** A pipeline.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is `SELF`?

- A) The current session
- B) The schema
- C) The package
- D) The current object

<details><summary>Answer</summary>

**D.** The instance.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why a `MAP` method?

- A) Ordering and comparing objects
- B) Privileges
- C) Copying
- D) Serialisation

<details><summary>Answer</summary>

**A.** For `ORDER BY`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is in the `RETURN` of a pipelined function?

- A) A cursor
- B) Nothing
- C) The whole collection
- D) The row count

<details><summary>Answer</summary>

**B.** Rows are already given.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When is `NO_DATA_NEEDED` raised?

- A) A type error
- B) No privileges
- C) The consumer stopped reading
- D) An empty table

<details><summary>Answer</summary>

**C.** An early stop.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `NOT FINAL` mean?

- A) It cannot be changed
- B) No methods
- C) A temporary type
- D) Subtypes are allowed

<details><summary>Answer</summary>

**D.** Inheritance.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Re-creating a type with a dependent table?

- A) ORA-02303
- B) Success
- C) Drops the table
- D) A warning

<details><summary>Answer</summary>

**A.** `ALTER TYPE` is needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A `shape_t` variable holds a `square_t`. Which `area`?

- A) Both
- B) The `square_t` method
- C) The `shape_t` method
- D) An error

<details><summary>Answer</summary>

**B.** Dynamic dispatch.
→ [Expert](expert.en.md)

</details>
