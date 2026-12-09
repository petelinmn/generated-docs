---
title: "Exercises: sets, relations, functions"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 02-sets-relations-functions
part: 1
tags: [sets, relations, partial-order, closure, cardinality]
status: draft
updated: 2026-12-09
---

# Exercises: sets, relations, functions

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers.

## 1. De Morgan's laws for sets

In the universe `U = {0,…,9}` check both De Morgan laws for `X = {1, 2, 3}` and `Y = {3, 4, 5}`.

<details><summary>Hint</summary>

The complement is `U - X`. See [the power set and the Cartesian product](basics.en.md#the-power-set-and-the-cartesian-product).

</details>

<details><summary>Solution</summary>

```python
U = set(range(10)); X = {1, 2, 3}; Y = {3, 4, 5}
print(U - (X | Y) == (U - X) & (U - Y), U - (X & Y) == (U - X) | (U - Y))
```

```text
True True
```

</details>

## 2. A relation and its classes

On `{1, 2, 3, 4}` define the relation "numbers of the same parity", check the three properties and find the equivalence classes.

<details><summary>Hint</summary>

A set of pairs `(a, b)` with `(a - b) % 2 == 0`. See [relations](basics.en.md#relations).

</details>

<details><summary>Solution</summary>

```python
S = range(1, 5)
R = {(a, b) for a in S for b in S if (a - b) % 2 == 0}
refl = all((a, a) in R for a in S)
sym = all((b, a) in R for a, b in R)
trans = all((a, d) in R for a, b in R for c, d in R if b == c)
print(refl, sym, trans)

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
True True True
[[1, 3], [2, 4]]
```

</details>

## 3. Divisibility as an order

On `{1,…,12}` find the maximal elements of the divisibility relation and the Hasse diagram pairs with `6` as the smaller element.

<details><summary>Hint</summary>

Maximal: there is no `b ≠ a` that is a multiple of `a`. A covering pair: no intermediate `c`. See [partial orders](advanced.en.md#partial-orders).

</details>

<details><summary>Solution</summary>

```python
from itertools import product
D = {(a, b) for a in range(1, 13) for b in range(1, 13) if b % a == 0}
cover = [(a, b) for a, b in D if a != b
         and not any(c not in (a, b) and (a, c) in D and (c, b) in D for c in range(1, 13))]
print([a for a in range(1, 13) if not any(b != a and (a, b) in D for b in range(1, 13))])
print(sorted(p for p in cover if p[0] == 6))
```

```text
[7, 8, 9, 10, 11, 12]
[(6, 12)]
```

From `6` there is one covering pair: `6 → 12` (`18` is outside the range).

</details>

## 4. Transitive closure

Find the transitive closure of the relation `{(1,2), (2,3), (3,4)}` on `{1,…,4}`.

<details><summary>Hint</summary>

Warshall's algorithm: the outer loop is over the intermediate vertex. See [transitive closure](advanced.en.md#transitive-closure).

</details>

<details><summary>Solution</summary>

```python
def closure(S, R):
    R = set(R)
    for k in S:
        for i in S:
            for j in S:
                if (i, k) in R and (k, j) in R:
                    R.add((i, j))
    return R

print(sorted(closure(range(1, 5), {(1, 2), (2, 3), (3, 4)})))
```

```text
[(1, 2), (1, 3), (1, 4), (2, 3), (2, 4), (3, 4)]
```

</details>

## 5. Cantor's diagonal

For four binary sequences of length 4 build a sequence different from each of them, and check it.

<details><summary>Hint</summary>

Flip the `i`-th bit of the `i`-th sequence. See [the diagonal argument](advanced.en.md#cantors-diagonal-argument).

</details>

<details><summary>Solution</summary>

```python
seqs = [[0, 1, 0, 1], [1, 1, 1, 0], [0, 0, 1, 1], [1, 0, 0, 0]]
diag = [1 - seqs[i][i] for i in range(4)]
print(diag, all(diag != s for s in seqs))
```

```text
[1, 0, 0, 1] True
```

The constructed sequence differs from the `i`-th at position `i`, so it is not in the list.

</details>
