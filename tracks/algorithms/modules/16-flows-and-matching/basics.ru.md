---
title: "Потоки и паросочетания: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Потоки и паросочетания: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [графы](../08-graphs/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Трём людям нужно раздать задачи так, чтобы занято было как можно больше. Жадное назначение может зайти в тупик.

```python
graph = {"ann": ["db", "ui"], "bob": ["db"]}
taken = {}
for worker, jobs in graph.items():
    for job in jobs:
        if job not in taken:
            taken[job] = worker
            break
print(len(taken), "but 2 is possible")
```

```text
1 but 2 is possible
```

## Паросочетание с перестановками

Если задача занята, пробуем переселить её владельца на другую — это увеличивающий путь.

```python
def matching(graph):
    owner = {}                                  # job -> worker
    def assign(worker, seen):
        for job in graph[worker]:
            if job in seen:
                continue
            seen.add(job)
            if job not in owner or assign(owner[job], seen):    # move the current owner
                owner[job] = worker
                return True
        return False
    for worker in graph:
        assign(worker, set())
    return owner

print(matching({"ann": ["db", "ui"], "bob": ["db"], "eve": ["ui", "ops"]}))
```

```text
{'db': 'bob', 'ui': 'ann', 'ops': 'eve'}
```

## Сеть

Та же задача как поток: источник → люди → задачи → сток, все ёмкости 1.

```python
def bipartite_to_network(graph):
    net = {"source": {w: 1 for w in graph}}
    for w, jobs in graph.items():
        net[w] = {j: 1 for j in jobs}
        for j in jobs:
            net[j] = {"sink": 1}
    net["sink"] = {}
    return net

net = bipartite_to_network({"ann": ["db"], "bob": ["db"]})
print(sorted(net), sum(net["source"].values()))
```

```text
['ann', 'bob', 'db', 'sink', 'source'] 2
```

## Ошибки новичка

- ❌ Назначать жадно без переназначений → ✅ увеличивающие пути.
- ❌ Общий `seen` на все вершины → ✅ новый для каждой попытки.
- ❌ Применять к недвудольному графу → ✅ там нужен другой алгоритм.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Жадные алгоритмы](../10-greedy/overview.ru.md)

## Источники

- [cp-algorithms: Kuhn's Algorithm for Maximum Bipartite Matching](https://cp-algorithms.com/graph/kuhn_maximum_bipartite_matching.html)
