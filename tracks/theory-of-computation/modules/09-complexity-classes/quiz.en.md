---
title: "Quiz: complexity classes"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 09-complexity-classes
part: 3
tags: [complexity-classes, p-vs-np, np-complete, polynomial-reduction, certificate]
status: draft
updated: 2026-12-09
---

# Quiz: complexity classes

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Markers: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the letter N in NP stand for?

- A) Non-polynomial
- B) Nondeterministic
- C) Numeric
- D) Natural

<details><summary>Answer</summary>

**B.** NP — nondeterministic polynomial time. Option A is a common mistake: P ⊆ NP.
→ [Basic theory](basics.en.md#the-class-np)

</details>

## 2. 🟢 What is a certificate?

- A) A signature of the algorithm
- B) A short hint from which a "yes" answer is verified in polynomial time
- C) A proof that the problem is in P
- D) An estimate of the running time

<details><summary>Answer</summary>

**B.** For subset sum the certificate is the subset itself.
→ [Basic theory](basics.en.md#verification-versus-search)

</details>

## 3. 🟢 Which algorithm is considered efficient in theory?

- A) `O(2ⁿ)`
- B) `O(n!)`
- C) `O(n³)`
- D) Any one that runs fast on the tests

<details><summary>Answer</summary>

**C.** Polynomial time is considered efficient.
→ [Basic theory](basics.en.md#polynomial-and-exponential-time)

</details>

## 4. 🟢 By what factor does the running time of an `O(2ⁿ)` algorithm grow if one element is added?

- A) By 1
- B) By a factor of 2
- C) By a factor of `n`
- D) It does not change

<details><summary>Answer</summary>

**B.** `2ⁿ⁺¹ = 2·2ⁿ`.
→ [Basic theory](basics.en.md#polynomial-and-exponential-time)

</details>

## 5. 🟢 Is it true that P ≠ NP has been proved?

- A) Yes, in 1971
- B) No, the question is open
- C) The opposite is proved: P = NP
- D) The question is meaningless

<details><summary>Answer</summary>

**B.** It is one of the Millennium Prize problems.
→ [Basic theory](basics.en.md#the-main-question)

</details>

## 6. 🟡 What does `A ≤ₚ B` mean?

- A) `B` reduces to `A`
- B) `A` is turned into an input of `B` in polynomial time with the answer preserved: `B` is no easier than `A`
- C) `A` is in P
- D) `B` is solved faster than `A`

<details><summary>Answer</summary>

**B.** If `B` is solved quickly, `A` is solved quickly too.
→ [Advanced theory](advanced.en.md#polynomial-reduction)

</details>

## 7. 🟡 What is needed to prove the NP-completeness of a new problem?

- A) Reduce it to SAT
- B) Show that it is in NP, and reduce a known NP-complete problem to it
- C) Find a polynomial algorithm for it
- D) Solve it by brute force

<details><summary>Answer</summary>

**B.** The direction of the reduction is **from the known** hard problem **to the new one**; option A proves only membership in NP.
→ [Advanced theory](advanced.en.md#np-hardness-and-np-completeness)

</details>

## 8. 🟡 Which problem was the first proved NP-complete?

- A) Clique
- B) SAT
- C) Hamiltonian cycle
- D) Subset sum

<details><summary>Answer</summary>

**B.** The Cook–Levin theorem.
→ [Advanced theory](advanced.en.md#the-cooklevin-theorem)

</details>

## 9. 🟡 What is the sum of the size of a largest independent set and the size of a smallest vertex cover in a graph on `n` vertices?

- A) `n − 1`
- B) `n`
- C) `2n`
- D) Depends on the graph

<details><summary>Answer</summary>

**B.** The complement of an independent set is a vertex cover.
→ [Advanced theory](advanced.en.md#the-chain-3-sat-to-independent-set-to-clique)

</details>

## 10. 🟡 Which version of a problem is in P?

- A) 3-SAT
- B) 3-coloring
- C) 2-SAT
- D) Hamiltonian cycle

<details><summary>Answer</summary>

**C.** 2-SAT is solved in linear time; the others are NP-complete.
→ [Advanced theory](advanced.en.md#easy-and-hard-versions-of-one-problem)

</details>

## 11. 🔴 Is it true that the dynamic programming for subset sum in `O(n·T)` is polynomial?

- A) Yes
- B) No: it is pseudo-polynomial, `T` is exponential in the number of bits
- C) Yes, if `T` is even
- D) No: it is exponential in `n`

<details><summary>Answer</summary>

**B.** The size of the encoding of `T` is `log T` bits; a 24-bit target gave 22 million operations.
→ [Advanced theory](advanced.en.md#pseudo-polynomial-time)

</details>

## 12. 🔴 Why is the halting problem NP-hard but not NP-complete?

- A) It is in P
- B) All problems in NP reduce to it, but it is undecidable and therefore not in NP
- C) It has no certificate
- D) It is co-NP-complete

<details><summary>Answer</summary>

**B.** NP-completeness requires membership in NP, and NP ⊆ decidable.
→ [Expert theory](expert.en.md#3-np-hard-does-not-mean-membership-in-np)

</details>
