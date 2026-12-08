---
title: "Exercises: graphs and traversals"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: graphs and traversals

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Islands

**Task:** count connected groups of ones on a grid.

**Expected result:**

```text
3
```

<details><summary>Hint</summary>

Put land cells in a set; remove them while traversing.

</details>

<details><summary>Solution</summary>

```python
def islands(grid):
    land = {(r, c) for r, row in enumerate(grid) for c, ch in enumerate(row) if ch == "1"}
    count = 0
    while land:
        stack = [land.pop()]
        count += 1
        while stack:
            r, c = stack.pop()
            for p in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if p in land:
                    land.remove(p)
                    stack.append(p)
    return count

print(islands(["11000", "11000", "00100", "00011"]))
```

```text
3
```

The set of unvisited cells serves as both the graph and the marks.

</details>

## 2. 🟡 Build waves

**Task:** split tasks into groups that can run in parallel.

**Expected result:**

```text
[['core'], ['api', 'web'], ['e2e']]
```

<details><summary>Hint</summary>

`prepare`, `get_ready`, `done`.

</details>

<details><summary>Solution</summary>

```python
from graphlib import TopologicalSorter

def waves(deps):
    sorter = TopologicalSorter(deps)
    sorter.prepare()
    result = []
    while sorter.is_active():
        ready = sorter.get_ready()          # everything here can run in parallel
        result.append(sorted(ready))
        sorter.done(*ready)
    return result

print(waves({"api": {"core"}, "web": {"core"}, "e2e": {"api", "web"}}))
```

```text
[['core'], ['api', 'web'], ['e2e']]
```

The number of waves equals the length of the longest dependency chain.

</details>

## 3. 🔴 Word ladder

**Task:** find the shortest chain of words changing one letter at a time.

**Expected result:**

```text
['cat', 'cot', 'cog', 'dog']
```

<details><summary>Hint</summary>

BFS over words remembering the parent.

</details>

<details><summary>Solution</summary>

```python
from collections import deque

def word_ladder(start, end, words):
    queue, parent = deque([start]), {start: None}
    while queue:
        word = queue.popleft()
        if word == end:
            path = []
            while word:
                path.append(word)
                word = parent[word]
            return path[::-1]
        for other in words:
            if other not in parent and sum(a != b for a, b in zip(word, other)) == 1:
                parent[other] = word
                queue.append(other)
    return None

print(word_ladder("cat", "dog", ["cot", "cog", "dog", "dot", "bat"]))
```

```text
['cat', 'cot', 'cog', 'dog']
```

For a large dictionary neighbours are found via patterns like `c*t`, not by scanning all words.

</details>
