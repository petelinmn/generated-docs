---
title: "Quiz: bulk processing"
lang: en
track: plsql
kind: module
doc: quiz
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
status: draft
updated: 2026-12-16
---

# Quiz: bulk processing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why `BULK COLLECT`?

- A) To compute sums
- B) To read rows into a collection in a batch
- C) To delete rows
- D) To create tables

<details><summary>Answer</summary>

**B.** Fewer switches.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `LIMIT` bound?

- A) Time
- B) Table rows
- C) The batch size
- D) The number of batches

<details><summary>Answer</summary>

**C.** Memory.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `FORALL` do?

- A) Parallel threads
- B) A loop with any code
- C) Sorting
- D) DML for the whole collection in one call

<details><summary>Answer</summary>

**D.** One statement.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is fastest for copying a table?

- A) `INSERT … SELECT`
- B) A `FOR` loop
- C) A cursor fetching one row
- D) A trigger

<details><summary>Answer</summary>

**A.** All in SQL.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is `EXIT WHEN c%NOTFOUND` after a batch dangerous?

- A) It closes the cursor
- B) It loses the partial last batch
- C) It loops forever
- D) It gives ORA-01403

<details><summary>Answer</summary>

**B.** The flag is already true.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 `SELECT … BULK COLLECT` with no rows…

- A) gives a `NULL` record
- B) fails
- C) gives an empty collection
- D) raises `NO_DATA_FOUND`

<details><summary>Answer</summary>

**C.** Check `COUNT`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `SAVE EXCEPTIONS` raise?

- A) Nothing
- B) ORA-00001 at once
- C) ORA-06502
- D) ORA-24381 after all iterations

<details><summary>Answer</summary>

**D.** A summary error.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `SQL%BULK_ROWCOUNT(i)` hold?

- A) Rows of iteration `i`
- B) All rows
- C) The number of errors
- D) The batch size

<details><summary>Answer</summary>

**A.** Per iteration.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `FORALL i IN 1..c.LAST` with a gap in `c`?

- A) Nothing
- B) ORA-22160
- C) Skips the gap
- D) Inserts NULL

<details><summary>Answer</summary>

**B.** `INDICES OF` is needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What happens to successful iterations after the error is caught?

- A) They are committed
- B) They lose locks
- C) They stay in the transaction
- D) They are always rolled back

<details><summary>Answer</summary>

**C.** The code decides.
→ [Expert](expert.en.md)

</details>
