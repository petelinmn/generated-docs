---
title: "Exercises: backtracking"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: backtracking

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Balanced parentheses

**Task:** list all valid sequences of `n` pairs.

**Expected result:**

```text
['((()))', '(()())', '(())()', '()(())', '()()()']
```

<details><summary>Hint</summary>

Closing is allowed only if more are open.

</details>

<details><summary>Solution</summary>

```python
def parentheses(n):
    result = []
    def go(s, opened, closed):
        if len(s) == 2 * n:
            result.append(s)
            return
        if opened < n:
            go(s + "(", opened + 1, closed)
        if closed < opened:
            go(s + ")", opened, closed + 1)
    go("", 0, 0)
    return result

print(parentheses(3))
```

```text
['((()))', '(()())', '(())()', '()(())', '()()()']
```

Invalid sequences are never even built.

</details>

## 2. 🟡 Word on a board

**Task:** can a word be formed from adjacent cells without reuse.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

The cell mark is removed after returning.

</details>

<details><summary>Solution</summary>

```python
def exists(board, word):
    rows, cols = len(board), len(board[0])
    seen = set()
    def go(r, c, i):
        if i == len(word):
            return True
        if not (0 <= r < rows and 0 <= c < cols) or (r, c) in seen or board[r][c] != word[i]:
            return False
        seen.add((r, c))
        found = any(go(r + dr, c + dc, i + 1) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)))
        seen.remove((r, c))
        return found
    return any(go(r, c, 0) for r in range(rows) for c in range(cols))

board = ["ABCE", "SFCS", "ADEE"]
print(exists(board, "ABCCED"), exists(board, "ABCB"))
```

```text
True False
```

A mismatched letter cuts the branch immediately.

</details>

## 3. 🔴 Graph colouring

**Task:** colour vertices with `k` colours so neighbours differ.

**Expected result:**

```text
False True
```

<details><summary>Hint</summary>

Higher-degree vertices first.

</details>

<details><summary>Solution</summary>

```python
def color(graph, k):
    order = sorted(graph, key=lambda v: -len(graph[v]))      # hardest vertices first
    colors = {}
    def go(i):
        if i == len(order):
            return True
        v = order[i]
        for c in range(k):
            if all(colors.get(u) != c for u in graph[v]):
                colors[v] = c
                if go(i + 1):
                    return True
                del colors[v]
        return False
    return go(0)

wheel = {0: [1, 2, 3, 4, 5], 1: [0, 2, 5], 2: [0, 1, 3], 3: [0, 2, 4], 4: [0, 3, 5], 5: [0, 4, 1]}
print(color(wheel, 3), color(wheel, 4))
```

```text
False True
```

A wheel with an odd rim needs four colours.

</details>
