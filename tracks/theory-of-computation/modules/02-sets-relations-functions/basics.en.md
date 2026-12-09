---
title: "Sets, relations, functions: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 02-sets-relations-functions
part: 1
tags: [sets, power-set, cartesian-product, relations, equivalence-relation, functions]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Sets, relations, functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md) · **Time:** ~2 h

All examples were run on Python 3.15 (3.12+ will do).

## Why this matters

A database table is a set of rows, a foreign key is a function, "a user belongs to a group" is a relation, grouping by a value is equivalence classes. Clear definitions help not to confuse a "set", a "sequence" and a "mapping".

## Sets and operations

A **set** is a collection of distinct elements; order and repetitions do not matter. Operations: union `A ∪ B`, intersection `A ∩ B`, difference `A ∖ B`, symmetric difference `A △ B`, inclusion `A ⊆ B`.

```python
A = {1, 2, 3, 4}
B = {3, 4, 5}
print(A | B, A & B, A - B, A ^ B, A <= B, {3, 4} <= A, A.isdisjoint({9}))
print(len(A | B) == len(A) + len(B) - len(A & B))
print({x * x for x in range(6) if x % 2 == 0})
```

```text
{1, 2, 3, 4, 5} {3, 4} {1, 2} {1, 2, 5} False True True
True
{0, 16, 4}
```

The inclusion–exclusion rule for two sets: `|A ∪ B| = |A| + |B| − |A ∩ B|`. The notation `{x² | x even}` is a set comprehension in Python.

The empty set in Python is `set()`: `{}` creates a **dictionary**. The empty set is included in every set (`set() <= A`), a set is included in itself (`A <= A`), but not strictly (`A < A` is false).

## The power set and the Cartesian product

The **power set** `P(S)` is the set of all subsets. A set of `n` elements has `2ⁿ` subsets: each element is either in or out.

```python
from itertools import chain, combinations, product

def powerset(s):
    s = list(s)
    return [set(c) for c in chain.from_iterable(combinations(s, r) for r in range(len(s) + 1))]

P = powerset({1, 2, 3})
print(len(P), sorted(map(sorted, P)))
print([len(powerset(range(n))) for n in range(0, 6)])
```

```text
8 [[], [1], [1, 2], [1, 2, 3], [1, 3], [2], [2, 3], [3]]
[1, 2, 4, 8, 16, 32]
```

The **Cartesian product** `A × B` is all pairs `(a, b)`; it has `|A|·|B|` elements.

```python
print(sorted(product({1, 2}, {'a', 'b'})), len(list(product(range(3), range(4)))))
```

```text
[(1, 'a'), (1, 'b'), (2, 'a'), (2, 'b')] 12
```

De Morgan's laws for sets, in a universe `U`: `U ∖ (X ∪ Y) = (U ∖ X) ∩ (U ∖ Y)`.

```python
U = set(range(10)); X = {1, 2, 3}; Y = {3, 4, 5}
print(U - (X | Y) == (U - X) & (U - Y), U - (X & Y) == (U - X) | (U - Y))
```

```text
True True
```

## Relations

A **relation** `R` on a set `S` is a subset of `S × S`, that is, a set of pairs. The main properties:

| Property | Definition |
|---|---|
| reflexivity | `(a, a) ∈ R` for all `a` |
| symmetry | `(a, b) ∈ R` implies `(b, a) ∈ R` |
| antisymmetry | `(a, b) ∈ R` and `(b, a) ∈ R` imply `a = b` |
| transitivity | `(a, b) ∈ R` and `(b, c) ∈ R` imply `(a, c) ∈ R` |

Example: "numbers of the same parity" on `{1, 2, 3, 4}`.

```python
S = range(1, 5)
R = {(a, b) for a in S for b in S if (a - b) % 2 == 0}
refl = all((a, a) in R for a in S)
sym = all((b, a) in R for a, b in R)
trans = all((a, d) in R for a, b in R for c, d in R if b == c)
print(refl, sym, trans)
```

```text
True True True
```

## Equivalence relations

A relation that is reflexive, symmetric and transitive at once is an **equivalence**. It splits a set into disjoint **equivalence classes**: each element falls into exactly one class.

```python
def classes(S, R):
    seen, out = set(), []
    for a in S:
        if a in seen:
            continue
        c = {b for b in S if (a, b) in R}
        out.append(sorted(c)); seen |= c
    return out

print(classes(S, R))
```

```text
[[1, 3], [2, 4]]
```

The classes "even" and "odd" are exactly such a partition. Grouping by a value (`group by`) is the same thing: rows are equivalent if the value matches.

## Functions

A **function** `f: X → Y` assigns to each `x ∈ X` exactly one `y ∈ Y`. Kinds:

- an **injection** — different `x` give different `y`;
- a **surjection** — every `y ∈ Y` occurs as a value;
- a **bijection** — both; a bijection has an inverse function.

```python
def props(f, X, Y):
    inj = len({f(x) for x in X}) == len(X)
    sur = {f(x) for x in X} == set(Y)
    return inj, sur

X = range(5)
print(props(lambda x: x % 3, X, range(3)))          # surjection, not injection
print(props(lambda x: x + 1, X, range(1, 6)))       # bijection
print(props(lambda x: x * x, X, range(0, 17)))      # injection, not surjection
```

```text
(False, True)
(True, True)
(True, False)
```

The composition `g ∘ f` applies `f` first, then `g`; in general `g ∘ f ≠ f ∘ g`: with `f(x) = x + 1`, `g(x) = 2x` we get `[2, 4, 6, 8]` and `[1, 3, 5, 7]` for `x = 0…3`.

## Common beginner mistakes

- ❌ `{}` instead of `set()` for the empty set → ✅ `{}` is a dictionary.
- ❌ Treating the order of set elements as meaningful → ✅ the order is undefined.
- ❌ Confusing a relation with a function → ✅ a function gives each `x` exactly one `y`.
- ❌ Forgetting to check all three properties of an equivalence → ✅ reflexivity, symmetry, transitivity.

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md).
- [Algorithms: hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) — sets in programs.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: set types](https://docs.python.org/3/library/stdtypes.html#set-types-set-frozenset), [`itertools`](https://docs.python.org/3/library/itertools.html)
