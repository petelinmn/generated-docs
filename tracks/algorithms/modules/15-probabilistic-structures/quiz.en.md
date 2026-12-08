---
title: "Quiz: probabilistic structures and randomization"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: probabilistic structures and randomization

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What can a Bloom filter answer wrongly?

- A) "no" when the item is present
- B) "possibly yes" when it is absent
- C) both

<details><summary>Answer</summary>

**B.** Other items' bits may coincide. An added item's bits are always set, so A and C cannot happen without deletion.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does HyperLogLog estimate?

- A) item frequency
- B) number of distinct items
- C) median

<details><summary>Answer</summary>

**B.** Frequencies are Count-Min; quantiles use other structures.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
bits = 0
for p in (1, 3):
    bits |= 1 << p
print(bin(bits))
```

<details><summary>Answer</summary>

```text
0b1010
```

Bits 1 and 3 are set.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Can Count-Min underestimate a frequency?

<details><summary>Answer</summary>

Not when only non-negative amounts are added.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the bug: weekly unique visitors are the sum of daily counts

<details><summary>Answer</summary>

Returning visitors are counted repeatedly; merge the sketches or sets.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why is deleting from a Bloom filter dangerous?

<details><summary>Answer</summary>

A cleared bit may belong to another item as well.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you take 100 random lines from a file of unknown length?

<details><summary>Answer</summary>

Reservoir sampling in one pass.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why not use `hash()` in a persisted filter?

<details><summary>Answer</summary>

String hashes are randomized per process.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How does the HyperLogLog error change with the number of registers?

<details><summary>Answer</summary>

Inversely with the square root of `m`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How can a crawler avoid fetching a page twice with billions of URLs?

<details><summary>Key points of a good answer</summary>

- A Bloom filter in memory.
- A false "seen" means a skipped page — choose a low error rate.
- If needed, an exact on-disk check behind the filter.
- Shard by domain.

→ [Expert](expert.en.md)

</details>
