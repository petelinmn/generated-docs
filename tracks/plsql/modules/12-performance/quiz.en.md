---
title: "Quiz: pL/SQL performance"
lang: en
track: plsql
kind: module
doc: quiz
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
status: draft
updated: 2026-12-16
---

# Quiz: pL/SQL performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is expensive in `SELECT f(x) FROM t`?

- A) Sorting
- B) A switch for every row
- C) Reading the dictionary
- D) `COMMIT`

<details><summary>Answer</summary>

**B.** PL/SQL per row.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is faster for a loop counter?

- A) `VARCHAR2`
- B) `DATE`
- C) `PLS_INTEGER`
- D) `NUMBER`

<details><summary>Answer</summary>

**C.** Machine arithmetic.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where does `RESULT_CACHE` live?

- A) In the client
- B) On disk
- C) In a session collection
- D) In the SGA

<details><summary>Answer</summary>

**D.** Shared by sessions.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What to do first?

- A) Measure
- B) Turn on `NATIVE`
- C) Add a cache
- D) Rewrite everything

<details><summary>Answer</summary>

**A.** Without a measurement it is unclear.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `(SELECT f(grp) FROM dual)` give?

- A) An index
- B) Caching by input
- C) Parallelism
- D) A commit

<details><summary>Answer</summary>

**B.** Fewer calls.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `PRAGMA UDF` do?

- A) Grants rights
- B) Turns SQL off
- C) Makes the call from SQL cheaper
- D) Caches

<details><summary>Answer</summary>

**C.** A compiler hint.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When is `RESULT_CACHE` dropped?

- A) On every call
- B) Never
- C) When the session exits
- D) When the tables read change

<details><summary>Answer</summary>

**D.** Invalidation.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `PLSQL_WARNINGS` show?

- A) Suspicious places at compilation
- B) Runtime errors
- C) Plans
- D) Locks

<details><summary>Answer</summary>

**A.** PLW codes.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `IN OUT NOCOPY` and an exception in the procedure?

- A) A compilation error
- B) The changes are visible to the caller
- C) The old value
- D) The collection is empty

<details><summary>Answer</summary>

**B.** Passing by reference.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What will `NATIVE` not speed up?

- A) Loops
- B) Conditions
- C) SQL statements
- D) Arithmetic

<details><summary>Answer</summary>

**C.** SQL has its own engine.
→ [Expert](expert.en.md)

</details>
