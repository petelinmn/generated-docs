---
title: "Quiz: range queries and tries"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 14-range-queries
part: 3
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: range queries and tries

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Sum of `a[l:r]` via prefixes `p` with a leading zero?

- A) `p[r] - p[l]`
- B) `p[r] - p[l - 1]`
- C) `p[r - l]`

<details><summary>Answer</summary>

**A.** `p[i]` is the sum of the first `i` elements. B takes an extra element and breaks at `l = 0`, C takes the start of the array.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Query and update in a Fenwick tree?

- A) `O(1)` / `O(n)`
- B) `O(log n)` / `O(log n)`
- C) `O(√n)` / `O(1)`

<details><summary>Answer</summary>

**B.** Both walk the index bits. A is prefix sums, C is a sqrt decomposition variant.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print(12 & -12, 7 & -7)
```

<details><summary>Answer</summary>

```text
4 1
```

The lowest set bits of 12 and 7.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Identity element for maximum?

<details><summary>Answer</summary>

Negative infinity.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the inefficiency: ranges are updated with a loop, values read once at the end

<details><summary>Answer</summary>

Each update is `O(n)`. A difference array makes it `O(1)`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Range minimum with element updates. What to use?

<details><summary>Answer</summary>

A segment tree.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does a lazy tag store?

<details><summary>Answer</summary>

A change applied to the node but not yet passed to its children.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why compress coordinates?

<details><summary>Answer</summary>

So the structure size depends on the number of distinct values, not their magnitude.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does a two-block O(1) query work for gcd?

<details><summary>Answer</summary>

gcd is idempotent: counting an element twice does not change the result.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you keep a leaderboard and quickly answer a player's rank?

<details><summary>Key points of a good answer</summary>

- A Fenwick tree over the score range: count players with a higher score.
- A score change is minus one at the old value, plus one at the new.
- For a huge range use compression or a balanced tree.
- In production ready-made sorted sets are common.

→ [Expert](expert.en.md)

</details>
