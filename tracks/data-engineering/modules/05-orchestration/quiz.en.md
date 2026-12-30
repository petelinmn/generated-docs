---
title: "Quiz: Orchestration"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Quiz: Orchestration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does "acyclic" mean?

- A) no repeated runs
- B) dependencies do not close into a circle
- C) one thread
- D) no schedule

<details><summary>Answer</summary>

**B.** Task retries are still possible.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `a >> b` do?

<details><summary>Answer</summary>

`b` runs after a successful `a`.

</details>

## 3. 🟢 Will retries help against wrong data?

<details><summary>Answer</summary>

No.

</details>

## 4. 🟢 What is a DAG run?

<details><summary>Answer</summary>

One execution of the graph for a period.

</details>

## 5. 🟡 `daily_revenue` failed. What about the report?

<details><summary>Answer</summary>

`upstream_failed`, it does not run.

</details>

## 6. 🟡 Why is `date.today()` in a task bad?

<details><summary>Answer</summary>

A rerun and a backfill process the wrong period.

</details>

## 7. 🟡 Which rule suits a temporary file cleanup task?

<details><summary>Answer</summary>

`all_done`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a gigabyte DataFrame through XCom

<details><summary>Answer</summary>

XCom is for small values; pass a path.

</details>

## 9. 🔴 What happens with `catchup=True` and a `start_date` a year ago?

<details><summary>Answer</summary>

Runs are created for all past intervals.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 The provider's API is limited to two connections. What to do?

<details><summary>Key points of a good answer</summary>

- a pool of 2 slots for these tasks;
- retries with a pause;
- limit parallel runs in a backfill.

</details>
