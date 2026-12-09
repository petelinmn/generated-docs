---
title: "Sets, relations, functions"
lang: en
track: theory-of-computation
kind: module
doc: overview
slug: 02-sets-relations-functions
part: 1
levels: [1, 2, 3, 4]
tags: [sets, relations, functions, equivalence-relation, partial-order, cardinality, pigeonhole]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Sets, relations, functions

🌐 [Русский](overview.ru.md) · **English**

## In brief

Sets, relations and functions are the language in which data types, database schemas, graphs and automata are described. The module gives set operations, relation properties (reflexivity, symmetry, transitivity), equivalence and order relations, kinds of functions and the comparison of sizes of infinite sets.

## Key ideas

- A set is a collection of distinct elements; the operations `∪`, `∩`, `∖`, `△`; the set of all subsets of an `n`-element set has `2ⁿ` elements.
- A relation is a set of pairs; the properties: reflexivity, symmetry, transitivity, antisymmetry.
- An **equivalence** (reflexive, symmetric, transitive) splits a set into classes.
- A **partial order** (reflexive, antisymmetric, transitive) allows incomparable elements, for example `2` and `3` under divisibility.
- A function can be injective, surjective, bijective; composition and the inverse function.
- The pigeonhole principle: mapping 11 elements into 10, two of them share an image.
- Not all infinities are equal: `ℕ`, `ℤ` and `ℕ × ℕ` have the same size, while `ℝ` and the power set are bigger (Cantor's diagonal argument).

## Minimal example

```python
A = {1, 2, 3, 4}
B = {3, 4, 5}
print(A | B, A & B, A - B, A ^ B)
```

```text
{1, 2, 3, 4, 5} {3, 4} {1, 2} {1, 2, 5}
```

## When to use and when not to

- ✅ Data modelling: sets, many-to-many links, equivalence classes (grouping), dependency order.
- ✅ Correctness reasoning: injection in hashing, bijection in encoding.
- ❌ A Python `set` is not a mathematical set in full: elements must be hashable, and the iteration order is undefined.
- ❌ "The size of an infinite set" via `len` is meaningless; bijections are needed.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | sets and operations, the power set, the Cartesian product, relations, equivalence, functions |
| [2. Advanced](advanced.en.md) | partial orders, transitive closure, the pigeonhole principle, countable sets, Cantor's diagonal |
| [3. Expert](expert.en.md) | reference of identities and properties, paradoxes, Python gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn theory-of-computation 02 level 5` |
| 6. Tests | not created yet — `/learn theory-of-computation 02 level 6` |

## Related materials

- Prerequisites: [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md). Next: [03 · Combinatorics and probability](../03-combinatorics-and-probability/overview.en.md), [04 · Graph theory](../04-graph-theory/overview.en.md).
- Application: [algorithms: hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md); [PostgreSQL](../../../postgresql/overview.en.md) — the relational model is built on relations.
