---
title: "Quiz: cursors and the Shared Pool"
lang: en
track: oracle
kind: module
doc: quiz
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
status: draft
updated: 2026-12-16
---

# Quiz: cursors and the Shared Pool

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where are parsed statements kept?

- A) In undo
- B) In the application file
- C) In the Shared Pool
- D) In redo

<details><summary>Answer</summary>

**C.** It is part of the SGA.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What do bind variables give?

- A) Only nicer code
- B) The optimizer turned off
- C) Encryption
- D) Cursor reuse and injection protection

<details><summary>Answer</summary>

**D.** The value is not part of the text.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Do cursors differ because of an extra space?

- A) Yes
- B) No
- C) Only in PL/SQL
- D) Only with an index

<details><summary>Answer</summary>

**A.** The text is compared.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is expensive first of all?

- A) A `COMMIT` without changes
- B) A hard parse
- C) A soft parse
- D) Assigning a variable

<details><summary>Answer</summary>

**B.** It needs optimisation and latches.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is bind peeking?

- A) Reading other data
- B) A privilege check
- C) The plan is built for the value of the first parse
- D) Encrypting variables

<details><summary>Answer</summary>

**C.** Hence instability with skew.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `is_bind_aware = Y` mean?

- A) There are no variables
- B) The plan is frozen
- C) The cursor is invalid
- D) The cursor is chosen by the variable value

<details><summary>Answer</summary>

**D.** This is adaptive cursor sharing.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `CURSOR_SHARING=FORCE` do?

- A) Replaces literals with variables
- B) Forbids literals with an error
- C) Flushes the pool
- D) Disables parsing

<details><summary>Answer</summary>

**A.** `:"SYS_B_0"` appear.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens to a cursor after `ALTER TABLE`?

- A) It locks the database
- B) It is invalidated
- C) It stays
- D) It drops the table

<details><summary>Answer</summary>

**B.** The next run parses again.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does one statement have three child cursors?

- A) A dictionary error
- B) Three indexes
- C) Adaptive cursor sharing or a different environment
- D) Always three users

<details><summary>Answer</summary>

**C.** The reasons are in `V$SQL_SHARED_CURSOR`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A typical cause of ORA-04031 with literals?

- A) Too little undo
- B) No index
- C) Too little redo
- D) The Shared Pool is full of one-off cursors

<details><summary>Answer</summary>

**D.** Bind variables solve it.
→ [Expert](expert.en.md)

</details>
