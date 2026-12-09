---
title: "Quiz: logic and proofs"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 01-logic-and-proofs
part: 1
tags: [logic, implication, quantifiers, induction, loop-invariant]
status: draft
updated: 2026-12-09
---

# Quiz: logic and proofs

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The mark: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When is the implication `p → q` false?

- A) When `p` is false
- B) When `p` is true and `q` is false
- C) When `p` and `q` are both false
- D) When `q` is true

<details><summary>Answer</summary>

**B.** When `p` is false the implication is true whatever `q` is.
→ [Basic theory](basics.en.md#implication)

</details>

## 2. 🟢 Which statement is equivalent to `p → q`?

- A) `q → p`
- B) `¬p → ¬q`
- C) `¬q → ¬p`
- D) `p ∧ q`

<details><summary>Answer</summary>

**C.** The contrapositive. A is the converse, B the inverse; neither is equivalent.
→ [Basic theory](basics.en.md#implication)

</details>

## 3. 🟢 What is `¬(p ∧ q)` equal to?

- A) `¬p ∧ ¬q`
- B) `¬p ∨ ¬q`
- C) `p ∨ q`
- D) `¬p → q`

<details><summary>Answer</summary>

**B.** De Morgan's law; the connective changes to `∨`.
→ [Basic theory](basics.en.md#equivalences)

</details>

## 4. 🟢 What does `all(x > 100 for x in [])` return?

- A) `False`
- B) `True`
- C) An error
- D) `None`

<details><summary>Answer</summary>

**B.** For an empty collection "for all" is true (vacuous truth); `any` over an empty collection gives `False`.
→ [Basic theory](basics.en.md#quantifiers)

</details>

## 5. 🟢 Why does "`n² + n + 41` is prime for `n = 0…39`" not prove that it is always prime?

- A) It is false for `n = 0`
- B) A finite number of checks does not prove a general statement: at `n = 40` the number is composite
- C) For `n > 39` the formula is undefined
- D) You only need to prove it for even `n`

<details><summary>Answer</summary>

**B.** `40² + 40 + 41 = 1681 = 41²`.
→ [Basic theory](basics.en.md#induction)

</details>

## 6. 🟡 What about the statement "`p → q` and `q`, hence `p`"?

- A) It is modus ponens
- B) It is the error "affirming the consequent": at `p = false`, `q = true` the premises are true and the conclusion is false
- C) It is modus tollens
- D) It is De Morgan's law

<details><summary>Answer</summary>

**B.** A table check shows the single counter-example `(false, true)`.
→ [Advanced theory](advanced.en.md#inference-rules)

</details>

## 7. 🟡 Which of the statements is stronger?

- A) `∀x ∃y P(x, y)`
- B) `∃y ∀x P(x, y)`
- C) They are equivalent
- D) It depends on the programming language

<details><summary>Answer</summary>

**B.** In the second there is a single `y` for all `x`; it implies the first, but not the other way round.
→ [Advanced theory](advanced.en.md#quantifier-order)

</details>

## 8. 🟡 What is special about strong induction?

- A) The step can be omitted
- B) In the step you may rely on `P(k)` for all `k < n`
- C) Checking 10 values is enough
- D) It applies only to sums

<details><summary>Answer</summary>

**B.** This is how to prove that every `n ≥ 2` is a product of primes.
→ [Advanced theory](advanced.en.md#strong-and-structural-induction)

</details>

## 9. 🟡 What is needed to prove a `while` loop correct?

- A) Just run tests
- B) An invariant: true before the loop, preserved by an iteration, with the exit condition giving the result; plus a decreasing quantity for termination
- C) Just estimate the running time
- D) Just make sure there is no `break`

<details><summary>Answer</summary>

**B.** It is induction on the number of iterations.
→ [Advanced theory](advanced.en.md#invariants-and-correctness)

</details>

## 10. 🟡 How does DPLL work?

- A) It sorts the clauses
- B) It substitutes values from unit clauses, then tries both values of a chosen variable; an empty clause means going back
- C) It builds the full truth table
- D) It uses only resolution

<details><summary>Answer</summary>

**B.** It is enumeration with unit propagation.
→ [Advanced theory](advanced.en.md#satisfiability-and-the-dpll-solver)

</details>

## 11. 🔴 What does `~True` do in Python?

- A) Returns `False`
- B) Returns `-2`, and in 3.15 raises a `DeprecationWarning`
- C) Raises an exception
- D) Returns `None`

<details><summary>Answer</summary>

**B.** It is a bitwise inversion of an integer; `not` is needed for negation.
→ [Expert theory](expert.en.md#1-the-tilde-is-not-negation)

</details>

## 12. 🔴 What is known about the complexity of SAT for CNF formulas?

- A) It is always solved in polynomial time
- B) It is an NP-complete problem: solvers use enumeration with heuristics, exponential in the worst case
- C) It is undecidable
- D) `n²` table rows are needed

<details><summary>Answer</summary>

**B.** Enumerating the table is `2ⁿ` rows; DPLL/CDCL are effective in practice, but not in the worst case.
→ [Expert theory](expert.en.md#decidability)

</details>
