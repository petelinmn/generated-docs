---
title: "Quiz: recursion and binary search"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: recursion and binary search

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the code print?

```python
def f(n):
    if n == 0:
        return ""
    return f(n - 1) + str(n)

print(f(4))
```

<details><summary>Answer</summary>

```text
1234
```

The recursion unwinds first, the digits are appended on the way back.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Find the bug

```python
def length(items):
    if not items:
        return 0
    1 + length(items[1:])

print(length([1]))
```

<details><summary>Answer</summary>

There is no `return` before the sum, so for one element the function returns `None`. For two or more elements there is a `TypeError`: `None` from the nested call is added to 1. It should be `return 1 + length(items[1:])`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many steps does binary search over a million elements take in the worst case?

- A) about 20
- B) about 1000
- C) about 500,000
- D) a million

<details><summary>Answer</summary>

**A.** `log₂ 10⁶ ≈ 20`. B is the square root, C and D match linear search.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is required to binary search for a value?

- A) unique elements
- B) sorted data with index access
- C) a hash table
- D) an even number of elements

<details><summary>Answer</summary>

**B.** Order lets you discard a half, and index access gets the middle quickly. Duplicates and parity do not matter.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the code print?

```python
from bisect import bisect_left, bisect_right

a = [10, 20, 20, 30]
print(bisect_left(a, 20), bisect_right(a, 20), bisect_left(a, 25))
```

<details><summary>Answer</summary>

```text
1 3 3
```

Before the equal ones, after them, and the insertion position of a missing value.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements about memoization

- [ ] A) It helps when subproblems repeat
- [ ] B) With `functools.cache` it requires hashable arguments
- [ ] C) It reduces the depth of the first recursive call
- [ ] D) It speeds up merge sort of a random array as much as Fibonacci

<details><summary>Answer</summary>

**A, B.** C is wrong: the first pass goes just as deep. D is wrong: subarrays do not repeat.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is `power(x, n//2) * power(x, n//2)` worse than saving the half in a variable?

<details><summary>Answer</summary>

Two branches instead of one: `T(n) = 2T(n/2) + O(1)` gives `O(n)` calls instead of `O(log n)`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What property does binary search on the answer need?

- A) the answer is a power of two
- B) a monotonic check
- C) sorted input
- D) no duplicates

<details><summary>Answer</summary>

**B.** All candidates left of the boundary fail, all to the right succeed. The input itself need not be sorted.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens with `sys.setrecursionlimit(10**9)` and infinite recursion?

<details><summary>Answer</summary>

The protection no longer triggers at a sensible depth: the interpreter may exhaust the stack or memory and crash. The documentation warns that too high a limit is dangerous.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you check a binary search for correctness?

<details><summary>Key points of a good answer</summary>

- An invariant about the values left of `lo` and right of `hi`.
- The range strictly shrinks at every step.
- Tests: empty, one element, below all, above all, duplicates.
- Comparison with linear search on many random inputs.

</details>
