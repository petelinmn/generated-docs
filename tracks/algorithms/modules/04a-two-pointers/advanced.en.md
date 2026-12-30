---
title: "Two pointers and sliding window: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Two pointers and sliding window: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A variable window

The right bound widens the window, the left one shrinks it until the condition holds again.

```python
def longest_unique(text: str) -> int:
    last: dict[str, int] = {}
    left = best = 0
    for right, ch in enumerate(text):
        if ch in last and last[ch] >= left:
            left = last[ch] + 1
        last[ch] = right
        best = max(best, right - left + 1)
    return best


print(longest_unique("abcabcbb"), longest_unique("abba"), longest_unique(""))
```

```text
3 2 0
```

The check `last[ch] >= left` keeps the left bound from moving back — visible on `"abba"`.

```python
def min_len_at_least(values: list[int], target: int) -> int:
    """values must be non-negative."""
    left = total = 0
    best = len(values) + 1
    for right, value in enumerate(values):
        total += value
        while total >= target and left <= right:
            best = min(best, right - left + 1)
            total -= values[left]
            left += 1
    return best if best <= len(values) else 0


print(min_len_at_least([2, 3, 1, 2, 4, 3], 7), min_len_at_least([1, 1], 5))
```

```text
2 0
```

The inner `while` does not make the algorithm quadratic: `left` grows at most n times overall.

## Negative numbers break the window

`min_len_at_least([3, -2, 5], 5)` returns 3 although the segment `[5]` of length 1 fits: with negative elements shrinking can increase the sum, there is no monotonicity.

## Prefix sums

The sum of a segment is a difference of prefixes:

```python
def count_subarrays(values: list[int], target: int) -> int:
    seen = {0: 1}
    prefix = count = 0
    for value in values:
        prefix += value
        count += seen.get(prefix - target, 0)
        seen[prefix] = seen.get(prefix, 0) + 1
    return count


print(count_subarrays([5, -4, 6], 7), count_subarrays([1, 1, 1], 2))
```

```text
1 2
```

It works with any signs; the price is O(n) memory.

## Maximum in a window

```python
from collections import deque


def window_max(values: list[int], k: int) -> list[int]:
    q: deque[int] = deque()
    out = []
    for i, value in enumerate(values):
        while q and values[q[-1]] <= value:
            q.pop()
        q.append(i)
        if q[0] <= i - k:
            q.popleft()
        if i >= k - 1:
            out.append(values[q[0]])
    return out


print(window_max([1, 3, -1, -3, 5, 3, 6, 7], 3))
```

```text
[3, 3, 5, 5, 6, 7]
```

The deque keeps indices in decreasing order of values: a smaller and older element will never become the maximum.

## Best practices

- Write the window invariant in words before the code.
- Check empty input, k = 1, k = n.
- Compare with a naive solution on random inputs.

## Common mistakes

- ❌ A variable window with negative numbers.
- ❌ `list.pop(0)` instead of `deque`.
- ❌ Updating the answer in the wrong place of the loop.

## Comparison with other tracks

A sliding window is the same idea as in [rate limiting](../../../system-design/modules/09-reliability-patterns/overview.en.md) and in the windows of [Kafka](../../../kafka/modules/12-stream-processing/overview.en.md) stream processing.

## Related materials

- [Queues](../03-stacks-queues-hash-tables/advanced.en.md)

## Sources

- [collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
