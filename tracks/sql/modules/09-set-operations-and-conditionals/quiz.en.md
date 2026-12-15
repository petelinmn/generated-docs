---
title: "Quiz: set operations and conditional expressions"
lang: en
track: sql
kind: module
doc: quiz
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
status: draft
updated: 2026-12-15
---

# Quiz: set operations and conditional expressions

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which operation keeps duplicates?

- A) `UNION`
- B) `INTERSECT`
- C) `UNION ALL`
- D) `EXCEPT`

<details><summary>Answer</summary>

**C.** And spends no time looking for them.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `EXCEPT` return?

- A) rows of the first set absent from the second
- B) rows common to both
- C) all rows
- D) only `NULL`

<details><summary>Answer</summary>

**A.** Asymmetric.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What must match in the parts of `UNION`?

- A) table names
- B) sort order
- C) indexes
- D) column count and type compatibility

<details><summary>Answer</summary>

**D.** Verified with two errors.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `CASE` without `ELSE` return on no match?

- A) 0
- B) `NULL`
- C) an error
- D) an empty string

<details><summary>Answer</summary>

**B.** Verified.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does `COALESCE(a, 0)` do?

- A) deletes rows with `NULL`
- B) counts zeros
- C) replaces `NULL` with 0
- D) sums

<details><summary>Answer</summary>

**C.** Returns the first non-`NULL`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What runs first in `a UNION b INTERSECT c`?

- A) `UNION`
- B) `INTERSECT`
- C) left to right
- D) depends on size

<details><summary>Answer</summary>

**B.** `INTERSECT` has higher precedence.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does `EXCEPT ALL` treat repeats?

- A) ignores
- B) removes all
- C) takes the maximum
- D) subtracts counts

<details><summary>Answer</summary>

**D.** 2 − 1 = 1.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does `status <> 'paid'` not catch `NULL`?

- A) the result is `NULL`, not true
- B) `NULL` equals 'paid'
- C) type error
- D) the operator does not work with strings

<details><summary>Answer</summary>

**A.** Use `IS DISTINCT FROM`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `10 / NULLIF(0, 0)` give?

- A) a division error
- B) 0
- C) `NULL`
- D) 10

<details><summary>Answer</summary>

**C.** Verified.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Where does `NULL` land with `ORDER BY v DESC`?

- A) at the end
- B) at the start
- C) dropped
- D) depends on the type

<details><summary>Answer</summary>

**B.** `NULLS FIRST` by default for descending.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Which plan node implements `UNION ALL`?

- A) `HashAggregate`
- B) `Sort`
- C) `SetOp`
- D) `Append`

<details><summary>Answer</summary>

**D.** `UNION` adds `HashAggregate`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `CASE` "laziness" mean?

- A) branches are evaluated in order, untaken ones do not run
- B) all branches evaluate at once
- C) `CASE` caches the result
- D) `CASE` speeds up the index

<details><summary>Answer</summary>

**A.** But constants may be folded at planning time.
→ [Expert](expert.en.md)

</details>
