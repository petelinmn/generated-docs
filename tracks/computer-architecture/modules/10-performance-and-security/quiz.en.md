---
title: "Quiz: performance measurement and hardware vulnerabilities"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: performance measurement and hardware vulnerabilities

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What comes before optimizing?

- A) rewrite in another language
- B) measure
- C) add a cache

<details><summary>Answer</summary>

**B.** Without measurement the slow part is unknown. A and C may miss the bottleneck.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which shows the latency tail worst?

- A) среднее
- B) p99
- C) максимум

<details><summary>Answer</summary>

**A.** The mean dilutes rare large values. p99 and the maximum describe the tail.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
from statistics import median

print(median([1, 100, 2, 3, 2]))
```

<details><summary>Answer</summary>

```text
2
```

An outlier does not move the median.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which Linux command shows hardware counters?

<details><summary>Answer</summary>

`perf stat`.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 A part taking 20% of time is doubled in speed. Gain?

<details><summary>Answer</summary>

About 1.11×.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the weakness: a token is checked with `==`

<details><summary>Answer</summary>

Comparison time may depend on the matching prefix; use `hmac.compare_digest`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why can a benchmark on constants lie?

<details><summary>Answer</summary>

The compiler precomputes them or removes unused work.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is Flush+Reload?

<details><summary>Answer</summary>

Evict a line, let the victim run, and learn from the read time whether it touched it.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does KPTI slow system calls?

<details><summary>Answer</summary>

Page tables are switched on transitions, burdening the TLB.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

API p99 doubled after a release. What do you do?

<details><summary>Key points of a good answer</summary>

- Compare metrics before and after, roll back if needed.
- Localize the endpoint and dependency.
- Profile and trace under load.
- Check memory, GC, locks.
- Add a regression benchmark.

→ [Expert](expert.en.md)

</details>
