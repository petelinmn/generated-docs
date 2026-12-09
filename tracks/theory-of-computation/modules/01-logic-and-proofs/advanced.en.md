---
title: "Logic and proofs: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 01-logic-and-proofs
part: 1
tags: [logic, tautology, satisfiability, inference, strong-induction, structural-induction, invariants, sat, dpll]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Logic and proofs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

All examples were run on Python 3.15 (3.12+ will do). The `implies` function and the `product` import are from the [basic level](basics.en.md#propositions-and-connectives).

## Tautologies and satisfiability

A formula is a **tautology** if it is true for any values of the variables; **satisfiable** if it is true for at least one assignment; **contradictory** if it is never satisfiable. All three are checked by enumerating the `2ⁿ` rows of the table:

```python
def table(f, n):
    return [(v, f(*v)) for v in product([False, True], repeat=n)]

taut = lambda f, n: all(r for _, r in table(f, n))
sat  = lambda f, n: any(r for _, r in table(f, n))

print(taut(lambda p: p or not p, 1))                              # excluded middle
print(sat(lambda p: p and not p, 1))                              # contradiction
print(taut(lambda p, q: implies(implies(implies(p, q), p), p), 2))  # Peirce's law
```

```text
True
False
True
```

The number of rows grows as a power of two: `[2**n for n in (10, 20, 30, 40)]` — `[1024, 1048576, 1073741824, 1099511627776]`. Enumeration suits small `n`; for large ones clever algorithms are needed (see DPLL below).

## Inference rules

A piece of reasoning is valid if its formula is a tautology.

```python
f = lambda p, q, r: implies(implies(p, q) and implies(q, r), implies(p, r))   # hypothetical syllogism
g = lambda p, q: implies(implies(p, q) and q, p)                               # affirming the consequent
print(taut(f, 3))
print(taut(g, 2), [v for v, r in table(g, 2) if not r])
```

```text
True
False [(False, True)]
```

- A **chain of implications** (`p → q`, `q → r` ⟹ `p → r`) is valid.
- **Affirming the consequent** (`p → q`, `q` ⟹ `p`) is an error: the counter-example is `p = false`, `q = true`.
- Valid rules: *modus ponens* (`p → q`, `p` ⟹ `q`), *modus tollens* (`p → q`, `¬q` ⟹ `¬p`).

## Quantifier order

Quantifiers of different kinds cannot be swapped:

```python
D = range(3)
print(all(any(x == y for y in D) for x in D))       # for every x there is y equal to it
print(any(all(x == y for x in D) for y in D))       # there is y equal to every x
R = range(-2, 3)
print(all(any(x + y == 0 for y in R) for x in R))   # every x has an opposite
print(any(all(x + y == 0 for x in R) for y in R))   # one y opposite to all x
```

```text
True
False
True
False
```

`∀x ∃y P(x, y)` is weaker than `∃y ∀x P(x, y)`: in the second there is a single `y` for everyone. Such mistakes show up in the wordings "every user has a role" and "there is a role that every user has".

## Strong and structural induction

**Strong induction:** in the step you may use the truth of `P(k)` for **all** `k < n`. This is how to prove that every `n ≥ 2` is a product of primes: if `n` is composite it equals `a·b` with `a, b < n`, and the assumption applies to them.

```python
import math

def factor(n):
    f, d = [], 2
    while n > 1:
        while n % d == 0:
            f.append(d); n //= d
        d += 1
    return f

print(all(math.prod(factor(n)) == n for n in range(2, 1000)), factor(360))
```

```text
True [2, 2, 2, 3, 3, 5]
```

**Structural induction** goes by how an object is built (a tree, an expression, a list): the base is the simplest objects, the step is the composite ones made of already proven ones. Statement: a full binary tree has one more leaf than internal nodes.

```python
def trees(n):                      # all full binary trees with n internal nodes
    if n == 0:
        yield None; return
    for k in range(n):
        for l in trees(k):
            for r in trees(n - 1 - k):
                yield (l, r)

def internal(t): return 0 if t is None else 1 + internal(t[0]) + internal(t[1])
def leaves(t):   return 1 if t is None else leaves(t[0]) + leaves(t[1])

print(all(leaves(t) == internal(t) + 1 for n in range(0, 8) for t in trees(n)))
print(sum(1 for _ in trees(5)))
```

```text
True
42
```

The number of trees with 5 internal nodes is 42 (a Catalan number).

## Invariants and correctness

A proof of correctness of a loop has three points: the invariant is true **before** the loop, is **preserved** by an iteration, and together with the exit condition gives the **result**. Termination needs a **decreasing quantity** (a variant): a non-negative integer that strictly decreases on each iteration.

Binary search for the first element `≥ x`: the invariant — to the left of `lo` all elements are less than `x`, to the right of `hi` — not less.

```python
def bsearch(a, x):
    lo, hi = 0, len(a)
    while lo < hi:
        assert all(a[i] < x for i in range(0, lo)) and all(a[i] >= x for i in range(hi, len(a)))
        mid = (lo + hi) // 2
        if a[mid] < x:
            lo = mid + 1
        else:
            hi = mid
    return lo

a = [1, 3, 3, 5, 8]
print([bsearch(a, x) for x in (0, 3, 4, 9)])
```

```text
[0, 1, 3, 5]
```

The variant is `hi − lo`, and it strictly decreases. Euclid's algorithm: the invariant `gcd(x, y) = gcd(a, b)`, the variant is `y`:

```python
def gcd(a, b):
    x, y = a, b
    while y:
        assert math.gcd(x, y) == math.gcd(a, b)
        x, y = y, x % y
    return x

print(gcd(48, 18), gcd(17, 5))
def gcd_trace(a, b):
    out = []
    while b:
        out.append(b); a, b = b, a % b
    return out
print(gcd_trace(1071, 462))
```

```text
6 1
[462, 147, 21]
```

The values of `y` strictly decrease (462 → 147 → 21 → 0), so the loop terminates.

## Satisfiability and the DPLL solver

A formula in **conjunctive normal form (CNF)** is written as a list of disjunctions (clauses) of literals: `[[1, 2], [-1, 3]]` is `(x₁ ∨ x₂) ∧ (¬x₁ ∨ x₃)`. The **DPLL** algorithm: while there is a clause with one literal (a *unit* clause), its value is forced, so substitute it; otherwise pick a variable and try both values.

```python
def dpll(cnf, assign=None):
    assign = dict(assign or {})
    cnf = [list(c) for c in cnf]
    while True:
        unit = next((c[0] for c in cnf if len(c) == 1), None)
        if unit is None:
            break
        assign[abs(unit)] = unit > 0
        new = []
        for c in cnf:
            if unit in c:
                continue
            c2 = [l for l in c if l != -unit]
            if not c2:
                return None            # empty clause: conflict
            new.append(c2)
        cnf = new
    if not cnf:
        return assign
    v = abs(cnf[0][0])
    for val in (True, False):
        r = dpll(cnf + [[v if val else -v]], assign)
        if r is not None:
            return r
    return None

print(dpll([[1, 2], [-1, 3], [-2, -3], [2, 3]]))
print(dpll([[1], [-1, 2], [-2]]))
```

```text
{1: True, 3: True, 2: False}
None
```

The result for the first formula is the assignment `x₁ = true, x₂ = false, x₃ = true`; the second is unsatisfiable. A check of the solver against enumeration on 300 random formulas with 3 literals per clause (a deterministic pseudo-random generator): the satisfiability answers matched in all 300 cases, and the assignments found passed the check. (All 300 formulas turned out satisfiable, so checking unsatisfiable cases is limited to the example above.)

## Best practices

- ✅ State the invariant before the loop code.
- ✅ Check the invariant with `assert` while debugging (and remove them from hot paths).
- ✅ For quantifier order, test on a small example, as in the section above.
- ✅ Always consider the empty case and the boundaries.

## Common mistakes

- ❌ Induction without a base or with a wrong base → ✅ check the smallest `n`.
- ❌ A step that uses what is being proven → ✅ the step relies only on `P(n)`.
- ❌ An invariant too weak to give the result after the loop → ✅ strengthen it.
- ❌ No decreasing quantity → ✅ prove termination separately.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [09 · Complexity classes](../09-complexity-classes/overview.en.md) — SAT and NP-completeness; [Algorithms: binary search](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: DPLL algorithm](https://en.wikipedia.org/wiki/DPLL_algorithm), [Loop invariant](https://en.wikipedia.org/wiki/Loop_invariant)
