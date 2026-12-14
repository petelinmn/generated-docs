---
title: "Quiz: SIMD and GPU"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: SIMD and GPU

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many 32-bit numbers fit in 256 bits?

- A) 4
- B) 8
- C) 32

<details><summary>Answer</summary>

**B.** 256 / 32. Four fit in 128 bits; 32 is the width of one number.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How is `if` expressed in SIMD?

- A) a mask and a blend
- B) a thread per lane
- C) it cannot be

<details><summary>Answer</summary>

**A.** The condition is computed for all lanes, then results are selected. There are no separate threads.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print(103 // 8, 103 % 8)
```

<details><summary>Answer</summary>

```text
12 7
```

12 vector iterations and 7 tail elements.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a GPU kernel?

<details><summary>Answer</summary>

A function executed by many threads on different elements.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which loop does not vectorize: `a[i] = b[i] + c[i]` or `a[i] += a[i-1]`?

<details><summary>Answer</summary>

The second: each iteration depends on the previous one.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the issue: data is copied to the GPU, one op runs, copied back — every step

<details><summary>Answer</summary>

Transfers dominate. Keep data on the GPU and chain operations.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does SoA vectorize better?

<details><summary>Answer</summary>

Equal fields are contiguous and load in one instruction.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many parallel steps to tree-sum 1024 numbers?

<details><summary>Answer</summary>

10\.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does divergence halve utilization?

<details><summary>Answer</summary>

The two branches run in sequence with half the lanes active in each.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you speed up applying a filter to millions of pixels?

<details><summary>Key points of a good answer</summary>

- A dense array traversed by rows.
- A ready vectorized library.
- Split across cores.
- A GPU if the whole pipeline stays there.
- Measure including transfers.

→ [Expert](expert.en.md)

</details>
