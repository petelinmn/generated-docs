---
title: "Quiz: pL/SQL language basics"
lang: en
track: plsql
kind: module
doc: quiz
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: pL/SQL language basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a variable declared without a value?

- A) `NULL`
- B) 0
- C) An empty string that is not `NULL`
- D) A random value

<details><summary>Answer</summary>

**A.** PL/SQL variables are initialised with `NULL`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How is a value assigned?

- A) `x <- 1;`
- B) `x := 1;`
- C) `x = 1;`
- D) `let x = 1;`

<details><summary>Answer</summary>

**B.** `=` is a comparison.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many times does `FOR i IN 3..1 LOOP` run?

- A) Once
- B) Forever
- C) Never
- D) Three times

<details><summary>Answer</summary>

**C.** The lower bound is above the upper one; the reverse order needs `REVERSE`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why is the output of `DBMS_OUTPUT.PUT_LINE` invisible?

- A) A `COMMIT` is needed
- B) A package is needed
- C) The output goes to redo
- D) `SERVEROUTPUT` is not on

<details><summary>Answer</summary>

**D.** The client must read the buffer.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `v = 1` with `v IS NULL` do in an `IF`?

- A) The `THEN` branch does not run
- B) An error
- C) `THEN` runs
- D) All branches are skipped, `ELSE` too

<details><summary>Answer</summary>

**A.** "Unknown" is not `TRUE`, so execution moves on.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A `CASE` statement without `ELSE`, no branch found. What happens?

- A) ORA-01403
- B) ORA-06592
- C) Nothing
- D) `NULL`

<details><summary>Answer</summary>

**B.** This is where a statement differs from an expression.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 A procedure with a compilation error after `CREATE`…

- A) drops the old tables
- B) runs partially
- C) exists with status `INVALID`
- D) is not created

<details><summary>Answer</summary>

**C.** So a deployment checks the status.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens with `v_int PLS_INTEGER := 2147483647; v_int := v_int + 1;`?

- A) The value becomes negative
- B) It becomes `NUMBER`
- C) It becomes `NULL`
- D) ORA-01426

<details><summary>Answer</summary>

**D.** Overflow is checked.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does a `PLS_INTEGER` variable get when assigned `2.5`?

- A) 3
- B) 2
- C) 2.5
- D) An error

<details><summary>Answer</summary>

**A.** The value is rounded.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does `$IF` do with a disabled branch?

- A) It is stored separately and called
- B) It is not compiled
- C) It runs more slowly
- D) It is checked at run time

<details><summary>Answer</summary>

**B.** The selection happens before compilation.
→ [Expert](expert.en.md)

</details>
