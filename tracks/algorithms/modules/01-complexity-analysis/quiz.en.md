---
title: "Quiz: complexity analysis"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 01-complexity-analysis
part: 1
tags: [computer-science, algorithms, complexity, big-o, amortized-analysis]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: complexity analysis

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the order of `3n² + 10n + 500`?

- A) `O(3n²)`
- B) `O(n²)`
- C) `O(n)`
- D) `O(500)`

<details><summary>Answer</summary>

**B.** Constants and lower-order terms are dropped. A is redundant, C and D do not bound quadratic growth.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Two lists of length n and m, a nested loop over both

- A) `O(n²)`
- B) `O(n + m)`
- C) `O(n·m)`
- D) `O(max(n, m))`

<details><summary>Answer</summary>

**C.** The body runs `n·m` times. `n²` is right only when `m = n`, and B and D match consecutive loops.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
n, steps = 1024, 0
while n > 1:
    n //= 2
    steps += 1
print(steps)
```

<details><summary>Answer</summary>

```text
10
```

`1024 = 2¹⁰`: each division halves the problem, which is `O(log n)`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the problem

```python
def common(a, b):
    return [x for x in a if x in b]   # a and b are lists

print(common([1, 2, 3], [2, 3, 4]))
```

<details><summary>Answer</summary>

`x in b` on a list costs `O(m)`, `O(n·m)` in total. Build `b_set = set(b)` once and check against it: `O(n + m)` on average.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select all correct statements

- [ ] A) A `Θ(n)` algorithm is also `O(n²)`
- [ ] B) `O` always means the worst case
- [ ] C) A `dict` lookup costs `O(n)` in the worst case
- [ ] D) Amortized `O(1)` means every operation costs `O(1)`

<details><summary>Answer</summary>

**A, C.** A: an upper bound may be loose. B is wrong: notation and case are independent. C: with collisions. D is wrong: a single operation may cost `O(n)`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why is `append` amortized `O(1)`?

- A) The array is never copied
- B) Capacity grows geometrically and the total copying is linear
- C) Copying runs in a background thread
- D) Input data is random on average

<details><summary>Answer</summary>

**B.** Copies are rare and add up to `O(n)`. A and C are false, D describes the average case, not amortization.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How much extra memory does the function use?

```python
def length(items, i=0):
    return 0 if i == len(items) else 1 + length(items, i + 1)

print(length([1, 2, 3]))
```

<details><summary>Answer</summary>

`O(n)` because of the call stack, although the function creates no data structures. On a long list it ends with `RecursionError`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What costs `O(n)` for a `list` of length n?

- A) `a[0]`
- B) `a.pop()`
- C) `a.pop(0)`
- D) `len(a)`

<details><summary>Answer</summary>

**C.** All elements shift. The other operations are constant (`pop()` amortized).
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Solve the recurrence `T(n) = 4T(n/2) + O(n)`

<details><summary>Answer</summary>

`n^(log₂ 4) = n²`, and `f(n) = n` is polynomially smaller — case 1 of the master theorem: `Θ(n²)`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Why is an algorithm running in `O(N)`, where `N` is the input number itself, not considered polynomial?

<details><summary>Key points of a good answer</summary>

- The input size is the number of bits `b ≈ log₂ N`.
- `O(N) = O(2^b)` — exponential in the input size.
- Such algorithms are called pseudo-polynomial (for example, knapsack by capacity).

</details>
