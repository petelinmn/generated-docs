---
title: "Quiz: dynamic programming"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: dynamic programming

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which sign makes DP useful?

- A) subproblems repeat
- B) the input is sorted
- C) the data has cycles

<details><summary>Answer</summary>

**A.** Without repetition there is nothing to remember. Sorting and cycles are irrelevant.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is tabulation?

- A) recursion with a cache
- B) filling a table bottom-up
- C) printing results as a table

<details><summary>Answer</summary>

**B.** A is memoization, C is just formatting.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
dp = [0, 1]
for i in range(2, 7):
    dp.append(dp[i - 1] + dp[i - 2])
print(dp[-1])
```

<details><summary>Answer</summary>

```text
8
```

This is the sixth Fibonacci number.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many states has LCS of strings of length 1000 and 2000?

<details><summary>Answer</summary>

About two million.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the bug: `dp = [[0] * 5] * 5`

<details><summary>Answer</summary>

All rows are the same list: writing to one changes all. Use `[[0] * 5 for _ in range(5)]`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Knapsack traverses capacity upwards. What happens?

<details><summary>Answer</summary>

Each item may be taken any number of times.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why must cached function arguments be hashable?

<details><summary>Answer</summary>

The cache is a dictionary keyed by the arguments.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you get the coins, not just their number?

<details><summary>Answer</summary>

Record the chosen coin for each amount and walk back.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `O(n·W)` not polynomial?

<details><summary>Answer</summary>

Writing `W` takes `log W` bits, while time grows linearly in `W` itself.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you compare two versions of a file, like `diff`?

<details><summary>Key points of a good answer</summary>

- File lines are sequence elements.
- Find the longest common subsequence.
- The remaining lines are deletions and additions.
- Large files need leaner algorithms (such as Myers).

→ [Expert](expert.en.md)

</details>
