---
title: "Кратчайшие пути и остовные деревья: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 09-shortest-paths-and-mst
part: 2
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Кратчайшие пути и остовные деревья: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Корректность Дейкстры** опирается на то, что продление пути не может его укоротить. Отрицательное ребро это нарушает.

**Остовные деревья** строятся жадно благодаря свойству разреза: самое дешёвое ребро, пересекающее любой разрез графа, принадлежит некоторому минимальному остовному дереву.

**Система непересекающихся множеств** со сжатием путей и объединением по размеру работает за амортизированное `O(α(n))`, где `α` — обратная функция Аккермана, на практике не больше 4.

## Справочник

| Алгоритм | Задача | Веса | Сложность |
|---|---|---|---|
| BFS | из одной вершины | равные | `O(V + E)` |
| 0-1 BFS | из одной | 0 и 1 | `O(V + E)` |
| Дейкстра с кучей | из одной | `≥ 0` | `O((V + E) log V)` |
| A* | до одной цели | `≥ 0` | зависит от эвристики |
| Беллман — Форд | из одной | любые | `O(V·E)` |
| Флойд — Уоршелл | все пары | любые без отрицательных циклов | `O(V³)` |
| Джонсон | все пары, разреженный | любые | `O(V·E log V)` |
| Краскал | остовное дерево | любые | `O(E log E)` |
| Прим с кучей | остовное дерево | любые | `O(E log V)` |

## Подвохи

### Отрицательное ребро ломает Дейкстру

```python
import heapq

graph = {"A": {"B": 1, "C": 2}, "B": {"D": 1}, "C": {"B": -2}, "D": {}}

def visit_once(start):
    dist, done, heap = {start: 0}, set(), [(0, start)]
    while heap:
        _, node = heapq.heappop(heap)
        if node in done:
            continue
        done.add(node)
        for t, w in graph[node].items():
            if t not in done and dist[node] + w < dist.get(t, 10**9):
                dist[t] = dist[node] + w
                heapq.heappush(heap, (dist[t], t))
    return dist

print(visit_once("A")["D"], "correct answer is 1")
```

```text
2 correct answer is 1
```

### Порядок циклов во Флойде

```python
INF = 10**9

def floyd(order):
    d = [[0, INF, 1, INF], [INF, 0, INF, INF], [INF, INF, 0, 1], [INF, 1, INF, 0]]   # path 0-2-3-1
    for a in range(4):
        for b in range(4):
            for c in range(4):
                i, j, k = (a, b, c) if order == "ijk" else (b, c, a)
                d[i][j] = min(d[i][j], d[i][k] + d[k][j])
    return d[0][1]

print(floyd("kij"), floyd("ijk"))
```

```text
3 1000000000
```

Промежуточная вершина `k` должна быть внешним циклом.

### Остовное дерево не даёт кратчайших путей

```python
edges = {(0, 1): 2, (1, 2): 2, (0, 2): 3}
# minimum spanning tree takes 0-1 and 1-2 (weight 4)
print("path 0->2 inside the tree:", edges[0, 1] + edges[1, 2])
print("shortest path 0->2:", edges[0, 2])
```

```text
path 0->2 inside the tree: 4
shortest path 0->2: 3
```

### Сравнение дробных расстояний

```python
a = 0.1 + 0.2
b = 0.3
print(a < b, a > b, a - b < 1e-9)
```

```text
False True True
```

## Компромиссы и альтернативы

- **Дейкстра или A*:** A* быстрее при хорошей эвристике, но она зависит от задачи.
- **Краскал или Прим:** первый удобен со списком рёбер, второй — с плотным графом.
- **Предварительные вычисления:** навигаторы заранее строят вспомогательные структуры, чтобы запросы были мгновенными.

## Вопросы с собеседований

**1. Почему Дейкстра не работает с отрицательными весами?**

<details><summary>Ответ</summary>

Окончательное расстояние вершины может позже улучшиться.

</details>

**2. Что такое релаксация?**

<details><summary>Ответ</summary>

Улучшение расстояния через ребро.

</details>

**3. Как найти отрицательный цикл?**

<details><summary>Ответ</summary>

Лишней итерацией Беллмана — Форда.

</details>

**4. Что такое допустимая эвристика?**

<details><summary>Ответ</summary>

Не завышающая истинное расстояние до цели.

</details>

**5. Чем A* с нулевой эвристикой отличается от Дейкстры?**

<details><summary>Ответ</summary>

Ничем.

</details>

**6. Единственно ли минимальное остовное дерево?**

<details><summary>Ответ</summary>

Да, если все веса различны; иначе может быть несколько.

</details>

**7. Как найти самый длинный путь в DAG?**

<details><summary>Ответ</summary>

Динамикой в топологическом порядке. В общем графе задача NP-трудна.

</details>

**8. Где применяют систему непересекающихся множеств?**

<details><summary>Ответ</summary>

Краскал, связность при добавлении рёбер, объединение дубликатов.

</details>

**9. Как найти путь с минимальным «самым тяжёлым ребром»?**

<details><summary>Ответ</summary>

Путь в минимальном остовном дереве или изменённый Дейкстра с `max`.

</details>

**10. Сколько рёбер в остовном дереве?**

<details><summary>Ответ</summary>

`V − 1` для связного графа.

</details>

## Шпаргалка

| Ситуация | Алгоритм |
|---|---|
| веса `≥ 0` | Дейкстра |
| есть отрицательные | Беллман — Форд |
| все пары, мало вершин | Флойд — Уоршелл |
| есть оценка до цели | A* |
| соединить всё дёшево | Краскал или Прим |

## Связанные материалы

- [Жадные алгоритмы](../10-greedy/overview.ru.md)
- [Динамическое программирование](../11-dynamic-programming/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [cp-algorithms: Dijkstra](https://cp-algorithms.com/graph/dijkstra.html)
- [cp-algorithms: Disjoint Set Union](https://cp-algorithms.com/data_structures/disjoint_set_union.html)
- [cp-algorithms: 0-1 BFS](https://cp-algorithms.com/graph/01_bfs.html)
