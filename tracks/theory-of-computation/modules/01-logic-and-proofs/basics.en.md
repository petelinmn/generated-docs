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
updated: 2026-12-24
---

# Logic and proofs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** school mathematics, Python basics · **Time:** ~2 h

## What this module is about

This module opens the track: it assumes school mathematics and the basics of Python. The task is to learn to reason precisely about conditions in code and to answer the question “is this true for all inputs”. By the end of the module the reader can:

- build truth tables and check the equivalence of conditions;
- apply De Morgan's laws and the contrapositive when refactoring;
- read the quantifiers “for all” and “there exists” and their negation;
- prove statements by induction and state a loop invariant.

## The model: a condition as a formula, a proof as a chain of steps

A **proposition** is a statement that is either true or false. A condition in an `if` is exactly such a proposition built from simple ones with **connectives** (not, and, or, “if… then”). Two formulas are **equivalent** if they give the same values for any values of the variables: then one can be replaced with the other and the behaviour of the program does not change. The analogy is algebra: `2(x + 3)` and `2x + 6` are written differently but express one number; the laws of logic play the role of the rules for expanding brackets. A statement is proved, not checked, for all inputs at once: by a **truth table** for a finite number of variables (enumeration), by **induction** for an infinite sequence of values, by an **invariant** for a loop.

```mermaid
flowchart LR
  F["condition in code"] --> T["truth table<br/>(finite enumeration)"]
  F --> I["induction / invariant<br/>(infinitely many inputs)"]
  T --> E["equivalent or a counterexample"]
  I --> E
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries.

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

## A scenario: checking a condition refactoring and a loop invariant

An access rule in an application: access is denied to blocked users and to guests without verification. It is written as `not (blocked or (guest and not verified))`. Two refactoring variants are checked by enumerating all 8 combinations of the variables; the function `counterexample` returns the first combination where the formulas differ. Then a consequence (`implies`) and a loop invariant in binary search are checked.

`app.py`:

```python
from itertools import product

def counterexample(f, g, names):
    """Return the first assignment where f and g differ, or None if they are equivalent."""
    for values in product([False, True], repeat=len(names)):
        env = dict(zip(names, values))
        if f(**env) != g(**env):
            return env
    return None

names = ["blocked", "guest", "verified"]

# Original rule from the code base
def original(blocked, guest, verified):
    return not (blocked or (guest and not verified))

# Refactoring 1: De Morgan applied twice
def refactor_1(blocked, guest, verified):
    return (not blocked) and ((not guest) or verified)

# Refactoring 2: "distributed" the negation but kept the connectives
def refactor_2(blocked, guest, verified):
    return (not blocked) or ((not guest) and verified)

print("refactor_1:", counterexample(original, refactor_1, names))
print("refactor_2:", counterexample(original, refactor_2, names))

# A rule is stricter than another if it implies it
def implies(p, q):
    return (not p) or q

print("original -> not blocked holds always:",
      all(implies(original(**dict(zip(names, v))), not v[0]) for v in product([False, True], repeat=3)))

# Loop invariant: binary search keeps the target inside xs[lo:hi]
def search(xs, target):
    lo, hi = 0, len(xs)
    while lo < hi:
        assert target not in xs[:lo] and target not in xs[hi:]   # invariant
        mid = (lo + hi) // 2
        if xs[mid] < target:
            lo = mid + 1
        elif xs[mid] > target:
            hi = mid
        else:
            return mid
    return -1

xs = [2, 3, 5, 7, 11, 13, 17]
print([search(xs, t) for t in (2, 11, 17, 4, 20)])
```

```text
refactor_1: None
refactor_2: {'blocked': False, 'guest': True, 'verified': False}
original -> not blocked holds always: True
[0, 4, 6, -1, -1]
```

### Walkthrough

- `refactor_1` gives `None`: there is no counterexample, the formulas are equivalent. These are De Morgan's laws: `¬(a ∨ b) ≡ ¬a ∧ ¬b` and `¬(g ∧ ¬v) ≡ ¬g ∨ v`. For three variables the enumeration is exhaustive (8 table rows), so the answer is a proof, not a check on examples.
- `refactor_2` gives the counterexample `blocked=False, guest=True, verified=False`: the original rule denies access (an unverified guest) and the “refactoring” allows it, because the connective `or` inside was not changed to `and`. One counterexample refutes equivalence.
- `original → not blocked` holds for all rows: any allowed access means “not blocked”. The consequence is checked by enumeration.
- Binary search returns `[0, 4, 6, -1, -1]`: indexes of the found values and `-1` for absent ones. The `assert` inside the loop checks the invariant: the target does not lie outside the window `xs[lo:hi]`. It holds before the loop and after each step; when the window is empty (`lo == hi`), the invariant means the value is not in the array.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| simplify or rewrite a condition | truth table, De Morgan's laws | “by eye” without checking |
| a statement about all natural numbers | induction | checking the first 1000 numbers |
| prove a loop correct | an invariant and the exit condition | running a few tests |
| find a mistake in a condition | a search for a counterexample | a search for confirming examples |
| many variables (30 or more) | a SAT solver, symbolic checking | enumerating a table: 2³⁰ rows is already long |

Comparison with analogues: Checking conditions by enumeration is automated by tests: [property-based testing](../../../testing/overview.en.md) picks counterexamples randomly, and a truth table enumerates all values. Loop invariants underlie [recursion and binary search](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md) and the proofs of correctness of [algorithms](../../../algorithms/overview.en.md); the same ideas — preconditions and postconditions — formalise contracts in [software design](../../../software-design/overview.en.md). For programs where enumeration is impossible, automatic provers and SAT solvers are used; the question “can a problem be solved at all” is covered in [computability theory](../08-turing-machines/overview.en.md).

## Try it yourself

1. In `refactor_2` replace the `or` between the two parts with `and`. What will `counterexample` show?
2. Add a fourth variable `admin` and the rule “an administrator is always allowed”. How many rows will `counterexample` enumerate?
3. Replace `hi = mid` with `hi = mid - 1` in `search`. Will the invariant break?

<details>
<summary>Answers</summary>

1. The result is `(not blocked) and ((not guest) and verified)`: the condition is too strict (an ordinary user without `verified` does not pass), a counterexample is found, for example at `blocked=False, guest=False, verified=False`. A counterexample is the fastest way to show that a refactoring is wrong.
2. There are four variables, so 2⁴ = 16 rows: the number of rows doubles with each variable. That is why enumeration suits only a small number of variables.
3. The invariant breaks. `hi` in this implementation is an exclusive bound, and the value `mid - 1` drops the element `xs[mid - 1]` from the window. A run shows the consequences: `search(xs, 2)` and `search(xs, 11)` return `-1` although the numbers are in the array, and on `search(xs, 5)` the invariant `assert` fires. The invariant catches the mistake earlier than it shows in the result.

</details>

## Summary

- A condition in code is a logical formula; equivalent formulas can be substituted for each other.
- De Morgan's laws change both the connective and the negation; an implication is equivalent to its contrapositive but not to its converse.
- Finite enumeration (a truth table) proves equivalence, one counterexample refutes it.
- The quantifier “for all” is `all`, “there exists” is `any`; for an empty set the first is true, the second false.
- Statements about infinitely many values are proved by induction, and the correctness of a loop by an invariant.

**Next:** what the objects formulas talk about are built from — sets, relations and functions — is in [module 02](../02-sets-relations-functions/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md); the next module is [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md).
- [Algorithms: recursion and binary search](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md) — induction and recursion.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: Boolean operations](https://docs.python.org/3/reference/expressions.html#boolean-operations), [`all`](https://docs.python.org/3/library/functions.html#all), [`any`](https://docs.python.org/3/library/functions.html#any)
