---
title: "Quiz: flows and matching"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: flows and matching

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does maximum flow equal?

- A) total capacity leaving the source
- B) the minimum cut
- C) the shortest path length

<details><summary>Answer</summary>

**B.** A is just one of the cuts and may be larger; C has nothing to do with volume.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why a residual network?

- A) to keep history
- B) to allow adding or cancelling flow
- C) to delete extra vertices

<details><summary>Answer</summary>

**B.** Reverse edges let flow be returned. Neither history nor vertex removal is needed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
capacity = {"sa": 4, "at": 2}
print(min(capacity.values()))
```

<details><summary>Answer</summary>

```text
2
```

Flow along a path is limited by its narrowest edge.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a matching?

<details><summary>Answer</summary>

A set of edges with no shared vertices.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the bug: the path search creates no reverse edges

<details><summary>Answer</summary>

An unlucky first path cannot be corrected, and the answer may be below the maximum.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you limit throughput of a node?

<details><summary>Answer</summary>

Split the node and join the halves with an edge of that limit.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Several sources and sinks — what to do?

<details><summary>Answer</summary>

Add a super-source and a super-sink.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does BFS matter in Edmonds–Karp?

<details><summary>Answer</summary>

It guarantees a polynomial number of augmentations.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does a minimum cut give in practice?

<details><summary>Answer</summary>

The set of tightest links: what to upgrade or where the network is vulnerable.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you schedule duty shifts when each person has available days and a shift limit?

<details><summary>Key points of a good answer</summary>

- Network: source → person (capacity = limit) → day (1) → sink (people needed that day).
- Max flow shows whether all days can be covered.
- The cut explains what is missing.
- Preferences call for min-cost flow.

→ [Expert](expert.en.md)

</details>
