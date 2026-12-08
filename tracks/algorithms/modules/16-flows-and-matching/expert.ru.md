---
title: "Потоки и паросочетания: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Потоки и паросочетания: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Теорема о максимальном потоке и минимальном разрезе.** Любой поток не больше любого разреза. Когда увеличивающих путей нет, рёбра из достижимой части насыщены, а встречные пусты — поток равен этому разрезу, значит оптимален и он, и разрез.

```python
from itertools import combinations

edges = {("s", "a"): 3, ("s", "b"): 2, ("a", "b"): 1, ("a", "t"): 2, ("b", "t"): 3}
middle = ["a", "b"]
cuts = []
for k in range(len(middle) + 1):
    for group in combinations(middle, k):
        side = {"s", *group}
        cuts.append((sum(c for (u, v), c in edges.items() if u in side and v not in side), sorted(side)))
print(min(cuts))
```

```text
(5, ['a', 'b', 's'])
```

**Целочисленность:** при целых ёмкостях существует целый максимальный поток, поэтому паросочетание можно решать потоком.

## Справочник

| Алгоритм | Время | Примечание |
|---|---|---|
| Форд — Фалкерсон | `O(E·F)` | `F` — величина потока |
| Эдмондс — Карп | `O(V·E²)` | BFS |
| Диниц | `O(V²·E)` | слои и блокирующий поток |
| проталкивание предпотока | `O(V²·√E)` и варианты | быстр на практике |
| Кун (паросочетание) | `O(V·E)` | очень короткий |
| Хопкрофт — Карп | `O(E·√V)` | большие двудольные графы |
| венгерский алгоритм | `O(n³)` | назначения с ценой |

**Назначение с минимальной стоимостью** перебором — `O(n!)`; венгерский алгоритм решает его за `O(n³)`.

```python
from itertools import permutations

cost = [[9, 2, 7], [6, 4, 3], [5, 8, 1]]       # cost[worker][job]
best = min(permutations(range(3)), key=lambda p: sum(cost[w][j] for w, j in enumerate(p)))
print(best, sum(cost[w][j] for w, j in enumerate(best)))
```

```text
(1, 0, 2) 9
```

## Подвохи

### Неориентированное ребро

```python
def as_directed(edges):
    capacity = {}
    for u, v, c in edges:
        capacity.setdefault(u, {})
        capacity.setdefault(v, {})
        capacity[u][v] = capacity[u].get(v, 0) + c
        capacity[v][u] = capacity[v].get(u, 0) + c      # both directions
    return capacity

print(as_directed([("a", "b", 4)]))
```

```text
{'a': {'b': 4}, 'b': {'a': 4}}
```

### Параллельные рёбра затирают друг друга

```python
edges = [("a", "b", 3), ("a", "b", 4)]
overwritten, summed = {}, {}
for u, v, c in edges:
    overwritten[(u, v)] = c
    summed[(u, v)] = summed.get((u, v), 0) + c
print(overwritten, summed)
```

```text
{('a', 'b'): 4} {('a', 'b'): 7}
```

### Достижимость после последней итерации

Минимальный разрез определяется по остаточной сети, а не по насыщенным рёбрам: насыщенное ребро не обязано входить в разрез.

### Рекурсия на больших графах

Рекурсивный поиск пути в Python упирается в предел глубины; для тысяч вершин переписывают на явный стек.

## Компромиссы и альтернативы

- **Кун или Хопкрофт — Карп:** первый проще, второй быстрее на больших графах.
- **Поток или линейное программирование:** поток быстрее, ЛП гибче по ограничениям.
- **Своя реализация или библиотека:** `networkx` и OR-Tools покрывают большинство нужд.

## Вопросы с собеседований

**1. Что такое поток?**

<details><summary>Ответ</summary>

Функция на рёбрах в пределах ёмкостей с сохранением в вершинах, кроме источника и стока.

</details>

**2. Зачем обратные рёбра?**

<details><summary>Ответ</summary>

Чтобы перераспределить уже пущенный поток.

</details>

**3. Что такое разрез?**

<details><summary>Ответ</summary>

Разбиение вершин на две части с источником и стоком по разные стороны.

</details>

**4. Как найти минимальный разрез?**

<details><summary>Ответ</summary>

После максимального потока взять вершины, достижимые в остаточной сети.

</details>

**5. Почему Эдмондс — Карп не зависит от величины потока?**

<details><summary>Ответ</summary>

Кратчайшие пути дают не более `O(V·E)` увеличений.

</details>

**6. Как свести паросочетание к потоку?**

<details><summary>Ответ</summary>

Источник к левой доле, правая к стоку, ёмкости 1.

</details>

**7. Как учесть ёмкость вершины?**

<details><summary>Ответ</summary>

Разделить на две вершины с ребром этой ёмкости.

</details>

**8. Как посчитать непересекающиеся по рёбрам пути?**

<details><summary>Ответ</summary>

Максимальный поток с единичными ёмкостями.

</details>

**9. Что говорит теорема Кёнига?**

<details><summary>Ответ</summary>

В двудольном графе размер максимального паросочетания равен размеру минимального вершинного покрытия.

</details>

**10. Что меняется при стоимостях?**

<details><summary>Ответ</summary>

Нужен поток минимальной стоимости или венгерский алгоритм.

</details>

## Шпаргалка

| Задача | Сведение |
|---|---|
| назначить как можно больше | паросочетание |
| сколько пропустит сеть | max-flow |
| что перерезать дешевле всего | min-cut |
| несколько источников | общий суперисточник |
| лимит на вершину | раздвоить |

## Связанные материалы

- [Кратчайшие пути](../09-shortest-paths-and-mst/overview.ru.md)
- [Балансировка нагрузки](../../../system-design/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [cp-algorithms: Maximum flow — Dinic's algorithm](https://cp-algorithms.com/graph/dinic.html)
- [cp-algorithms: Hungarian Algorithm](https://cp-algorithms.com/graph/hungarian-algorithm.html)
- [NetworkX: Flows](https://networkx.org/documentation/stable/reference/algorithms/flow.html)
