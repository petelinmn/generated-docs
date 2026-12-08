---
title: "Quiz: pipelining and branch prediction"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 06-pipelining
part: 2
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: pipelining and branch prediction

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does pipelining improve?

- A) latency of one instruction
- B) throughput
- C) memory size

<details><summary>Answer</summary>

**B.** An instruction still passes all stages, but they hold different instructions. Memory is unrelated.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 A control hazard is caused by…

- A) branches
- B) large constants
- C) zero registers

<details><summary>Answer</summary>

**A.** It is unknown which instruction to fetch next. B and C do not affect fetch order.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
stages, n = 5, 100
print(stages + n - 1)
```

<details><summary>Answer</summary>

```text
104
```

The first takes 5 cycles, then one completes per cycle.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a pipeline flush?

<details><summary>Answer</summary>

Discarding instructions fetched along the wrong path.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which hazard: `add r1,...; sub r2,r1,...`?

<details><summary>Answer</summary>

RAW — read after write.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the issue: `if x[i] > t` on random data in a hot loop

<details><summary>Answer</summary>

The branch is unpredictable; sorting, conditional moves or vectorization help.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why are four accumulators faster than one?

<details><summary>Answer</summary>

The chains are independent and run in parallel.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does register renaming do?

<details><summary>Answer</summary>

Removes false name dependencies.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why will a compiler not vectorize a float sum by itself?

<details><summary>Answer</summary>

Changing the order changes the result.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A filtering loop is slow. How do you find out if branches are to blame?

<details><summary>Key points of a good answer</summary>

- `perf stat`: IPC and `branch-misses`.
- Compare sorted and shuffled data.
- Check cache misses.
- Inspect the assembly.
- Try a branchless version and measure.

→ [Expert](expert.en.md)

</details>
