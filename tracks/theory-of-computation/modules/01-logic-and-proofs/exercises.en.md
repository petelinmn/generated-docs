---
title: "Exercises: logic and proofs"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 01-logic-and-proofs
part: 1
tags: [logic, quantifiers, induction, loop-invariant, sat]
status: draft
updated: 2026-12-09
---

# Exercises: logic and proofs

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Setup:

```python
from itertools import product

def implies(p, q):
    return (not p) or q
```

## 1. Negation of an implication

Check by enumeration that `¬(p → q)` is equivalent to `p ∧ ¬q`.

<details><summary>Hint</summary>

Enumerate the four pairs of values. See [equivalences](basics.en.md#equivalences).

</details>

<details><summary>Solution</summary>

```python
print(all((not implies(p, q)) == (p and not q) for p, q in product([False, True], repeat=2)))
```

```text
True
```

An implication is false exactly when the premise is true and the conclusion is false.

</details>

## 2. Quantifier order

On the set `D = range(3)` and the predicate `x != y` compute `∀x ∃y x≠y` and `∃y ∀x x≠y`. Explain the difference.

<details><summary>Hint</summary>

`all(any(...))` and `any(all(...))`. See [quantifier order](advanced.en.md#quantifier-order).

</details>

<details><summary>Solution</summary>

```python
D = range(3)
print(all(any(x != y for y in D) for x in D), any(all(x != y for x in D) for y in D))
```

```text
True False
```

For each `x` there is a `y` different from it, but there is no single `y` different from all the `x`: among the `x` there is `y` itself.

</details>

## 3. Induction: the sum of odd numbers

Prove by induction that `1 + 3 + … + (2n − 1) = n²`, and check the formula for `n < 200`.

<details><summary>Hint</summary>

Base `n = 0`; step: `n² + (2n + 1) = (n + 1)²`. See [induction](basics.en.md#induction).

</details>

<details><summary>Solution</summary>

Base: for `n = 0` the sum is empty and equals `0 = 0²`.
Step: suppose it holds for `n`. Then `1 + … + (2n−1) + (2n+1) = n² + 2n + 1 = (n+1)²`.

A check by running (not a proof):

```python
print(all(sum(2 * k - 1 for k in range(1, n + 1)) == n * n for n in range(0, 200)))
```

```text
True
```

</details>

## 4. Invariant: fast exponentiation

For a fast exponentiation function state a loop invariant and check it with an `assert`.

<details><summary>Hint</summary>

`result`, `base`, `exp` are stored; the invariant is `result * base**exp == x**n`. See [invariants](advanced.en.md#invariants-and-correctness).

</details>

<details><summary>Solution</summary>

```python
def power(x, n):
    result, base, exp = 1, x, n
    while exp > 0:
        assert result * base ** exp == x ** n      # invariant
        if exp % 2 == 1:
            result *= base
        base *= base
        exp //= 2
    assert result == x ** n                        # invariant + exp == 0
    return result

print(power(3, 13), power(2, 0), power(5, 1))
```

```text
1594323 1 5
```

Before the loop `1 · x^n = x^n`. An iteration preserves the invariant: for an odd `exp` the factor moves into `result`, for an even one `base²` to the power `exp/2` gives the same value. The variant `exp` strictly decreases, and at `exp = 0` the invariant gives `result = x^n`.

</details>

## 5. "Exactly one" as CNF

Write the condition "exactly one of three variables is true" in CNF and find all assignments by enumeration.

<details><summary>Hint</summary>

"At least one": `[1, 2, 3]`; "at most one": pairwise bans `[-1, -2]`, `[-1, -3]`, `[-2, -3]`.

</details>

<details><summary>Solution</summary>

```python
cnf = [[1, 2, 3], [-1, -2], [-1, -3], [-2, -3]]
models = [v for v in product([False, True], repeat=3)
          if all(any(v[abs(l) - 1] == (l > 0) for l in c) for c in cnf)]
print(models)
```

```text
[(False, False, True), (False, True, False), (True, False, False)]
```

Exactly three assignments: one for each true variable.

</details>
