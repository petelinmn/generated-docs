---
title: "Графы и обходы: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Графы и обходы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Сильно связная компонента** ориентированного графа — множество вершин, достижимых друг из друга. Алгоритм Тарьяна находит их за один DFS: для вершины хранят номер входа и минимальный номер, достижимый из её поддерева.

```python
def strongly_connected(graph):
    index, low, stack, on_stack, result = {}, {}, [], set(), []
    def visit(v):
        index[v] = low[v] = len(index)
        stack.append(v)
        on_stack.add(v)
        for w in graph[v]:
            if w not in index:
                visit(w)
                low[v] = min(low[v], low[w])
            elif w in on_stack:
                low[v] = min(low[v], index[w])
        if low[v] == index[v]:                  # v is the root of a component
            group = []
            while True:
                w = stack.pop()
                on_stack.discard(w)
                group.append(w)
                if w == v:
                    break
            result.append(sorted(group))
    for v in graph:
        if v not in index:
            visit(v)
    return result

print(strongly_connected({1: [2], 2: [3], 3: [1, 4], 4: [5], 5: [4]}))
```

```text
[[4, 5], [1, 2, 3]]
```

Компоненты Тарьян выдаёт в порядке, обратном топологическому порядку графа компонент.

## Справочник

| Задача | Алгоритм | Сложность |
|---|---|---|
| кратчайший путь без весов | BFS | `O(V + E)` |
| веса 0 и 1 | BFS с деком | `O(V + E)` |
| компоненты связности | BFS или DFS | `O(V + E)` |
| топологический порядок | Кан или DFS | `O(V + E)` |
| сильные компоненты | Тарьян, Косарайю | `O(V + E)` |
| мосты и точки сочленения | DFS с `low` | `O(V + E)` |
| эйлеров путь | алгоритм Хирхольцера | `O(E)` |

**Мост** — ребро, удаление которого разрывает компоненту: из поддерева ребёнка нельзя попасть выше иначе.

```python
def bridges(graph):
    enter, low, found = {}, {}, []
    def visit(v, parent):
        enter[v] = low[v] = len(enter)
        for w in graph[v]:
            if w == parent:
                continue
            if w in enter:
                low[v] = min(low[v], enter[w])
            else:
                visit(w, v)
                low[v] = min(low[v], low[w])
                if low[w] > enter[v]:
                    found.append(tuple(sorted((v, w))))
    for v in graph:
        if v not in enter:
            visit(v, None)
    return found

print(bridges({0: [1, 2], 1: [0, 2], 2: [0, 1, 3], 3: [2, 4], 4: [3]}))
```

```text
[(3, 4), (2, 3)]
```

## Подвохи

### Рекурсивный DFS на длинной цепочке

```python
chain = {i: [i + 1] for i in range(100_000)}
chain[100_000] = []

def depth(node):
    return 1 + max((depth(t) for t in chain[node]), default=0)

try:
    depth(0)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

### Когда отмечать вершину

```python
from collections import deque

n = 200
graph = {i: [j for j in range(n) if j != i] for i in range(n)}      # complete graph

def enqueued(mark_early):
    seen, queue, total = {0} if mark_early else set(), deque([0]), 1
    while queue:
        node = queue.popleft()
        if not mark_early:
            if node in seen:
                continue
            seen.add(node)
        for t in graph[node]:
            if t not in seen:
                if mark_early:
                    seen.add(t)
                queue.append(t)
                total += 1
    return total

print(enqueued(True), enqueued(False))
```

```text
200 19901
```

Если отмечать при извлечении, одна вершина попадает в очередь много раз.

### `defaultdict` создаёт вершины при чтении

```python
from collections import defaultdict

graph = defaultdict(list)
graph["a"].append("b")
if graph["b"]:                           # merely reading creates a node
    pass
print(sorted(graph))
```

```text
['a', 'b']
```

### Изменение графа во время обхода

```python
graph = {1: [2], 2: [], 3: [1]}
try:
    for node in graph:
        graph.setdefault(node * 10, [])
except RuntimeError as error:
    print(error)
```

```text
dictionary changed size during iteration
```

## Компромиссы и альтернативы

- **BFS или DFS:** BFS даёт кратчайшие пути, но держит в памяти целый слой; DFS — только путь.
- **Список или матрица:** матрица выгодна для плотных графов и частой проверки ребра.
- **Своя реализация или библиотека:** для сложного анализа есть `networkx`.

## Вопросы с собеседований

**1. Почему BFS находит кратчайший путь?**

<details><summary>Ответ</summary>

Вершины извлекаются в порядке неубывания расстояния.

</details>

**2. Как найти цикл в неориентированном графе?**

<details><summary>Ответ</summary>

DFS: ребро в посещённую вершину, не являющуюся родителем; или система непересекающихся множеств.

</details>

**3. Что такое DAG?**

<details><summary>Ответ</summary>

Ориентированный граф без циклов.

</details>

**4. Может ли топологических порядков быть несколько?**

<details><summary>Ответ</summary>

Да, если есть независимые вершины.

</details>

**5. Сколько рёбер в дереве из n вершин?**

<details><summary>Ответ</summary>

`n − 1`.

</details>

**6. Как восстановить сам путь после BFS?**

<details><summary>Ответ</summary>

Хранить для каждой вершины предка и пройти по нему назад.

</details>

**7. Какова сложность DFS на матрице смежности?**

<details><summary>Ответ</summary>

`O(V²)`.

</details>

**8. Что такое двунаправленный BFS?**

<details><summary>Ответ</summary>

Поиск одновременно от старта и цели; фронты меньше.

</details>

**9. Как проверить достижимость многих пар?**

<details><summary>Ответ</summary>

Сжать сильные компоненты и считать достижимость по DAG, например битовыми множествами.

</details>

**10. Когда граф не нужно строить явно?**

<details><summary>Ответ</summary>

Когда соседей можно вычислить: сетка, состояния головоломки.

</details>

## Шпаргалка

| Вижу в задаче | Беру |
|---|---|
| минимум шагов | BFS |
| «острова», группы | DFS или BFS по компонентам |
| порядок зависимостей | топологическая сортировка |
| «есть ли цикл» | три цвета или Кан |
| две команды без конфликтов | двудольная раскраска |

## Связанные материалы

- [Кратчайшие пути и остовные деревья](../09-shortest-paths-and-mst/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [cp-algorithms: Strongly connected components](https://cp-algorithms.com/graph/strongly-connected-components.html)
- [cp-algorithms: Bridge searching](https://cp-algorithms.com/graph/bridge-searching.html)
- [Python: graphlib](https://docs.python.org/3/library/graphlib.html)
