---
title: "Quiz: sets, relations, functions"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 02-sets-relations-functions
part: 1
tags: [sets, relations, functions, cardinality]
status: draft
updated: 2026-12-09
---

# Quiz: sets, relations, functions

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The mark: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many subsets does a 5-element set have?

- A) 10
- B) 25
- C) 32
- D) 120

<details><summary>Answer</summary>

**C.** `2⁵ = 32`: each element is in or out.
→ [Basic theory](basics.en.md#the-power-set-and-the-cartesian-product)

</details>

## 2. 🟢 What does `{}` create in Python?

- A) An empty set
- B) An empty dictionary
- C) An empty tuple
- D) An error

<details><summary>Answer</summary>

**B.** The empty set is `set()`.
→ [Basic theory](basics.en.md#sets-and-operations)

</details>

## 3. 🟢 What properties does an equivalence relation have?

- A) Reflexivity, antisymmetry, transitivity
- B) Reflexivity, symmetry, transitivity
- C) Only symmetry
- D) Symmetry and antisymmetry

<details><summary>Answer</summary>

**B.** Option A is a partial order.
→ [Basic theory](basics.en.md#equivalence-relations)

</details>

## 4. 🟢 The function `x ↦ x % 3` from `{0,…,4}` to `{0,1,2}` is:

- A) An injection but not a surjection
- B) A surjection but not an injection
- C) A bijection
- D) Neither

<details><summary>Answer</summary>

**B.** The values `0, 1, 2` are all reached, but `0` and `3` give the same value.
→ [Basic theory](basics.en.md#functions)

</details>

## 5. 🟢 What is `|A ∪ B|` equal to?

- A) `|A| + |B|`
- B) `|A| · |B|`
- C) `|A| + |B| − |A ∩ B|`
- D) `|A| − |B|`

<details><summary>Answer</summary>

**C.** The elements of the intersection are counted twice.
→ [Basic theory](basics.en.md#sets-and-operations)

</details>

## 6. 🟡 Why is divisibility on `1…12` a partial rather than a linear order?

- A) It is not transitive
- B) There are incomparable elements, for example `2` and `3`
- C) It is not reflexive
- D) It is symmetric

<details><summary>Answer</summary>

**B.** `2 ∤ 3` and `3 ∤ 2`.
→ [Advanced theory](advanced.en.md#partial-orders)

</details>

## 7. 🟡 What does Warshall's algorithm compute?

- A) Shortest paths
- B) The transitive closure of a relation
- C) Equivalence classes
- D) The power set

<details><summary>Answer</summary>

**B.** For each intermediate `k` the pairs `(i, j)` are added when `(i, k)` and `(k, j)` exist.
→ [Advanced theory](advanced.en.md#transitive-closure)

</details>

## 8. 🟡 Why does any hash function into a finite set of values have collisions?

- A) Because of poor hashing
- B) By the pigeonhole principle: there are more inputs than values
- C) Because of randomization
- D) Collisions can be avoided with a good function

<details><summary>Answer</summary>

**B.** A mapping from a larger set to a smaller one is never an injection.
→ [Advanced theory](advanced.en.md#the-pigeonhole-principle)

</details>

## 9. 🟡 Which set is countable?

- A) The real numbers
- B) The power set of `ℕ`
- C) The integers
- D) Infinite binary sequences

<details><summary>Answer</summary>

**C.** A bijection `ℕ → ℤ`: `0, −1, 1, −2, 2, …`. The others are uncountable.
→ [Advanced theory](advanced.en.md#countable-sets)

</details>

## 10. 🟡 What is the essence of Cantor's diagonal argument?

- A) A sequence is built that differs from the `i`-th at the `i`-th position, and it is not in the list
- B) All pairs are enumerated
- C) The list is sorted
- D) A bijection with `ℕ` is built

<details><summary>Answer</summary>

**A.** So not all sequences can be listed.
→ [Advanced theory](advanced.en.md#cantors-diagonal-argument)

</details>

## 11. 🔴 What is the length of `{1, True, 1.0}`?

- A) 3
- B) 2
- C) 1
- D) An error

<details><summary>Answer</summary>

**C.** The values are equal and have the same hash, so it is one element.
→ [Expert theory](expert.en.md#3-1-true-and-10-are-one-element)

</details>

## 12. 🔴 What does `{[1]}` give?

- A) `{[1]}`
- B) `TypeError`: a list is unhashable
- C) `{1}`
- D) An empty set

<details><summary>Answer</summary>

**B.** Set elements must be hashable; a set of sets needs `frozenset`.
→ [Expert theory](expert.en.md#2-unhashable-elements)

</details>
