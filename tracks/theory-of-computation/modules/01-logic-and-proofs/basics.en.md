---
title: "Logic and proofs: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 01-logic-and-proofs
part: 1
tags: [logic, implication, quantifiers, induction, loop-invariant]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Logic and proofs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** school mathematics, Python basics · **Time:** ~2 h

All examples were run on Python 3.15 (3.12+ will do).

## Why this matters

Every condition in code is a logical proposition. Errors like "`if not (a and b)` is not the same as `if not a and not b`" or "the loop works on my tests" are logical ones. A proof answers "is it true for all inputs?", not "is it true for the ones I tried?".

## Propositions and connectives

A **proposition** is a statement that is true or false. Connectives: `¬p` (not), `p ∧ q` (and), `p ∨ q` (or), `p → q` (if `p`, then `q`). In Python: `not`, `and`, `or` and a function for implication.

```python
from itertools import product

def implies(p, q):
    return (not p) or q

print("p q | p->q  q->p  not q->not p")
for p, q in product([True, False], repeat=2):
    print(int(p), int(q), "|", int(implies(p, q)), int(implies(q, p)), int(implies(not q, not p)))
```

```text
p q | p->q  q->p  not q->not p
1 1 | 1 1 1
1 0 | 0 1 0
0 1 | 1 0 1
0 0 | 1 1 1
```

## Implication

`p → q` is false **only** when `p` is true and `q` is false. If the premise `p` is false, the implication is true whatever `q` is ("from falsehood anything follows"). The table shows:

- the columns `p → q` and `¬q → ¬p` (the contrapositive) coincide;
- the column `q → p` (the converse) is different: "if it rains, it is wet" does not give "if it is wet, it rains".

## Equivalences

Two formulas are equivalent if they take the same values for any values of the variables. This is checked by enumerating the table:

```python
vals = list(product([False, True], repeat=2))
print(all((not (p and q)) == ((not p) or (not q)) for p, q in vals))   # De Morgan 1
print(all((not (p or q)) == ((not p) and (not q)) for p, q in vals))   # De Morgan 2
print(all(implies(p, q) == implies(not q, not p) for p, q in vals))    # contrapositive
```

```text
True
True
True
```

De Morgan's laws: `¬(p ∧ q) ≡ ¬p ∨ ¬q` and `¬(p ∨ q) ≡ ¬p ∧ ¬q`.

## Quantifiers

A **predicate** is a proposition with a variable: `P(x) = "x > 0"`. The "for all" quantifier (`∀`) in Python is `all`, "there exists" (`∃`) is `any`.

```python
xs = range(1, 6)
print(all(x > 0 for x in xs), any(x > 4 for x in xs))
print(all(x > 0 for x in []), any(x > 0 for x in []))
```

```text
True True
True False
```

For an **empty** collection `∀` is true (there is no counter-example element) and `∃` is false. This is called *vacuous truth*.

Negation swaps the quantifier: `¬∀x P(x) ≡ ∃x ¬P(x)`. A check for `x ∈ 0..4`, `P(x) = "x is even"`: `(not all(P(x)...)) == any(not P(x)...)` gives `True`.

## Induction

Checking examples does not prove a general statement. A classic example: `n² + n + 41` is prime for `n = 0…39`, but not for `n = 40`.

```python
def isprime(m):
    return m > 1 and all(m % d for d in range(2, int(m ** .5) + 1))

print([n for n in range(0, 100) if not isprime(n * n + n + 41)][:3])
```

```text
[40, 41, 44]
```

**Mathematical induction** proves a statement `P(n)` for all `n ≥ 0` in two steps:

1. **Base:** `P(0)` is true.
2. **Step:** `P(n)` implies `P(n + 1)`.

Example: `1 + 2 + … + n = n(n+1)/2`. Base: for `n = 0` both sides are 0. Step: `1 + … + n + (n+1) = n(n+1)/2 + (n+1) = (n+1)(n+2)/2`. A check on the first 200 values (not a proof, a control):

```python
print(all(sum(range(1, n + 1)) == n * (n + 1) // 2 for n in range(0, 200)))
print(all(sum(2 * k - 1 for k in range(1, n + 1)) == n * n for n in range(0, 200)))
```

```text
True
True
```

## Loop invariant

An **invariant** is a condition true before the loop and after each of its iterations. After the loop exits, the invariant and the stop condition together give the required result. It is induction on the number of iterations.

```python
def sum_to(n):
    s = 0
    i = 0
    assert s == i * (i + 1) // 2          # holds before the loop
    while i < n:
        i += 1
        s += i
        assert s == i * (i + 1) // 2      # invariant after each iteration
    return s

print(sum_to(10))
```

```text
55
```

At loop exit: `i = n`, and the invariant gives `s = n(n+1)/2`.

## Common beginner mistakes

- ❌ Thinking `p → q` gives `q → p` → ✅ only the contrapositive `¬q → ¬p` is equivalent.
- ❌ Proving a general statement by examples → ✅ induction or another proof.
- ❌ Forgetting the base case of induction → ✅ a step without a base proves nothing.
- ❌ Confusing `¬(p ∧ q)` with `¬p ∧ ¬q` → ✅ De Morgan's laws change the connective too.

## Related materials

- Next: [advanced theory](advanced.en.md); the next module is [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md).
- [Algorithms: recursion and binary search](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md) — induction and recursion.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: Boolean operations](https://docs.python.org/3/reference/expressions.html#boolean-operations), [`all`](https://docs.python.org/3/library/functions.html#all), [`any`](https://docs.python.org/3/library/functions.html#any)
