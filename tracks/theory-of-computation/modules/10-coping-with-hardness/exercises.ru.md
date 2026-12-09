---
title: "Упражнения: что делать с трудными задачами"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 10-coping-with-hardness
part: 3
tags: [approximation-algorithm, vertex-cover, tsp, fpt, knapsack, dpll]
status: draft
updated: 2026-12-09
---

# Упражнения: что делать с трудными задачами

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
import itertools
import math
import random
```

## 1. Вершинное покрытие пути

Для пути из 6 вершин `(0,1),(1,2),…,(4,5)` найдите размер покрытия, которое строит 2-приближение, и оптимальный размер.

<details><summary>Подсказка</summary>

Алгоритм берёт оба конца каждого ещё не покрытого ребра. См. [вершинное покрытие](basics.ru.md#вершинное-покрытие-коэффициент-2).
</details>

<details><summary>Решение</summary>

```python
def approx_vc(edges):
    cover = set()
    for a, b in edges:
        if a not in cover and b not in cover:
            cover |= {a, b}
    return cover

def exact_vc(n, edges):
    for k in range(n + 1):
        for c in itertools.combinations(range(n), k):
            s = set(c)
            if all(a in s or b in s for a, b in edges):
                return k

path6 = [(i, i + 1) for i in range(5)]
print(len(approx_vc(path6)), exact_vc(6, path6))
```

```text
6 3
```

Ровно вдвое: оценка 2 достигается.
</details>

## 2. Ближайший сосед с разных стартов

Запустите «ближайшего соседа» из каждого города на 8 точках и сравните лучший результат с оптимумом 34,11.

<details><summary>Подсказка</summary>

Эвристика зависит от стартового города; запустите её 8 раз. См. [эвристики](basics.ru.md#эвристики).
</details>

<details><summary>Решение</summary>

```python
pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
d = lambda a, b: math.dist(pts[a], pts[b])

def length(t):
    return sum(d(t[i], t[(i + 1) % len(t)]) for i in range(len(t)))

def nn(start):
    t, left = [start], set(range(len(pts))) - {start}
    while left:
        nxt = min(left, key=lambda j: d(t[-1], j))
        t.append(nxt)
        left.remove(nxt)
    return t

res = [round(length(nn(s)), 2) for s in range(len(pts))]
print(res, min(res))
```

```text
[39.77, 39.77, 35.47, 38.13, 36.35, 40.55, 43.89, 34.24] 34.24
```

Лучший старт (город 7) дал 34,24 — почти оптимум, худший (город 6) — 43,89. Повторные запуски из разных точек — простой способ улучшить эвристику.
</details>

## 3. Само покрытие, а не только его размер

Модифицируйте дерево поиска FPT так, чтобы оно возвращало покрытие размера не более `k` (или `None`). Проверьте на графе Петерсена при `k = 6` и `k = 5`.

<details><summary>Подсказка</summary>

Возвращайте множество вершин; на каждом шаге добавляйте выбранную вершину к результату рекурсивного вызова. См. [параметризованные алгоритмы](advanced.ru.md#параметризованные-алгоритмы).
</details>

<details><summary>Решение</summary>

```python
def vc_cover(edges, k):
    if not edges:
        return set()
    if k == 0:
        return None
    a, b = edges[0]
    for v in (a, b):
        r = vc_cover([e for e in edges if v not in e], k - 1)
        if r is not None:
            return r | {v}
    return None

pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
c = vc_cover(pet, 6)
print(len(c), all(a in c or b in c for a, b in pet), vc_cover(pet, 5))
```

```text
6 True None
```

Для `k = 6` найдено покрытие из 6 вершин, проверка прошла; для `k = 5` покрытия нет.
</details>

## 4. Проверка гарантии рюкзака

Проверьте на 1000 случайных входов (`random.Random(1)`), что жадный алгоритм «по удельной ценности + лучший одиночный предмет» не хуже `OPT / 2`, и сравните с наивной жадностью без одиночного предмета.

<details><summary>Подсказка</summary>

Для каждого входа посчитайте точный оптимум динамикой и отношение `OPT / ответ`; берите максимум. См. [схемы аппроксимации](advanced.ru.md#схемы-аппроксимации).
</details>

<details><summary>Решение</summary>

```python
def exact_knap(items, cap):
    dp = [0] * (cap + 1)
    for w, v in items:
        for x in range(cap, w - 1, -1):
            dp[x] = max(dp[x], dp[x - w] + v)
    return dp[cap]

def naive(items, cap):
    tot = wt = 0
    for w, v in sorted(items, key=lambda it: it[1] / it[0], reverse=True):
        if wt + w <= cap:
            wt += w
            tot += v
    return tot

def greedy_knap(items, cap):
    return max(naive(items, cap), max((v for w, v in items if w <= cap), default=0))

rng = random.Random(1)
worst = worst_naive = 1.0
for _ in range(1000):
    items = [(rng.randint(1, 30), rng.randint(1, 50)) for _ in range(rng.randint(2, 8))]
    cap = rng.randint(10, 60)
    ex = exact_knap(items, cap)
    if ex:
        worst = max(worst, ex / greedy_knap(items, cap))
        worst_naive = max(worst_naive, ex / max(naive(items, cap), 1))
print(worst <= 2, round(worst, 3), round(worst_naive, 3))
```

```text
True 1.765 2.438
```

С одиночным предметом худшее отношение 1,765 (< 2, как и гарантировано), наивная жадность дала 2,438: гарантии у неё нет.
</details>

## 5. Что даёт распространение единичных дизъюнктов

Добавьте в `dpll` флаг `up`, отключающий распространение единичных дизъюнктов, и сравните число узлов для `php(3..5)` и цепочки `x₁, x₁→x₂, …, x₂₉→x₃₀, ¬x₃₀`.

<details><summary>Подсказка</summary>

В цикле распространения запоминайте единичный дизъюнкт только при `up = True`. Определение `php` — из [продвинутого уровня](advanced.ru.md#sat-решатели).
</details>

<details><summary>Решение</summary>

```python
def dpll(clauses, assign=None, stats=None, up=True):
    assign = dict(assign or {})
    if stats is not None:
        stats[0] += 1
    while True:
        unit, new = None, []
        for c in clauses:
            if any(assign.get(abs(l)) == (l > 0) for l in c):
                continue
            rest = [l for l in c if abs(l) not in assign]
            if not rest:
                return None
            if len(rest) == 1 and up:
                unit = rest[0]
            new.append(rest)
        clauses = new
        if unit is None:
            break
        assign[abs(unit)] = unit > 0
    if not clauses:
        return assign
    v = abs(clauses[0][0])
    for val in (True, False):
        r = dpll(clauses, {**assign, v: val}, stats, up)
        if r is not None:
            return r
    return None

def php(n):
    var = lambda p, h: p * n + h + 1
    cl = [[var(p, h) for h in range(n)] for p in range(n + 1)]
    for h in range(n):
        for p1, p2 in itertools.combinations(range(n + 1), 2):
            cl.append([-var(p1, h), -var(p2, h)])
    return cl

for n in (3, 4, 5):
    a, b = [0], [0]
    dpll(php(n), None, a, True)
    dpll(php(n), None, b, False)
    print(n, a[0], b[0])

chain = [[1]] + [[-i, i + 1] for i in range(1, 30)] + [[-30]]
a, b = [0], [0]
dpll(chain, None, a, True)
dpll(chain, None, b, False)
print(a[0], b[0])
```

```text
3 11 97
4 47 521
5 239 3261
1 61
```

Без распространения число узлов на принципе Дирихле выше в 9–14 раз, а на цепочке импликаций решатель с распространением обходится одним узлом (всё выведено без ветвления), а без него — 61.
</details>
