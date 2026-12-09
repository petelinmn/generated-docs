---
title: "Теория графов: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 04-graph-theory
part: 1
tags: [euler-path, hamiltonian-cycle, bipartite-graph, graph-coloring, spanning-tree, cayley-formula, planar-graph, euler-formula]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Теория графов: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Примеры запускались на Python 3.15. Функции `bfs`, `defaultdict`, `deque` — из [базового уровня](basics.ru.md).

## Эйлеровы пути

**Эйлеров путь** проходит по каждому ребру ровно один раз. Задача о кёнигсбергских мостах — отсюда. Критерий Эйлера для связного (по рёбрам) графа:

- эйлеров **цикл** есть тогда и только тогда, когда все степени чётные;
- эйлеров **путь** (не цикл) есть тогда и только тогда, когда нечётных вершин ровно две — путь идёт от одной к другой.

```python
def euler_status(vs, es):
    a = defaultdict(set)
    for u, v in es:
        a[u].add(v)
        a[v].add(u)
    for v in vs:
        a[v]
    nz = [v for v in vs if a[v]]
    if len(bfs(a, nz[0])) != len(nz):
        return "not connected"
    odd = [v for v in vs if len(a[v]) % 2]
    return {0: "circuit", 2: "path"}.get(len(odd), "none")

print(euler_status({1, 2, 3, 4}, [(1, 2), (2, 3), (3, 4), (4, 1)]))
print(euler_status({1, 2, 3, 4}, [(1, 2), (2, 3), (3, 4), (4, 1), (1, 3)]))
```

```text
circuit
path
```

Квадрат — цикл (все степени 2). Добавили диагональ `1–3`: у вершин 1 и 3 степень 3, нечётных две — остался путь. Кёнигсберг (4 части суши, 7 мостов) — мультиграф со степенями:

```python
from collections import Counter
kb = [('A','B'),('A','B'),('A','C'),('A','C'),('A','D'),('B','D'),('C','D')]
c = Counter()
for u, v in kb:
    c[u] += 1
    c[v] += 1
print(dict(sorted(c.items())))
```

```text
{'A': 5, 'B': 3, 'C': 3, 'D': 3}
```

Четыре нечётные вершины — ни пути, ни цикла. Сам обход строит алгоритм Хирхольцера за `O(E)`.

```python
def hierholzer(edges):
    a = defaultdict(list)
    for u, v in edges:
        a[u].append(v)
        a[v].append(u)
    st = [next(iter(a))]
    out = []
    while st:
        u = st[-1]
        if a[u]:
            v = a[u].pop()
            a[v].remove(u)
            st.append(v)
        else:
            out.append(st.pop())
    return out[::-1]

print(hierholzer([(1, 2), (2, 3), (3, 1), (3, 4), (4, 5), (5, 3)]))
```

```text
[1, 3, 5, 4, 3, 2, 1]
```

## Гамильтоновы циклы

**Гамильтонов цикл** проходит по каждой **вершине** ровно один раз. Звучит похоже на эйлеров, но задача принципиально труднее: простого критерия нет, проверка — NP-полная задача. Остаётся перебор перестановок: `(n − 1)!` вариантов.

```python
import itertools

def ham_cycle(a):
    vs = sorted(a)
    s = vs[0]
    for p in itertools.permutations(vs[1:]):
        path = (s,) + p
        if all(path[(i + 1) % len(path)] in a[path[i]] for i in range(len(path))):
            return path

cube = {i: {i ^ (1 << b) for b in range(3)} for i in range(8)}
print(ham_cycle(cube))
print(ham_cycle({0: {1}, 1: {0, 2}, 2: {1}}))
```

```text
(0, 1, 3, 2, 6, 7, 5, 4)
None
```

В кубе (вершины — 3-битные числа, рёбра — отличие в одном бите) цикл есть — это код Грея. В пути `0–1–2` цикла нет. Достаточные условия (теорема Дирака: при `n ≥ 3` и `deg(v) ≥ n/2` для всех вершин цикл есть) помогают только отчасти.

## Двудольные графы

Граф **двудольный**, если вершины делятся на две доли так, что все рёбра идут между долями. Критерий: **нет циклов нечётной длины**. Проверка — раскраска в два цвета обходом.

```python
def two_color(adj):
    col = {}
    for s in sorted(adj):
        if s in col:
            continue
        col[s] = 0
        q = deque([s])
        while q:
            u = q.popleft()
            for w in adj[u]:
                if w not in col:
                    col[w] = 1 - col[u]
                    q.append(w)
                elif col[w] == col[u]:
                    return None
    return col

cyc = lambda n: {i: {(i - 1) % n, (i + 1) % n} for i in range(n)}
print(two_color(cyc(4)), two_color(cyc(5)))
```

```text
{0: 0, 1: 1, 3: 1, 2: 0} None
```

Четырёхугольник двудольный, пятиугольник — нет. Двудольные графы моделируют назначения «работники — задачи»; сопоставление ищут [алгоритмами паросочетаний](../../../algorithms/modules/16-flows-and-matching/overview.ru.md).

## Раскраска вершин

**Правильная раскраска** красит смежные вершины в разные цвета. Минимум цветов — **хроматическое число** `χ(G)`. Жадный алгоритм берёт вершины по порядку и ставит наименьший свободный цвет; результат зависит от порядка.

```python
def greedy(adj, order):
    col = {}
    for v in order:
        used = {col[w] for w in adj[v] if w in col}
        col[v] = next(c for c in itertools.count() if c not in used)
    return col

A = ['a1', 'a2', 'a3']
B = ['b1', 'b2', 'b3']
g = defaultdict(set)
for i in range(3):
    for j in range(3):
        if i != j:
            g[A[i]].add(B[j])
            g[B[j]].add(A[i])
good = greedy(g, A + B)
bad = greedy(g, ['a1', 'b1', 'a2', 'b2', 'a3', 'b3'])
print(max(good.values()) + 1, max(bad.values()) + 1)
```

```text
2 3
```

Граф двудольный (хватает 2 цветов), но «плохой» порядок даёт 3. Верхняя граница жадного — `Δ + 1`, где `Δ` — максимальная степень. Точное `χ` ищется перебором:

```python
def chromatic(adj):
    vs = sorted(adj)
    for k in range(1, len(vs) + 1):
        for assign in itertools.product(range(k), repeat=len(vs)):
            col = dict(zip(vs, assign))
            if all(col[u] != col[v] for u in vs for v in adj[u]):
                return k

K = lambda n: {i: set(range(n)) - {i} for i in range(n)}
print(chromatic(K(4)), chromatic(cyc(5)), chromatic(cyc(6)))
```

```text
4 3 2
```

Полный граф `Kₙ` требует `n` цветов, нечётный цикл — 3, чётный — 2. Приложения: расписания (вершины — занятия, рёбра — конфликты), распределение регистров в компиляторе.

## Остовные деревья и формула Кэли

**Остовное дерево** — поддерево, содержащее все вершины. Число помеченных деревьев на `n` вершинах равно `n^(n−2)` (формула Кэли):

```python
def count_trees(n):
    all_e = list(itertools.combinations(range(n), 2))
    cnt = 0
    for es in itertools.combinations(all_e, n - 1):
        a = defaultdict(set)
        for u, v in es:
            a[u].add(v)
            a[v].add(u)
        if len(a) == n and len(bfs(a, 0)) == n:
            cnt += 1
    return cnt

print([count_trees(n) for n in (2, 3, 4, 5)], [n ** (n - 2) for n in (2, 3, 4, 5)])
```

```text
[1, 3, 16, 125] [1, 3, 16, 125]
```

Минимальное остовное дерево во взвешенном графе находят алгоритмами Прима и Краскала — см. [алгоритмы](../../../algorithms/modules/09-shortest-paths-and-mst/overview.ru.md).

## Планарные графы

Граф **планарен**, если его можно нарисовать на плоскости без пересечений рёбер. Для связного планарного графа верна **формула Эйлера**: `V − E + F = 2`, где `F` — число граней (включая внешнюю). Для куба `8 − 12 + 6 = 2`.

Из неё следует оценка для простого планарного графа при `V ≥ 3`: `E ≤ 3V − 6`, а для двудольного — `E ≤ 2V − 4`. Поэтому:

```python
print(10 > 3 * 5 - 6, 9 > 2 * 6 - 4)
```

```text
True True
```

`K₅` (5 вершин, 10 рёбер, предел 9) и `K₃,₃` (6 вершин, 9 рёбер, предел 8) непланарны. Теорема Куратовского: граф планарен, если и только если он не содержит подразбиения `K₅` или `K₃,₃`. Теорема о четырёх красках: любой планарный граф раскрашивается в 4 цвета.

## Частые ошибки

- ❌ Путать эйлеров путь (рёбра) и гамильтонов (вершины) → ✅ первый проверяется степенями за линейное время, второй — NP-полный.
- ❌ Проверять критерий Эйлера без связности → ✅ изолированные вершины допустимы, но все рёбра должны лежать в одной компоненте.
- ❌ Жадную раскраску считать оптимальной → ✅ порядок вершин решает; результат не меньше `χ`, но не обязательно равен ему.
- ❌ Применять `E ≤ 3V − 6` как достаточное условие планарности → ✅ оно только необходимое.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [Алгоритмы: графы](../../../algorithms/modules/08-graphs/overview.ru.md), [кратчайшие пути и MST](../../../algorithms/modules/09-shortest-paths-and-mst/overview.ru.md), [потоки и паросочетания](../../../algorithms/modules/16-flows-and-matching/overview.ru.md), [поиск с возвратом](../../../algorithms/modules/12-backtracking/overview.ru.md) (перебор гамильтоновых циклов).

## Источники

- [MIT 6.042J: Mathematics for Computer Science](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Wikipedia: Eulerian path](https://en.wikipedia.org/wiki/Eulerian_path), [Hamiltonian path](https://en.wikipedia.org/wiki/Hamiltonian_path), [Planar graph](https://en.wikipedia.org/wiki/Planar_graph), [Cayley's formula](https://en.wikipedia.org/wiki/Cayley%27s_formula), [Kuratowski's theorem](https://en.wikipedia.org/wiki/Kuratowski%27s_theorem)
- [Python: `itertools`](https://docs.python.org/3/library/itertools.html)
