---
title: "Quiz: procedures and functions"
lang: en
track: plsql
kind: module
doc: quiz
slug: 05-procedures-and-functions
part: 1
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
status: draft
updated: 2026-12-16
---

# Quiz: procedures and functions

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a procedure return?

- A) Nothing, but it can fill `OUT`
- B) Always a number
- C) Always a string
- D) A cursor necessarily

<details><summary>Answer</summary>

**A.** A function returns a value.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to pass an argument by name?

- A) `@p_id 2`
- B) `p_id => 2`
- C) `p_id = 2`
- D) `p_id: 2`

<details><summary>Answer</summary>

**B.** Named notation.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is an `OUT` parameter on entry?

- A) 0
- B) An empty string
- C) `NULL`
- D) The value of the caller

<details><summary>Answer</summary>

**C.** The initial value is not passed.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `DEFAULT` do?

- A) Forbids changes
- B) Fixes the type
- C) Caches
- D) The parameter may be omitted

<details><summary>Answer</summary>

**D.** The default value is taken.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 A function changes a table and is called from a `SELECT`. Result?

- A) ORA-14551
- B) The data changes
- C) Returns `NULL`
- D) Silently skips

<details><summary>Answer</summary>

**A.** DML inside a query is forbidden.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A function did not reach `RETURN`. What happens?

- A) Always a compile error
- B) ORA-06503
- C) `NULL`
- D) 0

<details><summary>Answer</summary>

**B.** A run-time error.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Whose privileges does a procedure use by default?

- A) `SYS`
- B) `PUBLIC`
- C) The owner's
- D) The caller's

<details><summary>Answer</summary>

**C.** `AUTHID DEFINER`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Can you write `p VARCHAR2(10)` in a parameter?

- A) Yes
- B) Only `OUT`
- C) Only in a function
- D) No

<details><summary>Answer</summary>

**D.** The size is not given.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Do roles apply in a definer procedure?

- A) No
- B) Yes
- C) Only `DBA`
- D) Only when called from SQL

<details><summary>Answer</summary>

**A.** Direct grants are needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A function is marked `DETERMINISTIC` but reads a table. The risk?

- A) The table is locked
- B) Stale or wrong results
- C) A compile error
- D) No risk

<details><summary>Answer</summary>

**B.** Oracle may reuse a value.
→ [Expert](expert.en.md)

</details>
