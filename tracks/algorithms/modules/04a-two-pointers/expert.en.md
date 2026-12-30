---
title: "Two pointers and sliding window: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Two pointers and sliding window: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood: why it is correct

Both techniques prune the search space. Converging pointers walk the table of pairs and cross out a row or a column at every step. A variable window relies on the optimal left bound never decreasing as the right one grows.

## Reference of patterns

| Pattern | Applicability | Time |
|---|---|---|
| converging | sorting or symmetry | O(n) |
| read/write | filtering in place | O(n) |
| fast/slow | cycles in [lists](../02-arrays-and-linked-lists/overview.en.md) | O(n) |
| merging two sequences | both sorted | O(n+m) |
| fixed window | reversible update | O(n) |
| variable window | monotonic condition | O(n) |
| prefixes + dictionary | sum equals X | O(n) |
| monotonic deque | window maximum/minimum | O(n) |

## Three sum

```python
def three_sum(values: list[int]) -> list[tuple[int, int, int]]:
    values = sorted(values)
    out = []
    for i, a in enumerate(values):
        if i and a == values[i - 1]:
            continue
        left, right = i + 1, len(values) - 1
        while left < right:
            s = a + values[left] + values[right]
            if s < 0:
                left += 1
            elif s > 0:
                right -= 1
            else:
                out.append((a, values[left], values[right]))
                left += 1
                while left < right and values[left] == values[left - 1]:
                    left += 1
    return out


print(three_sum([-1, 0, 1, 2, -1, -4]))
```

```text
[(-1, -1, 2), (-1, 0, 1)]
```

O(n²): an outer loop and converging pointers; duplicates are skipped in two places.

## Minimal window containing letters

```python
def min_window(text: str, need: str) -> str:
    from collections import Counter
    missing, want = len(need), Counter(need)
    left = 0
    best = (0, len(text) + 1)
    for right, ch in enumerate(text):
        if want[ch] > 0:
            missing -= 1
        want[ch] -= 1
        while missing == 0:
            if right - left + 1 < best[1] - best[0]:
                best = (left, right + 1)
            want[text[left]] += 1
            if want[text[left]] > 0:
                missing += 1
            left += 1
    return "" if best[1] > len(text) else text[best[0]:best[1]]


print(repr(min_window("ADOBECODEBANC", "ABC")), repr(min_window("a", "aa")))
```

```text
'BANC' ''
```

A negative value in `want` means "extra" letters in the window.

## Gotchas

- "At most K distinct" is solved by a window, "exactly K" as `atMost(K) - atMost(K-1)`.
- The number of segments can be quadratic yet is counted in O(n): add `right - left + 1`.
- `float` sums accumulate error on subtraction — keep money in integers.

## Trade-offs and alternatives

A window needs no memory but needs monotonicity; prefixes are more general; a segment tree answers arbitrary queries with updates in O(log n).

## Interview questions

**1. Why is a variable window O(n)?**

<details><summary>Answer</summary>

Each bound moves forward at most n times.

</details>

**2. When does a window not apply?**

<details><summary>Answer</summary>

When widening does not change the condition monotonically.

</details>

**3. A pair with a sum without sorting?**

<details><summary>Answer</summary>

A hash table, O(n) memory.

</details>

**4. How do you find a cycle in a list?**

<details><summary>Answer</summary>

Fast and slow pointers.

</details>

**5. Why `seen = {0: 1}`?**

<details><summary>Answer</summary>

To count segments starting at the beginning.

</details>

**6. What does a monotonic deque hold?**

<details><summary>Answer</summary>

Candidate indices in decreasing order of values.

</details>

**7. Complexity of three sum?**

<details><summary>Answer</summary>

O(n²).

</details>

**8. How do you count "exactly K"?**

<details><summary>Answer</summary>

As the difference of two "at most".

</details>

**9. What is a window invariant?**

<details><summary>Answer</summary>

A property true after every step.

</details>

**10. How do you check a solution?**

<details><summary>Answer</summary>

Compare with brute force on random data.

</details>

## Cheat sheet

- Sorted + pair → converging.
- Segment of k → fixed window.
- Negatives → prefixes.

## Related materials

- [Range queries](../14-range-queries/expert.en.md)

## Sources

- [Python: collections](https://docs.python.org/3/library/collections.html)
