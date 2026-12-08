---
title: "Quiz: heaps and priority queues"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: heaps and priority queues

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is the minimum in a min-heap?

- A) `heap[0]`
- B) `heap[-1]`
- C) `heap[len(heap) // 2]`

<details><summary>Answer</summary>

**A.** The invariant lifts the minimum to the root; the end and middle can hold anything.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Complexity of insertion?

- A) `O(1)`
- B) `O(log n)`
- C) `O(n)`

<details><summary>Answer</summary>

**B.** The element rises at most the tree height. `O(n)` is the cost of insertion into a sorted list.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import heapq

h = [4, 1, 3]
heapq.heapify(h)
print(heapq.heappop(h), heapq.heappop(h))
```

<details><summary>Answer</summary>

```text
1 3
```

Elements come out in increasing order.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Indices of the children of element 3?

<details><summary>Answer</summary>

7 and 8: `2i + 1` and `2i + 2`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which heap finds the k largest?

- A) a min-heap of size k
- B) a max-heap of size k
- C) a min-heap of all elements

<details><summary>Answer</summary>

**A.** The worst of the best is on top and easy to evict. A max-heap would have the best on top, and C needs `O(n)` memory.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: a task priority is changed by `heap[i] = (new, job)`

<details><summary>Answer</summary>

The heap invariant is broken. Add a new entry and skip the old one, or call `heapify`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why the counter in `(priority, count, item)`?

<details><summary>Answer</summary>

So that equal priorities do not compare `item` and arrival order is kept.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does `heapreplace` differ from `heappushpop`?

<details><summary>Answer</summary>

`heapreplace` pops first then pushes; `heappushpop` the other way round.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `heapify` linear?

<details><summary>Answer</summary>

Most nodes are near the bottom and sink only a few levels; the sum is bounded by `O(n)`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you build a delayed task scheduler on a heap?

<details><summary>Key points of a good answer</summary>

- A heap keyed by run time.
- Sleep until the top time, wake when an earlier one is added.
- Cancel via lazy deletion.
- A counter for equal times.
- Synchronization with several threads.

→ [Expert](expert.en.md)

</details>
