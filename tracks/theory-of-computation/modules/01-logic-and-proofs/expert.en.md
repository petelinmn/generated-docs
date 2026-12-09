---
title: "Logic and proofs: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 01-logic-and-proofs
part: 1
tags: [logic, soundness, completeness, normal-forms, resolution, sat, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Logic and proofs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### Equivalence laws

| Law | Formula |
|---|---|
| Double negation | `¬¬p ≡ p` |
| De Morgan | `¬(p ∧ q) ≡ ¬p ∨ ¬q`, `¬(p ∨ q) ≡ ¬p ∧ ¬q` |
| Commutativity, associativity | `p ∧ q ≡ q ∧ p`, `(p ∧ q) ∧ r ≡ p ∧ (q ∧ r)` (likewise for `∨`) |
| Distributivity | `p ∧ (q ∨ r) ≡ (p ∧ q) ∨ (p ∧ r)`, `p ∨ (q ∧ r) ≡ (p ∨ q) ∧ (p ∨ r)` |
| Implication | `p → q ≡ ¬p ∨ q ≡ ¬q → ¬p` |
| Equivalence | `p ↔ q ≡ (p → q) ∧ (q → p)` |
| Absorption | `p ∨ (p ∧ q) ≡ p`, `p ∧ (p ∨ q) ≡ p` |
| Excluded middle, contradiction | `p ∨ ¬p ≡ ⊤`, `p ∧ ¬p ≡ ⊥` |

### Inference rules

| Rule | Premises ⟹ conclusion |
|---|---|
| Modus ponens | `p → q`, `p` ⟹ `q` |
| Modus tollens | `p → q`, `¬q` ⟹ `¬p` |
| Hypothetical syllogism | `p → q`, `q → r` ⟹ `p → r` |
| Disjunctive syllogism | `p ∨ q`, `¬p` ⟹ `q` |
| Resolution | `p ∨ q`, `¬p ∨ r` ⟹ `q ∨ r` |
| Quantifier generalization | `∀x P(x)` ⟹ `P(a)`; `P(a)` ⟹ `∃x P(x)` |

Invalid "rules": affirming the consequent (`p → q`, `q` ⟹ `p`) and denying the antecedent (`p → q`, `¬p` ⟹ `¬q`).

### Normal forms

- **CNF** — a conjunction of disjunctions of literals; **DNF** — a disjunction of conjunctions.
- Every formula can be brought to CNF and DNF. The naive conversion can blow up the size exponentially; for satisfiability the Tseitin transformation is used (linear growth with extra variables).

### Functional completeness

All connectives can be expressed through `NAND` (and through `NOR`). Check:

```python
nand = lambda p, q: not (p and q)
NOT = lambda p: nand(p, p)
AND = lambda p, q: NOT(nand(p, q))
OR  = lambda p, q: nand(NOT(p), NOT(q))
print(all(NOT(p) == (not p) and AND(p, q) == (p and q) and OR(p, q) == (p or q)
          for p in (0, 1) for q in (0, 1)))
```

```text
True
```

## Internals

### Syntax and semantics

Logic distinguishes **derivability** (`⊢`: a formula can be obtained by the rules) from **truth** (`⊨`: a formula is true under all interpretations). A system is **sound** if `⊢` implies `⊨`, and **complete** if `⊨` implies `⊢`. For propositional logic and first-order logic the standard proof systems are sound and complete (Gödel's completeness theorem for first-order logic).

### Decidability

- For propositional logic satisfiability is **decidable** (by enumerating the table), but SAT is an NP-complete problem (the Cook–Levin theorem; see [09 · Complexity classes](../09-complexity-classes/overview.en.md)).
- For first-order logic the validity problem is **undecidable** but **semi-decidable**: a valid formula can be proved, an invalid one cannot always be recognized.

> ⚠️ Verify: the statements of Gödel's theorems (completeness, and incompleteness of arithmetic), the Cook–Levin theorem and the undecidability of first-order logic are given from textbooks and references; they were not proved or run here.

### Resolution

The resolution rule `(p ∨ q) ∧ (¬p ∨ r) ⟹ (q ∨ r)` gives a refutation proof: a CNF formula is unsatisfiable if and only if the empty clause can be derived from it by resolution. DPLL ([advanced level](advanced.en.md#satisfiability-and-the-dpll-solver)) is enumeration with unit propagation; modern CDCL solvers add learning from conflicts.

### The Curry–Howard correspondence

Proofs correspond to programs and statements to types: the implication `p → q` is a function type, `p ∧ q` is a pair. This is the basis of proof systems like Coq and Lean.

> ⚠️ Verify: the statement about the Curry–Howard correspondence is given from the literature without running.

## Gotchas

### 1. The tilde is not negation

For `bool` the `~` operator is the bitwise inversion of an integer: `~True` is `-2`, `~False` is `-1`; both values are "true". In Python 3.15 this raises a `DeprecationWarning` and will be removed in 3.16. Use `not` for negation.

```python
print(~True, ~False, not True)
```

```text
-2 -1 False
```

### 2. `all` and `any` over an empty collection

`all([])` is `True`, `any([])` is `False`. This is correct logic ("no counter-example"), but in code it leads to a "check" that checks nothing (for example, `all(x > 100 for x in [])`).

### 3. Quantifier order in code

`all(any(...))` and `any(all(...))` are different formulas (see the [advanced level](advanced.en.md#quantifier-order)).

### 4. `implies` and laziness

`(not p) or q` does not evaluate `q` if `p` is false. For a function without side effects this does not matter; for computations with side effects it is a difference.

### 5. Precedence

`not` binds tighter than `and`, and `and` tighter than `or`: `not a and b` is `(not a) and b`. Use parentheses in formulas with implication.

### 6. `True + True`

`bool` is a subclass of `int`: `True + True` is `2`, `True == 1` is true. Do not use arithmetic instead of logic.

### 7. Tempting examples

`n² + n + 41` is prime for `n = 0…39`, and composite for `n = 40`. No number of checked cases replaces a proof.

### 8. Induction with a false base or step

The well-known "proof" that "all horses are the same colour" fails in the step for `n = 1 → 2`: the intersection of two subsets is empty. Make sure the step holds for **every** `n`, including the small ones.

### 9. The cost of checking

A truth table has `2ⁿ` rows: for `n = 40` that is `1 099 511 627 776` rows.

## Trade-offs and alternatives

| Approach | When | Cost |
|---|---|---|
| Truth table | a few variables, a quick check | `2ⁿ` |
| DPLL / CDCL (a SAT solver) | large CNF formulas | exponential in the worst case |
| A manual proof (induction, invariant) | algorithms, infinite domains | effort |
| Checking examples / tests | quickly finding a bug | does not prove correctness |
| Interactive provers (Coq, Lean) | critical systems | a high entry barrier |

## Interview questions

<details><summary>1. When is the implication `p → q` false?</summary>

Only when `p` is true and `q` is false.
</details>

<details><summary>2. How does the converse differ from the contrapositive?</summary>

The contrapositive `¬q → ¬p` is equivalent to `p → q`; the converse `q → p` is a different statement.
</details>

<details><summary>3. What are a tautology and a satisfiable formula?</summary>

A tautology is true for any values of the variables; a satisfiable one — for at least one assignment.
</details>

<details><summary>4. Why is `all([])` true?</summary>

There is no element violating the condition; this is "vacuous truth".
</details>

<details><summary>5. How does `∀x ∃y P` differ from `∃y ∀x P`?</summary>

In the second there is a single `y` for all `x`: it is stronger than the first.
</details>

<details><summary>6. What does a proof by induction consist of?</summary>

A base and a step: `P(n)` implies `P(n+1)`. Without a base the step proves nothing.
</details>

<details><summary>7. How does strong induction differ from ordinary induction?</summary>

In the step you may use `P(k)` for all `k < n`, not only for `n − 1`.
</details>

<details><summary>8. What is a loop invariant and what must be proved?</summary>

A condition true before the loop and after each iteration; plus termination (a decreasing quantity) and that the invariant with the exit condition gives the result.
</details>

<details><summary>9. What is resolution?</summary>

The rule `(p ∨ q) ∧ (¬p ∨ r) ⟹ (q ∨ r)`; the empty clause means unsatisfiability.
</details>

<details><summary>10. How does DPLL work?</summary>

It propagates unit clauses; when there are none it picks a variable and tries both values; on an empty clause it backtracks.
</details>

<details><summary>11. What are soundness and completeness of a proof system?</summary>

Soundness: what is derivable is true. Completeness: what is true is derivable.
</details>

<details><summary>12. Why is SAT important for complexity theory?</summary>

It is the first problem proved NP-complete (the Cook–Levin theorem); other problems are reduced to it.
</details>

<details><summary>13. What does `~True` do in Python?</summary>

It returns `-2`: a bitwise inversion, not a logical negation; in 3.15 there is a `DeprecationWarning`.
</details>

## Cheat sheet

```text
p → q ≡ ¬p ∨ q ≡ ¬q → ¬p          (but not  q → p)
¬(p ∧ q) ≡ ¬p ∨ ¬q                ¬(p ∨ q) ≡ ¬p ∧ ¬q
¬∀x P ≡ ∃x ¬P                     ∀x ∃y ≠ ∃y ∀x
induction: base + step            invariant: before, kept, result + variant
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [09 · Complexity classes](../09-complexity-classes/overview.en.md); [Algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Boolean satisfiability problem](https://en.wikipedia.org/wiki/Boolean_satisfiability_problem), [Resolution](https://en.wikipedia.org/wiki/Resolution_(logic)), [Curry–Howard correspondence](https://en.wikipedia.org/wiki/Curry%E2%80%93Howard_correspondence)
- [Python: What's new in 3.15](https://docs.python.org/3.15/whatsnew/3.15.html)
