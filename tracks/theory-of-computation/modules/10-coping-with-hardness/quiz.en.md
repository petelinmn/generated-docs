---
title: "Quiz: coping with hard problems"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 10-coping-with-hardness
part: 3
tags: [approximation-algorithm, fpt, fptas, heuristic, sat-solver]
status: draft
updated: 2026-12-09
---

# Quiz: coping with hard problems

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Markers: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a ρ-approximation algorithm for minimization guarantee?

- A) The answer is no worse than `ρ·OPT` on every input
- B) The answer is no worse than `ρ·OPT` on average
- C) The answer is optimal for `ρ` percent of inputs
- D) Running time `O(ρ)`

<details><summary>Answer</summary>

**A.** The guarantee is about the worst case, not the average.
→ [Basic theory](basics.en.md#approximation-algorithms)

</details>

## 2. 🟢 How does the 2-approximation for vertex cover work?

- A) Take the vertices with the highest degree until all edges are covered
- B) While there is an uncovered edge, take both of its endpoints
- C) Take half of the vertices
- D) Take either endpoint of every edge

<details><summary>Answer</summary>

**B.** The chosen edges form a matching of size `k`; the optimum needs at least `k` vertices, the algorithm takes `2k`. Option D does not guarantee a cover, A does not give the constant 2.
→ [Basic theory](basics.en.md#vertex-cover-ratio-2)

</details>

## 3. 🟢 What is the guarantee of the greedy algorithm for set cover?

- A) The answer is no worse than 2·OPT
- B) The answer is no worse than `ln n · OPT` (approximately)
- C) It is always optimal
- D) There are no guarantees

<details><summary>Answer</summary>

**B.** The ratio is `H(n) ≈ ln n`; on our example greedy took 3 sets instead of 2.
→ [Basic theory](basics.en.md#set-cover-greedy-and-the-logarithm)

</details>

## 4. 🟢 How does a heuristic differ from an approximation algorithm?

- A) A heuristic is always faster
- B) An approximation algorithm has a proved quality guarantee, a heuristic does not
- C) A heuristic is always more accurate
- D) They do not differ

<details><summary>Answer</summary>

**B.** A heuristic may be good in practice, but it has no proved guarantee.
→ [Basic theory](basics.en.md#heuristics)

</details>

## 5. 🟢 What can be given up when facing an NP-hard problem?

- A) Only accuracy
- B) Speed, accuracy, generality or guarantees
- C) Only generality
- D) Nothing can be given up: the problem is undecidable

<details><summary>Answer</summary>

**B.** These are the four strategies. Option D is wrong: an NP-hard problem is decidable, just probably not quickly.
→ [Basic theory](basics.en.md#why-this-matters)

</details>

## 6. 🟡 Which algorithm counts as FPT?

- A) `O(n^k)`
- B) `O(2ᵏ · n²)`
- C) `O(n!)`
- D) `O(kⁿ)`

<details><summary>Answer</summary>

**B.** FPT is `f(k)·nᶜ`: the parameter does not affect the degree of `n`. Option A is XP (the parameter in the exponent).
→ [Advanced theory](advanced.en.md#parameterized-algorithms)

</details>

## 7. 🟡 What does Buss's rule do in the vertex cover kernel?

- A) Removes all vertices of degree 1
- B) Puts a vertex of degree greater than `k` into the cover and answers "no" if too many edges remain
- C) Sorts the vertices by degree
- D) Replaces the graph with a tree

<details><summary>Answer</summary>

**B.** Otherwise all its neighbors would have to be taken. After that, more than `k²` edges means the answer is "no".
→ [Advanced theory](advanced.en.md#kernelization)

</details>

## 8. 🟡 How does an FPTAS differ from a PTAS?

- A) They do not differ
- B) The time of an FPTAS is polynomial not only in `n` but also in `1/ε`
- C) An FPTAS gives an exact answer
- D) A PTAS works only for maximization

<details><summary>Answer</summary>

**B.** For a PTAS the degree of the polynomial may depend on `ε`; for an FPTAS it does not.
→ [Advanced theory](advanced.en.md#approximation-schemes)

</details>

## 9. 🟡 What condition is needed for the 2-approximation of metric TSP through a spanning tree?

- A) The graph is undirected and connected
- B) The triangle inequality holds
- C) All edges have the same length
- D) The number of cities is even

<details><summary>Answer</summary>

**B.** Without the triangle inequality a "shortcut" of the walk may lengthen the path, and the guarantee is lost.
→ [Advanced theory](advanced.en.md#metric-traveling-salesman-problem)

</details>

## 10. 🟡 What does unit propagation add to DPLL?

- A) Nothing significant
- B) If one literal remains in a clause, it must be true: this shortens the search
- C) Random choice of variables
- D) Replacement of the formula by an equivalent 2-CNF

<details><summary>Answer</summary>

**B.** On a chain of 30 implications this gave 1 node against 61 without propagation (see exercise 5).
→ [Advanced theory](advanced.en.md#sat-solvers)

</details>

## 11. 🔴 Is it true that general (non-metric) TSP is approximable within 1.5?

- A) Yes, by Christofides's algorithm
- B) No: if `P ≠ NP`, no approximation with a ratio depending on `n` can exist
- C) Yes, but only for even `n`
- D) Unknown

<details><summary>Answer</summary>

**B.** Christofides's algorithm requires the triangle inequality.
→ [Expert theory](expert.en.md#approximability-of-well-known-problems)

</details>

## 12. 🔴 Why does a random assignment give `7/8` of the satisfied clauses in MAX-3SAT?

- A) That is how the random number generator works
- B) A disjunction of three distinct variables is false on exactly one of eight assignments
- C) Because 3-SAT lies in P
- D) Because there are always 8 clauses

<details><summary>Answer</summary>

**B.** So the expected fraction of satisfied clauses is `7/8`, and doing better is NP-hard (Håstad).
→ [Expert theory](expert.en.md#2-a-random-assignment-already-gives-78)

</details>
