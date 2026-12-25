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
updated: 2026-12-24
---

# Sets, relations, functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-logic-and-proofs/basics.en.md) conditions were written as formulas and checked by enumeration. Here the objects the formulas talk about are introduced: sets, relations and functions. They underlie database tables, types and graphs. By the end of the module the reader can:

- perform operations on sets and count their sizes;
- represent a relation as a set of pairs and check its properties;
- find equivalence classes and group data by them;
- decide whether a function is an injection, a surjection or a bijection.

## The model: data as sets of pairs

A **set** is a collection of distinct elements without order. A **relation** between `A` and `B` is a set of pairs `(a, b)`: a subset of the **Cartesian product** `A × B` (all pairs). The analogy is a database table: a row is an element of a set, a many-to-many link table is a relation, a foreign key is a function. A **function** `f: X → Y` assigns each element of `X` exactly one element of `Y`; so a function is a relation in which each `x` has exactly one pair. Important properties of a relation on one set: reflexivity, symmetry, antisymmetry, transitivity. A relation that is reflexive, symmetric and transitive is an **equivalence**: it splits the set into classes of equal elements (this is what `GROUP BY` does).

```mermaid
flowchart LR
  S["sets<br/>A, B"] --> P["Cartesian product<br/>A × B"]
  P --> R["relation<br/>a subset of pairs"]
  R --> F["function<br/>one pair per x"]
  R --> E["equivalence<br/>split into classes"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries.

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

## A scenario: access rights, a foreign key and duplicate accounts

The same concepts on practical tasks. Membership of users in groups and rights of groups are two relations; their composition gives who can open what (in a database this is a join). Orders referring to customers are a function, and it is checked whether it is an injection or a surjection. Pairs “this is the same person” are turned into an equivalence relation by closure (reflexivity, symmetry, transitivity) and grouped into classes.

`app.py`:

```python
# Relations as sets of pairs: the relational model in miniature
member_of = {("ann", "dev"), ("bob", "dev"), ("bob", "ops"), ("eve", "ops")}
can_open = {("dev", "repo"), ("ops", "server"), ("ops", "repo")}

def compose(r, s):
    """Pairs (a, c) such that (a, b) is in r and (b, c) is in s: a join."""
    return {(a, c) for a, b in r for b2, c in s if b == b2}

access = compose(member_of, can_open)
print(sorted(access))

# A foreign key is a function: each order points to exactly one customer
orders = {"o1": "ann", "o2": "ann", "o3": "bob"}
customers = {"ann", "bob", "eve"}
print("injective:", len(set(orders.values())) == len(orders))
print("surjective onto customers:", set(orders.values()) == customers)
print("customers without orders:", sorted(customers - set(orders.values())))

# Duplicate accounts: close the "same person" pairs into an equivalence relation
pairs = [("a1", "a2"), ("a2", "a3"), ("b1", "b2")]
accounts = {x for p in pairs for x in p} | {"c1"}

def equivalence_closure(items, pairs):
    related = {(x, x) for x in items} | set(pairs) | {(b, a) for a, b in pairs}   # reflexive, symmetric
    changed = True
    while changed:                                                                  # transitive
        new = compose(related, related) - related
        changed = bool(new)
        related |= new
    return related

R = equivalence_closure(accounts, pairs)
classes = {frozenset(b for b in accounts if (a, b) in R) for a in accounts}
print(sorted(sorted(c) for c in classes))
print("classes cover all accounts without overlap:",
      sum(len(c) for c in classes) == len(accounts))
```

```text
[('ann', 'repo'), ('bob', 'repo'), ('bob', 'server'), ('eve', 'repo'), ('eve', 'server')]
injective: False
surjective onto customers: False
customers without orders: ['eve']
[['a1', 'a2', 'a3'], ['b1', 'b2'], ['c1']]
classes cover all accounts without overlap: True
```

### Walkthrough

- `compose(member_of, can_open)` matches the pairs “user → group” and “group → resource” by the common element `b`. Bob is in `dev` and `ops` and therefore gets access to both `repo` and `server`; Ann only to `repo`. The notation `{(a, c) | (a, b) ∈ R, (b, c) ∈ S}` is the composition of relations, and an SQL join is its special case.
- Orders → customers is a function (each order has one customer) but not an injection (Ann has two orders: `injective: False`) and not a surjection (`eve` has no orders: `surjective onto customers: False`). The difference `customers − values` shows customers without orders.
- The closure turns pairs into an equivalence: `a1~a2` and `a2~a3` give `a1~a3` by transitivity, so `a1`, `a2`, `a3` form one class. The result is `[['a1','a2','a3'], ['b1','b2'], ['c1']]`: the classes do not overlap and cover all accounts. The lone `c1` is a class of one element (reflexivity).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| unique values, membership test | `set` (lookup in O(1) on average) | a list with a scan |
| a many-to-many link (users–groups) | a relation: a table of pairs | an array inside one record |
| grouping equal items | equivalence classes, `GROUP BY` | nested comparison loops |
| one value per key | a function: a dictionary, a foreign key | a list of pairs with possibly repeated keys |
| an ordered collection with repeats | a list or a tuple | a set: loses order and repeats |

Comparison with analogues: A set in a program is a [hash table](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) without values, and a relation and a function are a table and a foreign key of the relational model in [SQL](../../../sql/overview.en.md): composition of relations is a join, equivalence classes are grouping. In [graphs](../04-graph-theory/overview.en.md) a relation is drawn as edges and the closure of a relation is reachability. A set in [Python](../../../python/overview.en.md) is unordered and holds only hashable elements; other languages have ordered variants (`SortedSet`, `TreeSet`) with logarithmic lookup. Mathematical functions are “pure”; functions in code can have side effects — this difference matters in the functional programming.

## Try it yourself

1. Add the pair `("a3", "b1")` to `pairs`. What classes result?
2. Replace `orders` with `{"o1": "ann", "o2": "bob", "o3": "eve"}`. What happens to `injective` and `surjective`?
3. Compute `compose(can_open, member_of)`. What results and why does it differ from `compose(member_of, can_open)`?

<details>
<summary>Answers</summary>

1. The classes `a` and `b` merge: `[['a1','a2','a3','b1','b2'], ['c1']]`. One extra pair joins two classes and by transitivity all elements become equivalent. That is why, when merging duplicates, the pairs must be checked for correctness.
2. Both become `True`: each order refers to its own customer and each customer is used. This is a bijection: a one-to-one correspondence is set up between orders and customers.
3. The result is an empty set: the pairs `(group, resource)` and `(user, group)` cannot be chained because resources (`repo`, `server`) never occur as first elements in `member_of`. Composition depends on the order of relations, in general `S ∘ R ≠ R ∘ S`.

</details>

## Summary

- A set is a collection of distinct elements without order; operations are union, intersection, difference; the power set of `n` elements has `2ⁿ` subsets.
- A relation is a set of pairs, a subset of the Cartesian product; a link table in a database is a relation.
- Properties of a relation: reflexivity, symmetry, antisymmetry, transitivity; they are checked by definition.
- An equivalence splits a set into non-overlapping classes; `GROUP BY` builds classes by value.
- A function is a relation with one pair per `x`; injection, surjection and bijection describe how it covers the range.

**Next:** how to count elements of sets and probabilities of events is in [module 03](../03-combinatorics-and-probability/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [01 · Logic and proofs](../01-logic-and-proofs/overview.en.md).
- [Algorithms: hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) — sets in programs.

## Sources

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: set types](https://docs.python.org/3/library/stdtypes.html#set-types-set-frozenset), [`itertools`](https://docs.python.org/3/library/itertools.html)
