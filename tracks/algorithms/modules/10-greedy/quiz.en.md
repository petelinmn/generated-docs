---
title: "Quiz: greedy algorithms"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: greedy algorithms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you pick the most non-overlapping intervals?

- A) by start
- B) by end
- C) by length

<details><summary>Answer</summary>

**B.** An early finish leaves the most room. Early start or short length have counterexamples.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does greedy change of 6 with coins 1, 3, 4 give?

- A) 3 + 3
- B) 4 + 1 + 1
- C) 4 + 3

<details><summary>Answer</summary>

**B.** Greedy takes 4 and must fill with ones. A is optimal, but greedy will not find it.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
items = sorted([(3, 9), (1, 2), (4, 5)], key=lambda x: x[1])
print(items[0])
```

<details><summary>Answer</summary>

```text
(1, 2)
```

The interval with the earliest end comes first.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which structure do Huffman codes need?

<details><summary>Answer</summary>

A priority queue keyed by frequency.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select where greedy is optimal

- [ ] A) fractional knapsack
- [ ] B) 0/1 knapsack
- [ ] C) minimum spanning tree

<details><summary>Answer</summary>

**A, C.** In 0/1 knapsack indivisibility breaks the greedy choice.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: meetings are chosen by shortest duration

<details><summary>Answer</summary>

A short meeting may overlap two others, giving one instead of two. Sort by end.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is an exchange argument?

<details><summary>Answer</summary>

Show that any optimal solution can be turned into the greedy one by swaps without getting worse.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you test a greedy idea without a proof?

<details><summary>Answer</summary>

Compare with brute force on many random small inputs.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is a canonical coin system?

<details><summary>Answer</summary>

A set of denominations for which greedy change is always optimal.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you assign jobs to servers to finish earliest?

<details><summary>Key points of a good answer</summary>

- This is NP-hard.
- Greedy: the longest job goes to the least loaded server (a heap).
- This order gives a good approximation.
- For small sizes exact search is possible.

→ [Expert](expert.en.md)

</details>
