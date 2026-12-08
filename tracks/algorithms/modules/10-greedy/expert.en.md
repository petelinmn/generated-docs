---
title: "Greedy algorithms: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Greedy algorithms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Exchange argument.** Suppose an optimal solution does not start with the greedy choice. Replace its first element with the greedy one: for intervals the new one ends no later, so the rest still fit. The solution is not worse; repeating this yields the greedy one.

**Matroids** are structures on which the weighted greedy algorithm is always optimal; forests of a graph are an example, hence the correctness of Kruskal.

**Approximation.** For set cover the greedy choice is within a factor of `H(n) ≈ ln n` of the optimum.

## Reference

| Problem | Greedy criterion | Optimal |
|---|---|---|
| most non-overlapping intervals | earliest finish | yes |
| fewest points covering intervals | interval end | yes |
| minimize maximum lateness | earliest deadline | yes |
| minimize sum of completion times | shortest job | yes |
| fractional knapsack | value per weight | yes |
| 0/1 knapsack | value per weight | no |
| coin change | largest coin | only for some sets |
| prefix code | two rarest | yes |
| set cover | most new elements | no, approximation |

## Gotchas

### Greedy 0/1 knapsack is wrong

```python
items = [(60, 10), (100, 20), (120, 30)]        # (value, weight), capacity 50, items are indivisible
taken, weight, value = [], 0, 0
for v, w in sorted(items, key=lambda i: i[0] / i[1], reverse=True):
    if weight + w <= 50:
        weight, value = weight + w, value + v
print(value, "optimal is", 100 + 120)
```

```text
160 optimal is 220
```

### Greedy set cover takes extra sets

```python
def greedy_cover(universe, sets):
    chosen, left = [], set(universe)
    while left:
        name = max(sets, key=lambda n: len(sets[n] & left))
        chosen.append(name)
        left -= sets[name]
    return chosen

sets = {"big": {1, 2, 3, 4}, "left": {1, 2, 5}, "right": {3, 4, 6}}
print(greedy_cover({1, 2, 3, 4, 5, 6}, sets), "optimal is ['left', 'right']")
```

```text
['big', 'left', 'right'] optimal is ['left', 'right']
```

### Interval boundaries

```python
touching = [(1, 2), (2, 3)]

def count(strict):
    n, end = 0, float("-inf")
    for s, e in touching:
        if (s > end) if strict else (s >= end):
            n, end = n + 1, e
    return n

print(count(strict=False), count(strict=True))
```

```text
2 1
```

### Huffman codes are not unique

```python
import heapq

def code_lengths(freqs, order):
    heap = [(f, order(i), [i]) for i, f in enumerate(freqs)]
    heapq.heapify(heap)
    length = [0] * len(freqs)
    n = len(freqs)
    while len(heap) > 1:
        a, b = heapq.heappop(heap), heapq.heappop(heap)
        for i in a[2] + b[2]:
            length[i] += 1
        heapq.heappush(heap, (a[0] + b[0], order(n), a[2] + b[2]))
        n += 1
    return length, sum(f * l for f, l in zip(freqs, length))

print(code_lengths([1, 1, 2, 2], lambda i: i))
print(code_lengths([1, 1, 2, 2], lambda i: -i))
```

```text
([2, 2, 2, 2], 12)
([3, 3, 1, 2], 12)
```

Lengths differ while the total cost is equal. The decoder needs the same tree or a canonical code convention.

## Trade-offs and alternatives

- **Greedy or DP:** the first is faster and simpler, the second is correct where choices interact.
- **Accuracy or speed:** a greedy approximation is often good enough in practice.
- **Huffman or arithmetic coding:** the latter is closer to entropy but more complex.

## Interview questions

**1. What is a greedy algorithm?**

<details><summary>Answer</summary>

One making the locally best choice with no backtracking.

</details>

**2. What properties must the problem have?**

<details><summary>Answer</summary>

The greedy choice property and optimal substructure.

</details>

**3. How do you prove correctness?**

<details><summary>Answer</summary>

By an exchange argument or by showing the greedy solution "stays ahead".

</details>

**4. Why sort intervals by end rather than length?**

<details><summary>Answer</summary>

A short interval in the middle may overlap two that could both be taken.

</details>

**5. When is greedy change correct?**

<details><summary>Answer</summary>

For "canonical" coin systems; not in general.

</details>

**6. What does the prefix property give?**

<details><summary>Answer</summary>

Unambiguous decoding without separators.

</details>

**7. Complexity of Huffman?**

<details><summary>Answer</summary>

`O(n log n)` in the alphabet size.

</details>

**8. Is Dijkstra greedy?**

<details><summary>Answer</summary>

Yes: it finalizes the closest vertex.

</details>

**9. How do you minimize average waiting time?**

<details><summary>Answer</summary>

Run the shortest jobs first.

</details>

**10. How do you find a counterexample quickly?**

<details><summary>Answer</summary>

Random small inputs compared with brute force.

</details>

## Cheat sheet

| Wording | Start with |
|---|---|
| maximum compatible items | sort by end |
| meet deadlines | by deadline |
| merge cheaply | a heap, two smallest |
| divisible items | by unit value |

## Related materials

- [Coping with hard problems](../../../theory-of-computation/overview.en.md)
- [Spanning trees](../09-shortest-paths-and-mst/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [RFC 1951: DEFLATE](https://www.rfc-editor.org/rfc/rfc1951)
- [cp-algorithms: Scheduling jobs on one machine](https://cp-algorithms.com/schedules/schedule_one_machine.html)
