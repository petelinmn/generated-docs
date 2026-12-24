---
title: "Графы и обходы: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Графы и обходы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [стеки и очереди](../03-stacks-queues-hash-tables/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Структуры предыдущих модулей хранили последовательности или иерархии. Реальные связи сложнее: дороги между городами, зависимости пакетов, друзья в сети. Это граф. Очередь из [модуля 03](../03-stacks-queues-hash-tables/basics.ru.md) — главный инструмент обхода. К концу модуля читатель умеет:

- описывать граф списками смежности и выбирать представление;
- находить кратчайшие по числу рёбер пути поиском в ширину (BFS);
- находить компоненты связности обходом в глубину (DFS);
- упорядочивать зависимости топологической сортировкой и находить циклы.

## Модель: города и дороги

**Граф** — набор **вершин** (города) и **рёбер** (дороги между ними). Рёбра бывают без направления (дорога в обе стороны) и ориентированные («A зависит от B»). Граф хранят **списком смежности** (для каждой вершины список соседей, память `O(V + E)`) или матрицей смежности (таблица V×V, `O(V²)`, подходит для плотных графов). **Обход** посещает все достижимые вершины. **BFS** идёт слоями (сначала соседи, потом соседи соседей) на очереди, поэтому первое достижение вершины идёт кратчайшим по числу рёбер путём. **DFS** идёт по пути до тупика и возвращается, на стеке или рекурсии.

```mermaid
flowchart LR
  A((A)) --- B((B))
  A --- C((C))
  B --- D((D))
  C --- D
  D --- E((E))
```

## Зачем это нужно

Вопросы «можно ли добраться», «что зависит от чего», «сколько шагов минимум» — это вопросы о графе.

## Представления

| Представление | Память | Есть ли ребро | Соседи |
|---|---|---|---|
| список смежности | `O(V + E)` | `O(степень)` | быстро |
| матрица смежности | `O(V²)` | `O(1)` | `O(V)` |
| список рёбер | `O(E)` | `O(E)` | `O(E)` |

```python
from collections import defaultdict

edges = [(0, 1), (0, 2), (1, 2), (3, 4)]
graph = defaultdict(list)
for a, b in edges:                      # undirected: store both directions
    graph[a].append(b)
    graph[b].append(a)

print(dict(graph))
```

```text
{0: [1, 2], 1: [0, 2], 2: [0, 1], 3: [4], 4: [3]}
```

## Обход в ширину

Вершины обходятся слоями по расстоянию от старта, поэтому первое посещение — по кратчайшему пути. Нужна очередь.

```python
from collections import deque

graph = {"A": ["B", "C"], "B": ["A", "D"], "C": ["A", "D"], "D": ["B", "C", "E"], "E": ["D"]}

def distances(start):
    dist = {start: 0}
    queue = deque([start])
    while queue:
        node = queue.popleft()
        for next_node in graph[node]:
            if next_node not in dist:           # mark when enqueued, not when dequeued
                dist[next_node] = dist[node] + 1
                queue.append(next_node)
    return dist

print(distances("A"))
```

```text
{'A': 0, 'B': 1, 'C': 1, 'D': 2, 'E': 3}
```

## Обход в глубину и компоненты

DFS идёт по пути до конца и возвращается. Запуская обход из каждой непосещённой вершины, находят компоненты связности.

```python
graph = {0: [1, 2], 1: [0, 2], 2: [0, 1], 3: [4], 4: [3], 5: []}

def components(graph):
    seen, result = set(), []
    for start in graph:
        if start in seen:
            continue
        stack, group = [start], []
        seen.add(start)
        while stack:
            node = stack.pop()
            group.append(node)
            for next_node in graph[node]:
                if next_node not in seen:
                    seen.add(next_node)
                    stack.append(next_node)
        result.append(sorted(group))
    return result

print(components(graph))
```

```text
[[0, 1, 2], [3, 4], [5]]
```

## Сценарий: порядок сборки по зависимостям

Задачи сборки зависят друг от друга: тест ждёт компиляции, развёртывание — тестов и упаковки. Это ориентированный граф «задача → зависимости», а нужный порядок — топологическая сортировка. Алгоритм Кана выдаёт готовые задачи в очередь и ловит циклы.

```python
from collections import deque

def build_order(depends_on):
    """Topological sort (Kahn): a task is ready when all its dependencies are done."""
    waiting = {task: len(deps) for task, deps in depends_on.items()}
    dependents = {task: [] for task in depends_on}
    for task, deps in depends_on.items():
        for dep in deps:
            dependents[dep].append(task)
    ready = deque(sorted(t for t, n in waiting.items() if n == 0))
    order = []
    while ready:
        task = ready.popleft()
        order.append(task)
        for nxt in sorted(dependents[task]):
            waiting[nxt] -= 1
            if waiting[nxt] == 0:
                ready.append(nxt)
    if len(order) != len(depends_on):
        stuck = sorted(t for t, n in waiting.items() if n > 0)
        raise ValueError(f"cycle among: {stuck}")
    return order

pipeline = {
    "compile": ["generate", "fetch"],
    "fetch": [],
    "generate": [],
    "test": ["compile"],
    "package": ["compile", "docs"],
    "docs": [],
    "deploy": ["test", "package"],
}
print(build_order(pipeline))

pipeline["fetch"] = ["deploy"]            # fetch now waits for deploy: a cycle
try:
    build_order(pipeline)
except ValueError as error:
    print("ValueError:", error)
```

```text
['docs', 'fetch', 'generate', 'compile', 'package', 'test', 'deploy']
ValueError: cycle among: ['compile', 'deploy', 'fetch', 'package', 'test']
```

### Разбор

- Для каждой задачи считается число неготовых зависимостей (`waiting`). Задачи с нулём в очереди готовы. Взяв задачу, алгоритм уменьшает счётчики её зависимых; ставшие нулевыми добавляются в очередь. Порядок в выводе: сначала задачи без зависимостей, затем остальные по готовности.
- Время `O(V + E)`: каждая задача и каждая зависимость обрабатываются один раз; граф хранится списками смежности ([раздел «Представления»](#представления)).
- Если задач в результате меньше, чем во входе, остались задачи, ожидающие друг друга: цикл. В примере `fetch` ждёт `deploy`, а `deploy` косвенно ждёт `fetch`, поэтому алгоритм сообщает участников цикла.
- Та же идея работает у менеджеров пакетов, сборщиков (`make`, Gradle) и планировщиков задач (Airflow).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| кратчайший путь по числу шагов (рёбра без весов) | BFS | DFS (путь не обязательно кратчайший) |
| кратчайший путь с весами рёбер | алгоритм Дейкстры ([модуль 09](../09-shortest-paths-and-mst/basics.ru.md)) | BFS |
| связность, компоненты, лабиринты | DFS или BFS | перебор всех пар |
| порядок с зависимостями, поиск циклов | топологическая сортировка | простая сортировка списка |
| очень плотный граф, частые проверки «есть ли ребро» | матрица смежности | список смежности |

Сравнение с аналогами: Список смежности экономит память на разреженных графах (в реальных сетях рёбер намного меньше `V²`), матрица даёт проверку ребра за `O(1)`, но требует `O(V²)` памяти. Для данных, где важны связи, есть графовые базы данных (Neo4j) и рекурсивные запросы в SQL; в [распределённых системах](../../../distributed-systems/overview.ru.md) графы описывают зависимости сервисов. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему в BFS вершину помечают посещённой при добавлении в очередь, а не при извлечении?
2. Что произойдёт в `build_order`, если у задачи есть зависимость, которой нет среди ключей?
3. Сколько компонент связности в графе из 6 вершин с рёбрами `0–1`, `1–2`, `3–4`?

<details>
<summary>Ответы</summary>

1. Иначе одну вершину могут добавить в очередь несколько раз до того, как до неё дойдёт очередь: работа и память растут; пометка при добавлении гарантирует однократность.
2. В `dependents[dep]` будет `KeyError`: вход должен содержать все задачи как ключи, пусть и с пустыми списками.
3. Три: `{0, 1, 2}`, `{3, 4}` и `{5}`.

</details>

## Ошибки новичка

- ❌ Не отмечать посещённые → ✅ в графе с циклом обход не закончится.
- ❌ `list.pop(0)` в BFS → ✅ `deque.popleft()` за `O(1)`.
- ❌ В неориентированном графе добавить ребро в одну сторону → ✅ в обе.

## Итоги

- Граф — вершины и рёбра; хранят списком смежности (`O(V + E)`) или матрицей (`O(V²)`).
- BFS на очереди обходит слоями и находит кратчайшие пути по числу рёбер; отмечать вершину нужно при добавлении в очередь.
- DFS на стеке или рекурсии идёт вглубь; с запуском из каждой непосещённой вершины находит компоненты связности.
- Топологическая сортировка (Кан) упорядочивает зависимости за `O(V + E)` и находит циклы.
- Для рёбер с весами нужны другие алгоритмы: Дейкстра.

**Дальше:** как искать кратчайшие пути, когда у рёбер есть веса, — алгоритм Дейкстры — в [модуле 09](../09-shortest-paths-and-mst/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Деревья — частный случай графа](../06-trees/overview.ru.md)

## Источники

- [Python: collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
- [cp-algorithms: Breadth-first search](https://cp-algorithms.com/graph/breadth-first-search.html)
- [cp-algorithms: Depth-first search](https://cp-algorithms.com/graph/depth-first-search.html)
