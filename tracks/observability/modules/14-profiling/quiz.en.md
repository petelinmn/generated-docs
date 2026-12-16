---
title: "Quiz: continuous profiling"
lang: en
track: observability
kind: module
doc: quiz
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
status: draft
updated: 2026-12-16
---

# Quiz: continuous profiling

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many times was normalization called in the slow version?

- A) 1000
- B) 900
- C) 100
- D) 500,500

<details><summary>Answer</summary>

**D.** A list on every step.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did `tracemalloc` show?

- A) The line with memory growth
- B) CPU load
- C) The network
- D) The disk

<details><summary>Answer</summary>

**A.** A difference of snapshots.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What allocated more in .NET?

- A) Nothing
- B) Concatenation
- C) `StringBuilder`
- D) The same

<details><summary>Answer</summary>

**B.** 24,540 against 26 KiB.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why profile?

- A) To store logs
- B) To set alerts
- C) To find expensive code
- D) To replace tests

<details><summary>Answer</summary>

**C.** Where the spending is.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does width mean on a flame graph?

- A) The start time
- B) The number of lines
- C) The version
- D) The share of samples

<details><summary>Answer</summary>

**D.** Not a chronology.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A plus of a sampling profiler?

- A) Low overhead
- B) An exact number of calls
- C) It sees everything
- D) No access needed

<details><summary>Answer</summary>

**A.** Fits production.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 A request is slow, CPU is idle. What to look at?

- A) The number of metrics
- B) Traces and a wall-clock profile
- C) Only a CPU profile
- D) The binary size

<details><summary>Answer</summary>

**B.** Waiting.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to fix the slow function of the example?

- A) Add memory
- B) Remove `strip`
- C) Keep keys in a `set`
- D) Add a thread

<details><summary>Answer</summary>

**C.** As in the fast one.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does `cProfile` distort time?

- A) It switches GC off
- B) It works only on Linux
- C) It changes the algorithm
- D) It intercepts every call

<details><summary>Answer</summary>

**D.** Overhead.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What cannot be seen in a heap snapshot?

- A) The history of what was already freed
- B) Big objects
- C) Types
- D) Counts

<details><summary>Answer</summary>

**A.** An allocation profile is needed.
→ [Expert](expert.en.md)

</details>
