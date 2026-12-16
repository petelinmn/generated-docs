---
title: "Quiz: testing and code review"
lang: en
track: plsql
kind: module
doc: quiz
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
status: draft
updated: 2026-12-16
---

# Quiz: testing and code review

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a test do after the check?

- A) Drops the schema
- B) Restarts the database
- C) Rolls back the changes
- D) Commits

<details><summary>Answer</summary>

**C.** Isolation.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The PL/SQL test framework?

- A) JUnit
- B) pytest
- C) xUnit
- D) utPLSQL

<details><summary>Answer</summary>

**D.** The community standard.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What to check in `discount`?

- A) The boundary 100
- B) The file name
- C) A colour
- D) The client version

<details><summary>Answer</summary>

**A.** A boundary value.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where are compilation errors?

- A) `V$SQL`
- B) `USER_ERRORS`
- C) `USER_TABLES`
- D) `DUAL`

<details><summary>Answer</summary>

**B.** The dictionary.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does PL/Scope find?

- A) Locks
- B) Network rights
- C) Unused variables
- D) Slow disks

<details><summary>Answer</summary>

**C.** Identifiers.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `$IF` give?

- A) A check at run time
- B) A loop
- C) A transaction
- D) Branches chosen at compilation

<details><summary>Answer</summary>

**D.** Conditional compilation.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does `COMMIT` hinder tests?

- A) A rollback is impossible
- B) It slows down
- C) It breaks types
- D) It grants rights

<details><summary>Answer</summary>

**A.** The data stays.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 After `ALTER TABLE` a dependent procedure…

- A) loses privileges
- B) becomes `INVALID`
- C) is dropped
- D) never changes

<details><summary>Answer</summary>

**B.** Dependencies.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 An exception test without a failure after the call…

- A) does not compile
- B) rolls back the schema
- C) passes even with no exception
- D) always fails

<details><summary>Answer</summary>

**C.** An explicit failure is needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What protects an `INSERT` from a new column?

- A) `PRAGMA UDF`
- B) `NOCOPY`
- C) `FORALL`
- D) A column list

<details><summary>Answer</summary>

**D.** Without a list all values are needed.
→ [Expert](expert.en.md)

</details>
