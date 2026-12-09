---
title: "Sets, relations, functions: advanced"
lang: en
track: theory-of-computation
kind: module
doc: advanced
slug: 02-sets-relations-functions
part: 1
tags: [partial-order, transitive-closure, pigeonhole, cardinality, countable, cantor]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Sets, relations, functions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

All examples were run on Python 3.15 (3.12+ will do).

## Partial orders

A **partial order** is a reflexive, antisymmetric and transitive relation. "Partial" because not all pairs are comparable. Example: divisibility on `1…12`.

```python
from itertools import product

D = {(a, b) for a in range(1, 13) for b in range(1, 13) if b % a == 0}   # a divides b
print(all((a, a) in D for a in range(1, 13)))
print(all(not ((a, b) in D and (b, a) in D) or a == b for a, b in product(range(1, 13), repeat=2)))
print(all((a, d) in D for a, b in D for c, d in D if b == c))
print((2, 3) in D, (3, 2) in D)
```

```text
True
True
True
False False
```

The first three `True` are reflexivity, antisymmetry, transitivity; `2` and `3` are **incomparable**.

A **Hasse diagram** contains only the "covering" pairs `a < b` with no third element between them:

```python
cover = [(a, b) for a, b in D if a != b
         and not any(c not in (a, b) and (a, c) in D and (c, b) in D for c in range(1, 13))]
print(sorted(cover))
print([a for a in range(1, 13) if not any(b != a and (a, b) in D for b in range(1, 13))])
```

```text
[(1, 2), (1, 3), (1, 5), (1, 7), (1, 11), (2, 4), (2, 6), (2, 10), (3, 6), (3, 9), (4, 8), (4, 12), (5, 10), (6, 12)]
[7, 8, 9, 10, 11, 12]
```

The second line is the **maximal** elements (nothing comes after them): `7, 8, 9, 10, 11, 12`. There is one minimal element — `1`. A maximal element need not be the greatest: here there is no greatest. An order in which any two elements are comparable is called **linear** (total).

Partial orders express dependencies: a project build, a migration graph, package dependencies; an execution order is their **topological sort**.

## Transitive closure

The **transitive closure** of a relation is the smallest transitive relation containing it. Warshall's algorithm: for each intermediate `k` add `(i, j)` if there are `(i, k)` and `(k, j)`.

```python
def closure(S, R):
    R = set(R)
    for k in S:
        for i in S:
            for j in S:
                if (i, k) in R and (k, j) in R:
                    R.add((i, j))
    return R

E = {(1, 2), (2, 3), (3, 4)}
print(sorted(closure(range(1, 5), E)))
```

```text
[(1, 2), (1, 3), (1, 4), (2, 3), (2, 4), (3, 4)]
```

The closure answers "is `j` reachable from `i`" — the basis of reachability in graphs ([module 04](../04-graph-theory/overview.en.md)). The loop order matters: the outer loop is over the intermediate vertex `k`.

## Composition and the inverse function

The composition `g ∘ f` is defined when the range of `f` lies in the domain of `g`. A composition of injections is an injection, of surjections a surjection. The inverse function `f⁻¹` exists only for a bijection. An injection has a "left" inverse, a surjection a "right" one.

## The pigeonhole principle

If `n` items are put into `m < n` boxes, some box gets at least two items. In terms of functions: a mapping from a larger finite set to a smaller one is never an injection.

```python
def has_collision(f, n):
    return len({f(x) for x in range(n)}) < n

print(has_collision(lambda x: (x * 7 + 3) % 10, 11))
```

```text
True
```

Eleven inputs, ten possible values: a collision is unavoidable for **any** function. That is why any hash function with a finite output has collisions.

## Countable sets

Two sets have **the same size** if there is a bijection between them. A set is **countable** if it has the same size as `ℕ`. A proper subset of an infinite set can have the same size as the whole: the even numbers and all the naturals are one "quantity".

The integers are countable — a bijection `ℕ → ℤ`: `0, −1, 1, −2, 2, …`.

```python
def n2z(n):
    return n // 2 if n % 2 == 0 else -(n + 1) // 2

print([n2z(n) for n in range(9)], len({n2z(n) for n in range(1000)}) == 1000)
```

```text
[0, -1, 1, -2, 2, -3, 3, -4, 4] True
```

The pairs `ℕ × ℕ` are countable too — Cantor's numbering walks along diagonals:

```python
def pair(a, b):
    return (a + b) * (a + b + 1) // 2 + b

print(len({pair(a, b) for a in range(50) for b in range(50)}) == 2500)
print(sorted(pair(a, b) for a in range(3) for b in range(3)))
```

```text
True
[0, 1, 2, 3, 4, 5, 7, 8, 12]
```

2500 pairs gave 2500 different numbers: the function is injective.

## Cantor's diagonal argument

The set of infinite binary sequences is **uncountable**. A proof by contradiction: suppose they can be numbered; build a sequence that differs from the `i`-th one at the `i`-th position — it is not in the list.

```python
seqs = [[0, 1, 0, 1], [1, 1, 1, 0], [0, 0, 1, 1], [1, 0, 0, 0]]
diag = [1 - seqs[i][i] for i in range(4)]
print(diag, all(diag != s for s in seqs))
```

```text
[1, 0, 0, 1] True
```

On a finite prefix this is an illustration: the constructed sequence differs from each one in the list. For an infinite list the same reasoning proves uncountability.

**Cantor's theorem:** for any set `X` the power set `P(X)` is strictly "bigger" than `X` — there is no surjection `X → P(X)`. The idea: for a mapping `f` the set `D = {x | x ∉ f(x)}` is not equal to any `f(x)`.

```python
import itertools
S = [0, 1, 2]
subs = [frozenset(s) for s in powerset(S)]     # powerset from the basic level
exists = any({frozenset(subs[i]) for i in a} == set(subs)
             for a in itertools.product(range(len(subs)), repeat=len(S)))
print(exists)

f_map = {0: {0, 1}, 1: set(), 2: {0, 2}}
Dset = {x for x in S if x not in f_map[x]}
print(Dset, all(Dset != f_map[x] for x in S))
```

```text
False
{1} True
```

For a three-element set none of the 512 mappings `S → P(S)` covers all 8 subsets; the constructed `D = {1}` is not equal to any of `f(0), f(1), f(2)`. The diagonal trick is the source of the proof that the halting problem is undecidable ([module 08](../08-turing-machines/overview.en.md)).

## Best practices

- ✅ Define a relation explicitly: a set of pairs or a predicate, and check the three properties.
- ✅ For an equivalence name a representative of each class.
- ✅ For an order distinguish maximal from greatest elements.
- ✅ For functions check injectivity and surjectivity separately.

## Common mistakes

- ❌ Treating any antisymmetric relation as an order → ✅ both reflexivity and transitivity are needed.
- ❌ Confusing "incomparable" with "equal" → ✅ a partial order has incomparable elements.
- ❌ The wrong loop order in Warshall → ✅ the intermediate vertex goes in the outer loop.
- ❌ Claiming "there is one infinity" → ✅ `ℕ` and `P(ℕ)` do not have the same size.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [04 · Graph theory](../04-graph-theory/overview.en.md) — relations as graphs; [08 · Turing machines and computability](../08-turing-machines/overview.en.md) — the diagonal argument.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Cantor's diagonal argument](https://en.wikipedia.org/wiki/Cantor%27s_diagonal_argument), [Warshall's algorithm](https://en.wikipedia.org/wiki/Floyd%E2%80%93Warshall_algorithm)
