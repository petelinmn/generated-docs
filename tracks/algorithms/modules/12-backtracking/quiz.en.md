---
title: "Quiz: backtracking"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: backtracking

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many subsets do 5 elements have?

- A) 10
- B) 32
- C) 120

<details><summary>Answer</summary>

**B.** `2⁵`. 120 is the number of permutations, 10 the number of pairs.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is done after returning from the recursive call?

- A) undo the choice
- B) clear the result
- C) nothing

<details><summary>Answer</summary>

**A.** The state must be as before the choice. The result keeps what was found, and without undoing, the choice leaks into sibling branches.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
from itertools import combinations

print(len(list(combinations(range(5), 3))))
```

<details><summary>Answer</summary>

```text
10
```

`C(5, 3) = 10`.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why prune early?

<details><summary>Answer</summary>

A discarded node removes the whole subtree below it.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the bug: `result.append(current)` at a leaf

<details><summary>Answer</summary>

A reference to the mutable list is appended; at the end all entries are equally empty. Append a copy.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you get unique permutations of "aab"?

<details><summary>Answer</summary>

Skip equal values at the same level after sorting (or use a `set` for tiny inputs).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is the bound in branch and bound?

<details><summary>Answer</summary>

An optimistic limit of what the branch can yield.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why choose the most constrained cell in sudoku?

<details><summary>Answer</summary>

Fewer branches and contradictions show up sooner.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 When should search be replaced with DP?

<details><summary>Answer</summary>

When the same states are reached by different paths and only their result is needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you schedule exams so that no student has a clash?

<details><summary>Key points of a good answer</summary>

- It is colouring of a conflict graph.
- Search with a "most connected first" heuristic.
- Prune by available slots.
- For large sizes use a constraint solver or heuristics.

→ [Expert](expert.en.md)

</details>
