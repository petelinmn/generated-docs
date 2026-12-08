---
title: "Упражнения: кратчайшие пути и остовные деревья"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 09-shortest-paths-and-mst
part: 2
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: кратчайшие пути и остовные деревья

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Время рассылки

**Задача:** за какое время сигнал из источника достигнет всех узлов; `-1`, если не всех.

**Ожидаемый результат:**

```text
2 -1
```

<details><summary>Подсказка</summary>

Максимум из кратчайших расстояний.

</details>

<details><summary>Решение</summary>

```python
import heapq

def delivery_time(times, n, source):
    graph = {i: [] for i in range(1, n + 1)}
    for a, b, t in times:
        graph[a].append((b, t))
    dist, heap = {}, [(0, source)]
    while heap:
        d, node = heapq.heappop(heap)
        if node in dist:
            continue
        dist[node] = d
        for b, t in graph[node]:
            if b not in dist:
                heapq.heappush(heap, (d + t, b))
    return max(dist.values()) if len(dist) == n else -1

print(delivery_time([(2, 1, 1), (2, 3, 1), (3, 4, 1)], 4, 2), delivery_time([(1, 2, 1)], 2, 2))
```

```text
2 -1
```

Вариант с отметкой при извлечении не требует массива расстояний заранее.

</details>

## 2. 🟡 Лишнее соединение

**Задача:** найди первое ребро, замыкающее цикл.

**Ожидаемый результат:**

```text
(1, 4)
```

<details><summary>Подсказка</summary>

Система непересекающихся множеств.

</details>

<details><summary>Решение</summary>

```python
def redundant(n, edges):
    parent = list(range(n + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in edges:
        ra, rb = find(a), find(b)
        if ra == rb:
            return a, b
        parent[ra] = rb

print(redundant(4, [(1, 2), (2, 3), (3, 4), (1, 4), (1, 3)]))
```

```text
(1, 4)
```

Обход графа после каждого ребра дал бы квадратичное время.

</details>

## 3. 🔴 Выгодный круг обмена

**Задача:** определи, можно ли обменом по кругу получить больше, чем было.

**Ожидаемый результат:**

```text
False True
```

<details><summary>Подсказка</summary>

Произведение курсов больше 1 — это отрицательная сумма `-log`.

</details>

<details><summary>Решение</summary>

```python
import math

def best_rate(rates, start):
    # a profitable cycle is a negative cycle for weights -log(rate)
    edges = [(a, b, -math.log(r)) for (a, b), r in rates.items()]
    nodes = {a for a, _, _ in edges} | {b for _, b, _ in edges}
    dist = {v: 0.0 if v == start else math.inf for v in nodes}
    for _ in range(len(nodes) - 1):
        for a, b, w in edges:
            dist[b] = min(dist[b], dist[a] + w)
    return any(dist[a] + w < dist[b] - 1e-12 for a, b, w in edges)

fair = {("usd", "eur"): 0.9, ("eur", "usd"): 1.1}
rich = {("usd", "eur"): 0.9, ("eur", "gbp"): 0.9, ("gbp", "usd"): 1.3}
print(best_rate(fair, "usd"), best_rate(rich, "usd"))
```

```text
False True
```

Логарифм превращает произведение в сумму, а Беллман — Форд находит отрицательный цикл. Допуск нужен из-за округления.

</details>
