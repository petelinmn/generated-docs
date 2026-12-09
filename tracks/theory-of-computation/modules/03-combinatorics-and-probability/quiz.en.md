---
title: "Quiz: combinatorics and probability"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 03-combinatorics-and-probability
part: 1
tags: [combinatorics, probability, bayes, expectation, birthday-paradox]
status: draft
updated: 2026-12-09
---

# Quiz: combinatorics and probability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The mark: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many ordered triples can be formed from 5 distinct elements?

- A) 10
- B) 60
- C) 120
- D) 125

<details><summary>Answer</summary>

**B.** `P(5, 3) = 5·4·3 = 60`. 10 is the unordered triples, 125 is triples with repeats.
→ [Basic theory](basics.en.md#permutations-arrangements-combinations)

</details>

## 2. 🟢 What is the sum of all `C(10, k)` for `k = 0…10`?

- A) 100
- B) 1024
- C) 3 628 800
- D) 55

<details><summary>Answer</summary>

**B.** `2¹⁰ = 1024`: each subset of a 10-element set is counted exactly once.
→ [Basic theory](basics.en.md#binomial-coefficients)

</details>

## 3. 🟢 Two dice are thrown. Which sum occurs most often?

- A) 6
- B) 7
- C) 12
- D) All sums are equally likely

<details><summary>Answer</summary>

**B.** A sum of 7 is six pairs out of 36 (`1/6`).
→ [Basic theory](basics.en.md#probability)

</details>

## 4. 🟢 What does `P(A|B)` mean?

- A) `P(A)·P(B)`
- B) The probability of `A` given that `B` has happened: `P(A∩B)/P(B)`
- C) `P(B|A)`
- D) `1 − P(A)`

<details><summary>Answer</summary>

**B.** It is not the same as `P(B|A)`.
→ [Basic theory](basics.en.md#conditional-probability-and-independence)

</details>

## 5. 🟢 What is the expected value of one fair die?

- A) 3
- B) 3.5
- C) 4
- D) 6

<details><summary>Answer</summary>

**B.** `(1 + 2 + … + 6)/6 = 7/2`.
→ [Basic theory](basics.en.md#expected-value)

</details>

## 6. 🟡 How many distinct permutations does the word "AABB" have?

- A) 24
- B) 12
- C) 6
- D) 4

<details><summary>Answer</summary>

**C.** `4!/(2!·2!) = 6`.
→ [Advanced theory](advanced.en.md#permutations-with-repeats)

</details>

## 7. 🟡 How many ways are there to solve `x₁ + x₂ + x₃ = 5` in non-negative integers?

- A) 10
- B) 15
- C) 21
- D) 25

<details><summary>Answer</summary>

**C.** "Stars and bars": `C(5 + 2, 2) = 21`.
→ [Advanced theory](advanced.en.md#stars-and-bars)

</details>

## 8. 🟡 A disease occurs in 1% of people; a test detects 95% of the sick and wrongly fires for 5% of the healthy. What is the probability of the disease after a positive test?

- A) 95%
- B) About 16%
- C) 50%
- D) 5%

<details><summary>Answer</summary>

**B.** `19/118 ≈ 0.161`: there are far more healthy people, so most positive tests are false.
→ [Advanced theory](advanced.en.md#bayes-formula)

</details>

## 9. 🟡 In the Monty Hall problem with an empty door opened, it is better to:

- A) Keep the choice
- B) Switch: the probability of winning is `2/3`
- C) The chances are equal
- D) Depends on the door

<details><summary>Answer</summary>

**B.** An exact count over all outcomes gives `1/3` without switching and `2/3` with switching.
→ [Advanced theory](advanced.en.md#the-monty-hall-problem)

</details>

## 10. 🟡 What is the average number of fixed points of a random permutation of `n` elements?

- A) `n`
- B) `1`
- C) `1/n`
- D) `n/2`

<details><summary>Answer</summary>

**B.** By linearity of expectation: `n` positions at `1/n` each.
→ [Advanced theory](advanced.en.md#linearity-of-expectation)

</details>

## 11. 🔴 Why are "mutually exclusive" events not necessarily independent?

- A) They are always independent
- B) If events are mutually exclusive and have non-zero probabilities, `P(A∩B) = 0 ≠ P(A)P(B)`, so they are dependent
- C) Independence is undefined for mutually exclusive events
- D) Because of Bayes' formula

<details><summary>Answer</summary>

**B.** Example: "the first die shows 1" and "the first die shows 2".
→ [Expert theory](expert.en.md#4-mutually-exclusive-and-independent)

</details>

## 12. 🔴 After five heads in a row, the probability of heads on the next flip of a fair coin is:

- A) Less than `1/2`
- B) More than `1/2`
- C) Exactly `1/2`
- D) Depends on the length of the series

<details><summary>Answer</summary>

**C.** The flips are independent; the "gambler's fallacy" is the belief that tails "must" come up.
→ [Expert theory](expert.en.md#2-the-gamblers-fallacy)

</details>
