---
title: "Quiz: execution plans"
lang: en
track: oracle
kind: module
doc: quiz
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
status: draft
updated: 2026-12-16
---

# Quiz: execution plans

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which step is a plan read from?

- A) The most nested one
- B) Always `Id = 0`
- C) The last by number
- D) The order does not matter

<details><summary>Answer</summary>

**A.** Data flows from nested steps to the root.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Rows` show in `EXPLAIN PLAN`?

- A) Time
- B) An estimate
- C) The fact
- D) The number of blocks

<details><summary>Answer</summary>

**B.** Facts exist only in execution statistics.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a `HASH JOIN`?

- A) A sort
- B) Encryption
- C) A join through a hash table
- D) An index lookup

<details><summary>Answer</summary>

**C.** The hash is built on the smaller set.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 An asterisk at a step number means…

- A) The step is expensive
- B) An error
- C) Parallelism
- D) The step has predicates

<details><summary>Answer</summary>

**D.** They are listed below the plan table.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How to see actual row counts?

- A) `GATHER_PLAN_STATISTICS` and `ALLSTATS LAST`
- B) `EXPLAIN PLAN`
- C) `SET TIMING ON`
- D) Only through AWR

<details><summary>Answer</summary>

**A.** Execution statistics are needed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 `DISPLAY_CURSOR` printed `DBMS_OUTPUT.GET_LINES`. Why?

- A) A plan error
- B) `SERVEROUTPUT` is on
- C) No privileges
- D) The query is cached

<details><summary>Answer</summary>

**B.** SQL\*Plus ran its own call after the query.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What to choose for 10 rows on the left and an index on the right?

- A) Cartesian
- B) Always merge join
- C) Nested loops
- D) Hash join

<details><summary>Answer</summary>

**C.** 10 lookups are cheaper than a full read.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What did `NOT EXISTS` turn into?

- A) `UNION`
- B) A PL/SQL loop
- C) `SORT JOIN`
- D) `HASH JOIN ANTI`

<details><summary>Answer</summary>

**D.** The optimizer transforms the subquery.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `E-Rows 20`, `Starts 10`, `A-Rows 200`. The estimate is…

- A) exact
- B) 10 times too low
- C) 10 times too high
- D) unknown

<details><summary>Answer</summary>

**A.** 20 × 10 = 200.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can the plan from `EXPLAIN PLAN` differ from the real one?

- A) It always matches
- B) No bind values and no adaptation
- C) It is older
- D) It reads another database

<details><summary>Answer</summary>

**B.** It is a separate parse.
→ [Expert](expert.en.md)

</details>
