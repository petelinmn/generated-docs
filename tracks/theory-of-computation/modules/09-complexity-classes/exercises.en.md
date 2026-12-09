---
title: "Exercises: complexity classes"
lang: en
track: theory-of-computation
kind: module
doc: exercises
slug: 09-complexity-classes
part: 3
tags: [complexity-classes, certificate, polynomial-reduction, independent-set, partition, pseudo-polynomial]
status: draft
updated: 2026-12-09
---

# Exercises: complexity classes

🌐 [Русский](exercises.ru.md) · **English**

> Try on your own first; hints and solutions are under spoilers. Starter:

```python
import itertools
```

## 1. When the exponential overtakes the polynomial

Find the smallest `n` for which `2ⁿ > 1000·n³`.

<details><summary>Hint</summary>

Try `n` in increasing order. A large constant shifts the crossover point but does not change the winner. See [polynomial and exponential time](basics.en.md#polynomial-and-exponential-time).
</details>

<details><summary>Solution</summary>

```python
n = next(n for n in range(1, 100) if 2**n > 1000 * n**3)
print(n, 2**(n - 1) < 1000 * (n - 1)**3)
```

```text
24 True
```

Up to `n = 23` the polynomial is larger (`8 388 608 < 12 167 000`), from `n = 24` the exponential wins for good.
</details>

## 2. A verifier for a Hamiltonian cycle

Write `verify_ham(adj, order)`: it checks that `order` is a Hamiltonian cycle of the graph (adjacency list `adj`). How long does the check take?

<details><summary>Hint</summary>

The order must contain each vertex exactly once, and neighboring vertices (and the last with the first) must be adjacent. See [the class NP](basics.en.md#the-class-np).
</details>

<details><summary>Solution</summary>

```python
def verify_ham(adj, order):
    n = len(adj)
    return sorted(order) == sorted(adj) and all(order[(i + 1) % n] in adj[order[i]] for i in range(n))

c5 = {i: {(i - 1) % 5, (i + 1) % 5} for i in range(5)}
print(verify_ham(c5, [0, 1, 2, 3, 4]), verify_ham(c5, [0, 2, 1, 3, 4]), verify_ham(c5, [0, 1, 2, 3]))
```

```text
True False False
```

The check is `O(n log n)` (sorting) or `O(n)` with a set: polynomial, while the search enumerates `(n − 1)!` orders.
</details>

## 3. Independent set and cover of the Petersen graph

For the Petersen graph find the size of a largest independent set `α` and of a smallest vertex cover `τ`, and check that `α + τ = 10`.

<details><summary>Hint</summary>

The graph is built as in the [graph theory exercises](../04-graph-theory/exercises.en.md); enumerate subsets of vertices. See [the chain of reductions](advanced.en.md#the-chain-3-sat-to-independent-set-to-clique).
</details>

<details><summary>Solution</summary>

```python
pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
E = {frozenset(e) for e in pet}

def max_indep(n, edges):
    best = 0
    for mask in range(1 << n):
        S = [i for i in range(n) if mask >> i & 1]
        if all(frozenset({a, b}) not in edges for a, b in itertools.combinations(S, 2)):
            best = max(best, len(S))
    return best

def min_vc(n, edges):
    for k in range(n + 1):
        for C in itertools.combinations(range(n), k):
            if all(any(v in C for v in e) for e in edges):
                return k

print(max_indep(10, E), min_vc(10, E))
```

```text
4 6
```

`4 + 6 = 10`: the complement of a largest independent set is a smallest cover.
</details>

## 4. Checking satisfiability

The formula `(x ∨ y ∨ z) ∧ (¬x ∨ ¬y ∨ z) ∧ (x ∨ ¬y ∨ ¬z)` is given as `[(1, 2, 3), (-1, -2, 3), (1, -2, -3)]`. Check its satisfiability by brute force.

<details><summary>Hint</summary>

Enumerate all `2³` assignments; a disjunction is true if at least one literal is true. See [the Cook–Levin theorem](advanced.en.md#the-cooklevin-theorem).
</details>

<details><summary>Solution</summary>

```python
def brute_sat(clauses, nvars):
    for bits in itertools.product((False, True), repeat=nvars):
        if all(any((bits[abs(l) - 1] if l > 0 else not bits[abs(l) - 1]) for l in c) for c in clauses):
            return True
    return False

print(brute_sat([(1, 2, 3), (-1, -2, 3), (1, -2, -3)], 3))
```

```text
True
```

For example `x = y = z = True` works: the first disjunction is true because of `x`, the second because of `z`, the third because of `x`. Brute force is `2ⁿ` assignments, while checking one assignment is linear.
</details>

## 5. Partition

The partition problem: can the numbers be split into two groups with equal sums? Reduce it to subset sum and test it on `[3,1,1,2,2,1]`, `[1,2,5]`, `[1,1,1]`.

<details><summary>Hint</summary>

If the sum is odd, the answer is "no"; otherwise we need a subset with sum `total/2`. See [reductions](advanced.en.md#polynomial-reduction).
</details>

<details><summary>Solution</summary>

```python
def subset_sum_table(nums, target):
    dp = [False] * (target + 1)
    dp[0] = True
    for x in nums:
        for s in range(target, x - 1, -1):
            if dp[s - x]:
                dp[s] = True
    return dp[target]

def partition(nums):
    t = sum(nums)
    return t % 2 == 0 and subset_sum_table(nums, t // 2)

print(partition([3, 1, 1, 2, 2, 1]), partition([1, 2, 5]), partition([1, 1, 1]))
```

```text
True False False
```

The reduction is the computation of `total/2`, which is polynomial. The algorithm remains pseudo-polynomial: its time depends on the magnitude of the numbers.
</details>
