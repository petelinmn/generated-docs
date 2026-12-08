---
title: "Упражнения: графы и обходы"
lang: ru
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

# Упражнения: графы и обходы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Острова

**Задача:** посчитай связные группы единиц на сетке.

**Ожидаемый результат:**

```text
3
```

<details><summary>Подсказка</summary>

Клетки суши — в множество; удаляй при обходе.

</details>

<details><summary>Решение</summary>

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

Множество непосещённых совмещает хранение графа и отметки.

</details>

## 2. 🟡 Волны сборки

**Задача:** разбей задачи на группы, которые можно выполнять параллельно.

**Ожидаемый результат:**

```text
[['core'], ['api', 'web'], ['e2e']]
```

<details><summary>Подсказка</summary>

`prepare`, `get_ready`, `done`.

</details>

<details><summary>Решение</summary>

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

Число волн равно длине самой длинной цепочки зависимостей.

</details>

## 3. 🔴 Лестница слов

**Задача:** найди кратчайшую цепочку слов, меняя по одной букве.

**Ожидаемый результат:**

```text
['cat', 'cot', 'cog', 'dog']
```

<details><summary>Подсказка</summary>

BFS по словам с запоминанием предка.

</details>

<details><summary>Решение</summary>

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

Для большого словаря соседей ищут по шаблонам вроде `c*t`, а не перебором всех слов.

</details>
