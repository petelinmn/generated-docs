---
title: "Quiz: triggers"
lang: en
track: plsql
kind: module
doc: quiz
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: triggers

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where can `:NEW` be changed?

- A) `BEFORE … FOR EACH ROW`
- B) `AFTER … FOR EACH ROW`
- C) A statement trigger
- D) Nowhere

<details><summary>Answer</summary>

**A.** Before the write.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 `:OLD` on insert?

- A) Zero
- B) `NULL`
- C) The new value
- D) An error

<details><summary>Answer</summary>

**B.** There is no previous row.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `UPDATE OF salary` do?

- A) Forbids the change
- B) Adds a column
- C) Fires only when the column is changed
- D) Changes the column

<details><summary>Answer</summary>

**C.** A column filter.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens to trigger audit rows after `ROLLBACK`?

- A) They stay
- B) They are committed
- C) They are duplicated
- D) They are undone

<details><summary>Answer</summary>

**D.** One transaction.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 A statement trigger on an `UPDATE` with no rows?

- A) Fires
- B) Does not fire
- C) Gives an error
- D) Depends on `WHEN`

<details><summary>Answer</summary>

**A.** Once per statement.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 ORA-04091 is…

- A) a duplicate key
- B) reading a mutating table
- C) no privileges
- D) an invalid trigger

<details><summary>Answer</summary>

**B.** From a row trigger.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is needed to change data through a join view with custom logic?

- A) `WHEN`
- B) Nothing
- C) `INSTEAD OF`
- D) `BEFORE` on the table

<details><summary>Answer</summary>

**C.** It replaces the DML.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 A trigger compiled with errors. What about DML?

- A) Works without the trigger
- B) Waits
- C) The trigger is dropped
- D) Fails with ORA-04098

<details><summary>Answer</summary>

**D.** Recompilation is needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Does a sum check in a trigger protect against two sessions?

- A) Not without a lock
- B) Always
- C) Only in `BEFORE`
- D) Only compound

<details><summary>Answer</summary>

**A.** Others' changes are not visible.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can a row trigger fire twice for a row?

- A) Because of `WHEN`
- B) The server restarts the statement
- C) A client error
- D) Because of an index

<details><summary>Answer</summary>

**B.** Write consistency.
→ [Expert](expert.en.md)

</details>
