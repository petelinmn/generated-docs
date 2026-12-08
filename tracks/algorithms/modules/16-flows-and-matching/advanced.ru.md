---
title: "Потоки и паросочетания: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Потоки и паросочетания: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Остаточная сеть

Для каждого ребра помним, сколько ещё можно пустить, и сколько можно вернуть назад. Обратное ребро исправляет неудачный выбор пути.

```python
residual = {("s", "a"): 1, ("s", "b"): 1, ("a", "b"): 1, ("a", "t"): 1, ("b", "t"): 1}

def push(path):
    for edge in zip(path, path[1:]):
        residual[edge] -= 1
        residual[edge[::-1]] = residual.get(edge[::-1], 0) + 1

push("sabt")                                  # an unlucky first path
print(residual[("s", "b")], residual.get(("b", "a")), residual[("a", "t")])
push("sbat")                                  # goes back along a->b, undoing it
print("total flow 2")
```

```text
1 1 1
total flow 2
```

## Эдмондс — Карп и минимальный разрез

Увеличивающий путь ищется в ширину. Когда сток недостижим, достижимые вершины образуют минимальный разрез.

```python
from collections import deque

def max_flow(capacity, source, sink):
    residual = {u: dict(vs) for u, vs in capacity.items()}
    for u, vs in capacity.items():
        for v in vs:
            residual.setdefault(v, {}).setdefault(u, 0)       # reverse edge
    total = 0
    while True:
        parent = {source: None}
        queue = deque([source])
        while queue and sink not in parent:                    # shortest augmenting path
            u = queue.popleft()
            for v, c in residual[u].items():
                if c > 0 and v not in parent:
                    parent[v] = u
                    queue.append(v)
        if sink not in parent:
            return total, set(parent)
        path, v = [], sink
        while parent[v] is not None:
            path.append((parent[v], v))
            v = parent[v]
        push = min(residual[u][v] for u, v in path)
        for u, v in path:
            residual[u][v] -= push
            residual[v][u] += push
        total += push

net = {"s": {"a": 10, "b": 5}, "a": {"b": 15, "t": 5}, "b": {"t": 10}, "t": {}}
flow, source_side = max_flow(net, "s", "t")
print(flow, sorted(source_side))
print(sum(c for u in source_side for v, c in net[u].items() if v not in source_side))
```

```text
15 ['s']
15
```

## Лучшие практики

- Проверять ответ по величине разреза: они обязаны совпасть.
- Складывать параллельные рёбра.
- Для ограничений на вершины раздваивать вершину на вход и выход.

## Частые ошибки

- ❌ DFS без ограничений при вещественных ёмкостях → ✅ BFS (Эдмондс — Карп) или целые числа.
- ❌ Забыть обратные рёбра → ✅ без них поток может быть неоптимален.

## Сравнение с другими треками

Максимальный поток даёт только объём; при стоимости рёбер нужна задача о потоке минимальной стоимости.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Обход в ширину](../08-graphs/overview.ru.md)

## Источники

- [cp-algorithms: Maximum flow — Ford-Fulkerson and Edmonds-Karp](https://cp-algorithms.com/graph/edmonds_karp.html)
