---
title: "Quiz: packages"
lang: en
track: plsql
kind: module
doc: quiz
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
status: draft
updated: 2026-12-16
---

# Quiz: packages

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a package specification?

- A) A copy of a table
- B) A log
- C) Only comments
- D) The public interface

<details><summary>Answer</summary>

**D.** The body holds the implementation.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Can a subprogram declared only in the body be called from outside?

- A) No
- B) Yes
- C) Only by the owner with a dot
- D) Only from SQL

<details><summary>Answer</summary>

**A.** It is private.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to call a package subprogram?

- A) `CALL package name`
- B) `package.name`
- C) `name@package`
- D) `package::name`

<details><summary>Answer</summary>

**B.** With a dot.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is overloading?

- A) Recompilation
- B) A call that takes too long
- C) One name, different parameters
- D) Two packages with one name

<details><summary>Answer</summary>

**C.** Chosen by arguments.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 A package variable after `ROLLBACK`…

- A) is reset
- B) becomes `NULL`
- C) raises an error
- D) keeps its value

<details><summary>Answer</summary>

**D.** It is not transactional.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Who sees the value of a package variable?

- A) This session only
- B) All sessions
- C) Only a DBA
- D) Everyone after `COMMIT`

<details><summary>Answer</summary>

**A.** Its own copy per session.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Replacing only the body…

- A) is impossible
- B) does not invalidate callers
- C) drops callers
- D) invalidates all objects of the schema

<details><summary>Answer</summary>

**B.** They depend on the specification.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 When does the initialisation block run?

- A) At every call
- B) At `COMMIT`
- C) On the first reference in a session
- D) At compilation

<details><summary>Answer</summary>

**C.** Once per session.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A call `fmt.show(NULL)` with three overloads?

- A) Picks the first
- B) Returns `NULL`
- C) ORA-04068
- D) PLS-00307, ambiguity

<details><summary>Answer</summary>

**D.** An explicit type is needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does ORA-04068 mean?

- A) The package state was discarded
- B) No privileges
- C) Package not found
- D) Deadlock

<details><summary>Answer</summary>

**A.** After recompilation.
→ [Expert](expert.en.md)

</details>
