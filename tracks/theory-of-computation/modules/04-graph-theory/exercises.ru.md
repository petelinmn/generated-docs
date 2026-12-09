---
title: "Упражнения: теория графов"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 04-graph-theory
part: 1
tags: [graph-theory, havel-hakimi, euler-path, graph-coloring, spanning-tree]
status: draft
updated: 2026-12-09
---

# Упражнения: теория графов

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
import itertools
from collections import defaultdict, deque

def build(es):
    a = defaultdict(set)
    for u, v in es:
        a[u].add(v)
        a[v].add(u)
    return a

def bfs(adj, s):
    dist = {s: 0}
    q = deque([s])
    while q:
        u = q.popleft()
        for w in adj[u]:
            if w not in dist:
                dist[w] = dist[u] + 1
                q.append(w)
    return dist
```

## 1. Бывает ли такой граф?

Напишите `graphical(seq)`: по списку степеней определить, существует ли простой граф с такими степенями. Проверьте `[3,3,2,2,2]`, `[3,3,3]`, `[4,1,1,1,1]`, `[3,3,3,1]`.

<details><summary>Подсказка</summary>

Алгоритм Хавела — Хакими: возьмите наибольшую степень `d`, удалите её и вычтите 1 у следующих `d` наибольших. Если где-то получится отрицательное число или не хватит вершин — графа нет. Сумма должна быть чётной ([лемма о рукопожатиях](basics.ru.md#лемма-о-рукопожатиях)), но этого мало.
</details>

<details><summary>Решение</summary>

```python
def graphical(seq):
    seq = sorted(seq, reverse=True)
    while seq:
        if seq[0] < 0 or seq[0] > len(seq) - 1:
            return False
        d = seq.pop(0)
        for i in range(d):
            seq[i] -= 1
        seq.sort(reverse=True)
        if seq and seq[-1] < 0:
            return False
    return True

print(graphical([3, 3, 2, 2, 2]), graphical([3, 3, 3]), graphical([4, 1, 1, 1, 1]), graphical([3, 3, 3, 1]))
```

```text
True False True False
```

В `[3,3,3,1]` сумма чётна (10), но графа нет: три вершины степени 3 требуют каждая соединения с остальными тремя, и тогда степень четвёртой была бы 3, а не 1.
</details>

## 2. Компоненты и деревья

Для графа с рёбрами `(1,2),(2,3),(4,5),(5,6),(6,4)` найдите компоненты связности и определите, какая из них — дерево.

<details><summary>Подсказка</summary>

Компонента с `k` вершинами — дерево, если в ней `k − 1` ребро. См. [деревья](basics.ru.md#деревья).
</details>

<details><summary>Решение</summary>

```python
es = [(1, 2), (2, 3), (4, 5), (5, 6), (6, 4)]
a = build(es)
seen = set()
for s in sorted(a):
    if s in seen:
        continue
    c = set(bfs(a, s))
    seen |= c
    m = sum(1 for u, v in es if u in c)
    print(sorted(c), "tree" if m == len(c) - 1 else "has cycle")
```

```text
[1, 2, 3] tree
[4, 5, 6] has cycle
```
</details>

## 3. «Домик» одним росчерком

Граф «домик» — рёбра `(1,2),(2,3),(3,4),(4,1),(1,5),(2,5)`. Можно ли нарисовать его, не отрывая карандаша и не повторяя рёбер? Что будет, если добавить рёбра `(3,5)` и `(4,5)`?

<details><summary>Подсказка</summary>

Посчитайте вершины нечётной степени. См. [эйлеровы пути](advanced.ru.md#эйлеровы-пути).
</details>

<details><summary>Решение</summary>

```python
def odd(es):
    a = build(es)
    return sorted(v for v in a if len(a[v]) % 2)

house = [(1, 2), (2, 3), (3, 4), (4, 1), (1, 5), (2, 5)]
print(odd(house), odd(house + [(3, 5), (4, 5)]))
```

```text
[1, 2] [1, 2, 3, 4]
```

Две нечётные вершины — эйлеров путь есть, он идёт от 1 до 2 (или наоборот). После добавления рёбер нечётных вершин четыре — нарисовать нельзя.
</details>

## 4. Хроматическое число графа Петерсена

Постройте граф Петерсена (внешний цикл `0–4`, внутренняя «звезда» `5–9`, спицы `i–(i+5)`) и найдите его хроматическое число перебором.

<details><summary>Подсказка</summary>

Внешний цикл — нечётный, значит, хватит ли двух цветов? Нет. Проверьте 3 цвета полным перебором ([раскраска](advanced.ru.md#раскраска-вершин)).
</details>

<details><summary>Решение</summary>

```python
pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
P = build(pet)

def chromatic(adj):
    vs = sorted(adj)
    for k in range(1, len(vs) + 1):
        for assign in itertools.product(range(k), repeat=len(vs)):
            col = dict(zip(vs, assign))
            if all(col[u] != col[v] for u in vs for v in adj[u]):
                return k

print(len(pet), {len(P[v]) for v in P}, chromatic(P))
```

```text
15 {3} 3
```

15 рёбер, все степени 3, `χ = 3`.
</details>

## 5. Остовные деревья

Посчитайте остовные деревья в `K₄`, в `K₄` без одного ребра и в цикле из 4 вершин.

<details><summary>Подсказка</summary>

Остовное дерево — подмножество из `n − 1` ребра, которое связывает все вершины. Для `K₄` ожидается ответ формулы Кэли ([остовные деревья](advanced.ru.md#остовные-деревья-и-формула-кэли)).
</details>

<details><summary>Решение</summary>

```python
def count_spanning(es, vs):
    c = 0
    for sub in itertools.combinations(es, len(vs) - 1):
        a = build(sub)
        if len(a) == len(vs) and len(bfs(a, vs[0])) == len(vs):
            c += 1
    return c

k4 = list(itertools.combinations(range(4), 2))
print(count_spanning(k4, list(range(4))),
      count_spanning([e for e in k4 if e != (0, 1)], list(range(4))),
      count_spanning([(0, 1), (1, 2), (2, 3), (3, 0)], list(range(4))))
```

```text
16 8 4
```

Цикл из 4 вершин: убрать любое из 4 рёбер — 4 дерева.
</details>
