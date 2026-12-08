---
title: "Quiz: sorting"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: sorting

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the code print?

```python
a = [3, 1, 2]
print(a.sort(), a)
```

<details><summary>Answer</summary>

```text
None [1, 2, 3]
```

`sort` changes the list and returns `None`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Worst-case complexity of merge sort

- A) `O(n)`
- B) `O(n log n)`
- C) `O(n²)`
- D) `O(log n)`

<details><summary>Answer</summary>

**B.** `log n` levels of `O(n)` each. C belongs to quicksort and insertion sort.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 On which data does insertion sort run in `O(n)`?

- A) random
- B) already sorted
- C) sorted in descending order
- D) any

<details><summary>Answer</summary>

**B.** The inner loop does not run. For C every element is shifted to the start.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
print(sorted(["10", "2", "1"]), sorted(["10", "2", "1"], key=int))
```

<details><summary>Answer</summary>

```text
['1', '10', '2'] ['1', '2', '10']
```

Strings are compared character by character.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select all algorithms that are stable in their usual implementation

- [ ] A) insertion sort
- [ ] B) merge sort
- [ ] C) in-place quicksort
- [ ] D) heapsort

<details><summary>Answer</summary>

**A, B.** C and D move elements over long distances, changing the order of equal ones.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 When does counting sort pay off?

- A) keys are long strings
- B) integers from a small range
- C) any objects with `__lt__`
- D) floating-point numbers

<details><summary>Answer</summary>

**B.** Memory and time are `O(n + k)`. Other keys cannot be used cheaply as indexes.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug

```python
scores = [("bob", 90), ("ann", 90), ("eve", 70)]
# wanted: score descending, then name ascending
print(sorted(scores, key=lambda s: (s[1], s[0]), reverse=True))
```

<details><summary>Answer</summary>

`reverse=True` flips both keys, so names go in descending order. Use `key=lambda s: (-s[1], s[0])` without `reverse`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does quicksort choose a random pivot?

<details><summary>Answer</summary>

So that no fixed input (a sorted one, for example) is guaranteed to cause degenerate partitions.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How many comparisons does `sorted` make on an already sorted list of n elements?

- A) about `n log n`
- B) `n − 1`
- C) 0
- D) `n²/2`

<details><summary>Answer</summary>

**B.** The whole list is one run, and recognizing it is enough.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How do you sort 100 GB of numbers with 4 GB of memory?

<details><summary>Key points of a good answer</summary>

- Read portions that fit in memory, sort and write them out.
- Merge the files with a k-way merge using a heap.
- Read in buffers to reduce disk accesses.

</details>
