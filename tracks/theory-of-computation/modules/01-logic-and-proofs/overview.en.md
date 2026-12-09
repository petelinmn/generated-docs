---
title: "Logic and proofs"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 01-logic-and-proofs
part: 1
levels: [1, 2, 3, 4]
tags: [logic, proofs, induction, loop-invariant, predicates, sat]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Logic and proofs

🌐 [Русский](overview.ru.md) · **English**

## In brief

Logic gives a precise language for statements about programs, and a proof is a way to be sure a statement holds for **all** inputs, not only the ones that were checked. The module covers propositions and connectives, implication, quantifiers, mathematical induction and loop invariants — the main tool for proving algorithms correct.

## Key ideas

- A proposition is true or false; the connectives `not`, `and`, `or`, `if…then` are defined by truth tables.
- The implication `p → q` is false only when `p` is true and `q` is false; it is equivalent to its contrapositive `¬q → ¬p`, but not to the converse `q → p`.
- Quantifiers: "for all" (`all`) and "there exists" (`any`); quantifiers of different kinds cannot be swapped; `all` over an empty collection is true.
- Testing on examples proves nothing: the polynomial `n² + n + 41` gives primes for `n = 0…39`, and a composite for `n = 40`.
- Induction: a base case plus a step prove the statement for all `n`.
- A loop invariant is a condition true before the loop and after every iteration; together with the exit condition it gives the result.
- Satisfiability of a formula (SAT) is the problem on which complexity theory is built.

## Minimal example

```python
from itertools import product

def implies(p, q): return (not p) or q

for p, q in product([True, False], repeat=2):
    print(int(p), int(q), "|", int(implies(p, q)))
```

```text
1 1 | 1
1 0 | 0
0 1 | 1
0 0 | 1
```

## When to use and when not to

- ✅ Stating and proving the correctness of algorithms, `if` conditions, constraints in schemas and queries.
- ✅ Finding reasoning errors: the converse implication, the wrong quantifier order, the empty case.
- ❌ A full formal proof for routine code is overkill: an invariant and tests are enough.
- ❌ Enumerating values does not replace a proof for infinite domains.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | connectives, implication, equivalences, quantifiers, induction, a loop invariant |
| [2. Advanced](advanced.en.md) | tautologies and satisfiability, inference rules, quantifier order, strong and structural induction, algorithm invariants, SAT and DPLL |
| [3. Expert](expert.en.md) | reference of laws and rules, soundness and completeness, Python gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 01 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 01 level 6` |

## Related materials

- Next: [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md); [09 · Complexity classes](../09-complexity-classes/overview.en.md) (SAT and NP-completeness).
- Application: [algorithms: complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md); [algorithms: recursion and binary search](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md).
