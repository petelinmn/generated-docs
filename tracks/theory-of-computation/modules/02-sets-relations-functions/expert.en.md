---
title: "Sets, relations, functions: expert"
lang: en
track: theory-of-computation
kind: module
doc: expert
slug: 02-sets-relations-functions
part: 1
tags: [sets, relations, functions, cardinality, russell-paradox, python-set, interview]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Sets, relations, functions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

Examples were run on Python 3.15.

## Reference

### Set identities

| Identity | Formula |
|---|---|
| Commutativity | `A ∪ B = B ∪ A`, `A ∩ B = B ∩ A` |
| Associativity | `(A ∪ B) ∪ C = A ∪ (B ∪ C)`, likewise for `∩` |
| Distributivity | `A ∩ (B ∪ C) = (A ∩ B) ∪ (A ∩ C)`, `A ∪ (B ∩ C) = (A ∪ B) ∩ (A ∪ C)` |
| De Morgan | `(A ∪ B)ᶜ = Aᶜ ∩ Bᶜ`, `(A ∩ B)ᶜ = Aᶜ ∪ Bᶜ` |
| Difference | `A ∖ B = A ∩ Bᶜ` |
| Idempotence | `A ∪ A = A`, `A ∩ A = A` |
| Double complement | `(Aᶜ)ᶜ = A` |
| Size of a union | `\|A ∪ B\| = \|A\| + \|B\| − \|A ∩ B\|` |
| Sizes | `\|P(A)\| = 2^\|A\|`, `\|A × B\| = \|A\|·\|B\|` |

### Operations in Python

| Mathematics | Python | Method (accepts any iterable) |
|---|---|---|
| `A ∪ B` | `A \| B` | `A.union(...)` |
| `A ∩ B` | `A & B` | `A.intersection(...)` |
| `A ∖ B` | `A - B` | `A.difference(...)` |
| `A △ B` | `A ^ B` | `A.symmetric_difference(...)` |
| `A ⊆ B` | `A <= B` | `A.issubset(...)` |
| `A ⊂ B` (strict) | `A < B` | — |
| `A ∩ B = ∅` | — | `A.isdisjoint(...)` |

The operators need sets on both sides; the methods accept any iterable (`A - [2]` is a `TypeError`, `A.difference([2])` works).

### Properties of well-known relations

| Relation | Refl. | Sym. | Antisym. | Trans. | Kind |
|---|---|---|---|---|---|
| `=` | yes | yes | yes | yes | equivalence (and order) |
| `≤` on numbers | yes | no | yes | yes | linear order |
| `<` | no | no | yes | yes | strict order |
| `⊆` on sets | yes | no | yes | yes | partial order |
| "divides" on `ℕ` | yes | no | yes | yes | partial order |
| "same parity" | yes | yes | no | yes | equivalence |
| "know each other" (in a graph) | no | yes | no | no | tolerance |

### Kinds of functions

| Kind | Condition | Consequence |
|---|---|---|
| injection | `f(x) = f(y) ⇒ x = y` | `\|X\| ≤ \|Y\|`; has a left inverse |
| surjection | the image equals `Y` | `\|X\| ≥ \|Y\|`; has a right inverse |
| bijection | injection + surjection | `\|X\| = \|Y\|`; has an inverse |

## Internals

### Cardinality

For finite sets the cardinality is the number of elements. Infinite `A` and `B` have the same size if there is a bijection. Known facts (the [advanced level](advanced.en.md#countable-sets) shows bijections for `ℤ` and `ℕ × ℕ`):

- `ℕ`, `ℤ`, `ℚ`, `ℕ × ℕ` are countable (cardinality `ℵ₀`);
- `ℝ`, `P(ℕ)` and the set of infinite binary sequences are uncountable (the cardinality of the continuum, `2^{ℵ₀}`);
- by Cantor's theorem `|X| < |P(X)|` for any `X`, so there are infinitely many infinities.

> ⚠️ Verify: the countability of `ℚ`, the equality `|ℝ| = |P(ℕ)|` and the independence of the continuum hypothesis from the ZFC axioms are given from textbooks and references; they were not checked by running.

### Russell's paradox

The naive "set of all sets that do not contain themselves" is contradictory: `R = {x | x ∉ x}` gives `R ∈ R ⟺ R ∉ R`. That is why in an axiomatic theory (ZFC) a set is built out of already existing ones (the separation axiom), not by an arbitrary property.

> ⚠️ Verify: the statement of the paradox and the role of the separation axiom in ZFC are given from the literature without running.

### A hash set in Python

`set` is implemented as a hash table; elements must be **hashable** (`hash(x)` is stable, equal objects have equal hashes). Mutable containers (`list`, `dict`, `set`) are unhashable; a set of sets is built from `frozenset`. A membership test is `O(1)` on average, and the iteration order is undefined.

## Gotchas

### 1. `{}` is a dictionary

`type({})` is `dict`; the empty set is `set()`.

### 2. Unhashable elements

```python
try:
    {[1]}
except TypeError as e:
    print(e)
```

```text
cannot use 'list' as a set element (unhashable type: 'list')
```

### 3. `1`, `True` and `1.0` are one element

`{1, True, 1.0}` is `{1}`, of length 1: values that are equal by `==` with the same hash are indistinguishable. Likewise `{0, 1} == {False, True}` is true.

### 4. NaN breaks reflexivity

`float('nan') != float('nan')`, so `len({float('nan'), float('nan')})` is `2`, while `len({n, n})` for a single object `n` is `1`. At the same time `n in {n}` is true (identity comparison), and `float('nan') in {n}` is false.

### 5. Iteration order

`list({3, 1, 2})` may give any order (depends on the hashes and the version); for stable output use `sorted(...)`. For strings the order changes between runs because of hash randomization.

### 6. An alias, not a copy

`b = a; b.add(3)` changes `a` too. A copy is `a.copy()` or `set(a)`.

### 7. `remove` and `discard`

`s.remove(9)` for a missing element raises `KeyError`, `s.discard(9)` quietly does nothing.

### 8. `add` returns `None`

Mutating methods (`add`, `update`, `discard`) return nothing: `s = s.add(1)` will reset `s` to `None`.

### 9. A list instead of a set

`[1, 2] == {1, 2}` is `False`: different types compare as unequal.

### 10. Subtracting a non-set

`{1, 2, 3} - [2]` is `TypeError: unsupported operand type(s) for -: 'set' and 'list'`; use `difference`.

### 11. Strict inclusion

`s < s` is `False`, `s <= s` is `True`.

## Trade-offs and alternatives

| Structure | Pros | Cons |
|---|---|---|
| `set` | fast membership test, operations | needs hashability, no order |
| `list` | order, repeats | search `O(n)` |
| `frozenset` | hashable, can go into a set and be a key | immutable |
| bit set (`int`) | compact for a small universe | only small integers |
| `sorted list` + `bisect` | order and search `O(log n)` | insertion `O(n)` |

## Interview questions

<details><summary>1. How does a set differ from a list?</summary>

A set stores no repeats and has no defined order; elements are hashable; the membership test is fast.
</details>

<details><summary>2. How many subsets does a set of `n` elements have?</summary>

`2ⁿ`: each element is in or out.
</details>

<details><summary>3. What three properties does an equivalence relation have?</summary>

Reflexivity, symmetry, transitivity; it splits a set into classes.
</details>

<details><summary>4. How does a partial order differ from a linear one?</summary>

A partial order has incomparable elements (for example, `2` and `3` under divisibility).
</details>

<details><summary>5. How does a maximal element differ from a greatest one?</summary>

A maximal one has nothing bigger; a greatest one is bigger than all. Under divisibility on `1…12` there are six maximal elements and no greatest.
</details>

<details><summary>6. What are an injection, a surjection and a bijection?</summary>

Different arguments give different values; every value is reached; both.
</details>

<details><summary>7. State the pigeonhole principle.</summary>

If `n` items are put into `m < n` boxes, some box gets at least two; a mapping from a larger finite set to a smaller one has a collision.
</details>

<details><summary>8. Why does any hash function have collisions?</summary>

There are more inputs (for example, strings of any length) than fixed-length values; by the pigeonhole principle collisions are unavoidable.
</details>

<details><summary>9. What does "the set is countable" mean?</summary>

There is a bijection with `ℕ`; examples are `ℤ`, `ℕ × ℕ`.
</details>

<details><summary>10. How is the uncountability of binary sequences proved?</summary>

By the diagonal argument: from any list a sequence is built that differs from the `i`-th at the `i`-th position.
</details>

<details><summary>11. What does Cantor's theorem say?</summary>

For any `X` there is no surjection `X → P(X)`: the power set is strictly bigger.
</details>

<details><summary>12. Why does `{1, True, 1.0}` contain one element?</summary>

These values are equal and have the same hash.
</details>

<details><summary>13. How do you build a set of sets in Python?</summary>

From `frozenset`: `set` is unhashable.
</details>

## Cheat sheet

```text
|A ∪ B| = |A| + |B| − |A ∩ B|     |P(A)| = 2^|A|     |A × B| = |A|·|B|
equivalence = refl + sym + trans → classes
partial order = refl + antisym + trans → Hasse diagram
injective: distinct → distinct     surjective: every y hit     bijective: both
Python: set() not {} · hashable only · sorted(s) for stable order · frozenset in sets
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [04 · Graph theory](../04-graph-theory/overview.en.md); [Algorithms: hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: set types](https://docs.python.org/3/library/stdtypes.html#set-types-set-frozenset), [`hash`](https://docs.python.org/3/library/functions.html#hash)
- [Wikipedia: Russell's paradox](https://en.wikipedia.org/wiki/Russell%27s_paradox), [Cardinality](https://en.wikipedia.org/wiki/Cardinality)
