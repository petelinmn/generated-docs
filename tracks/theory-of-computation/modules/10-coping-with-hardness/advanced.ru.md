---
title: "Что делать с трудными задачами: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 10-coping-with-hardness
part: 3
tags: [fpt, parameterized-complexity, kernelization, fptas, ptas, local-search, sat-solver, dpll, 2-opt]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Что делать с трудными задачами: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [09 · Классы сложности](../09-complexity-classes/advanced.ru.md) · **Время:** ~4 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+). Блоки кода продолжают друг друга в пределах файла.

## Параметризованные алгоритмы

Размер входа `n` — не единственная мера трудности. Если у задачи есть **параметр** `k` (размер искомого решения, ширина графа), экспоненциальная часть иногда зависит только от `k`. Алгоритм **FPT** (fixed-parameter tractable) работает за `f(k) · nᶜ`: произвольная функция от `k`, умноженная на полином от `n` с константной степенью `c`.

Вершинное покрытие размера не более `k`: возьмём любое непокрытое ребро `(a, b)`. Хотя бы один его конец обязан быть в покрытии — переберём оба варианта и уменьшим `k`. Глубина дерева поиска — `k`, ветвление — 2, поэтому `O(2ᵏ · m)`.

```python
import itertools, math

def vc_fpt(edges, k, calls=None):
    if calls is not None:
        calls[0] += 1
    if not edges:
        return True
    if k == 0:
        return False
    a, b = edges[0]
    for v in (a, b):
        rest = [e for e in edges if v not in e]
        if vc_fpt(rest, k - 1, calls):
            return True
    return False

pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])
for k in (5, 6):
    c = [0]
    print(k, vc_fpt(pet, k, c), c[0])

path = [(i, i + 1) for i in range(2000)]
c = [0]
print(vc_fpt(path, 3, c), c[0])
```

```text
5 False 63
6 True 33
False 15
```

Для графа Петерсена покрытие из 5 вершин не существует, из 6 — существует. На пути из 2000 рёбер вопрос «хватит ли 3 вершин» решается за 15 вызовов: время не зависит от `n` экспоненциально. Это принципиально лучше перебора `C(n, k)` подмножеств, где `k` стоит в **показателе степени** при `n`.

### Ядро (kernelization)

**Ядро** — преобразование за полиномиальное время, которое сжимает вход до размера, зависящего только от `k`, не меняя ответа. Для вершинного покрытия (правило Басса): вершина степени больше `k` обязана быть в покрытии (иначе пришлось бы взять все её соседей), а если после этого рёбер осталось больше `k²`, ответ «нет» (каждая вершина покрывает не более `k` рёбер).

```python
def buss(edges, k):
    edges = list(edges)
    forced = set()
    changed = True
    while changed:
        changed = False
        deg = {}
        for a, b in edges:
            deg[a] = deg.get(a, 0) + 1
            deg[b] = deg.get(b, 0) + 1
        for v, dv in deg.items():
            if dv > k - len(forced):
                forced.add(v)
                edges = [e for e in edges if v not in e]
                changed = True
                break
    if len(forced) > k or len(edges) > (k - len(forced)) ** 2:
        return None          # no cover of size <= k exists
    return forced, edges

star_plus = [(0, i) for i in range(1, 50)] + [(100, 101), (101, 102)]
print(buss(star_plus, 3))
print(buss([(i, i + 1) for i in range(0, 40, 2)], 3))
```

```text
({0}, [(100, 101), (101, 102)])
None
```

Звезда из 49 рёбер сжалась до одной принудительной вершины `0` и двух оставшихся рёбер. Во втором примере 20 непересекающихся рёбер не уложатся в `k = 3` (нужно хотя бы по вершине на ребро): рёбер больше `k² = 9`, ответ «нет» получен без перебора.

Важно: **не каждый** параметр делает задачу FPT. Для клики с параметром `k` неизвестен FPT-алгоритм: она считается `W[1]`-трудной (см. [экспертный уровень](expert.ru.md)).

## Схемы аппроксимации

Коэффициент аппроксимации не обязан быть константой, привязанной к задаче:

| Схема | Что гарантирует | Время |
|---|---|---|
| **PTAS** | для каждого фиксированного `ε > 0` решение не хуже `(1 + ε)·OPT` (минимизация) | полином от `n`, но степень может зависеть от `ε` |
| **FPTAS** | то же | полином от `n` **и** `1/ε` |

FPTAS — самое сильное, что возможно для NP-трудной задачи (кроме «сильно NP-трудных», для которых его нет, если `P ≠ NP`). Классический пример — рюкзак: предметы `(вес, ценность)`, нужно набрать максимум ценности в рюкзак вместимости `cap`. Точный алгоритм `O(n·cap)` [псевдополиномиален](../09-complexity-classes/advanced.ru.md#псевдополиномиальность). Идея FPTAS — **округлить ценности** и решить задачу по сумме (округлённой) ценностей.

Сначала обычная жадность: сортировка по удельной ценности может провалиться.

```python
def exact_knap(items, cap):
    dp = [0] * (cap + 1)
    for w, v in items:
        for c in range(cap, w - 1, -1):
            dp[c] = max(dp[c], dp[c - w] + v)
    return dp[cap]

def naive(items, cap):
    tot = wt = 0
    for w, v in sorted(items, key=lambda it: it[1] / it[0], reverse=True):
        if wt + w <= cap:
            wt += w
            tot += v
    return tot

def greedy_knap(items, cap):
    best_single = max((v for w, v in items if w <= cap), default=0)
    return max(naive(items, cap), best_single)   # the fix gives ratio 2

bad = [(1, 2), (100, 100)]
print(exact_knap(bad, 100), naive(bad, 100), greedy_knap(bad, 100))
```

```text
100 2 100
```

Наивная жадность взяла предмет с лучшим отношением (1, 2) и уже не поместила второй: 2 против 100 — ошибка в 50 раз. Добавление «лучшего одиночного предмета» делает жадность 2-приближением.

Теперь FPTAS: ценности делим на `K = ε·vmax/n` и округляем вниз; динамика хранит минимальный вес для каждой округлённой суммы.

```python
def fptas_knap(items, cap, eps):
    items = [(w, v) for w, v in items if w <= cap]
    n = len(items)
    vmax = max(v for w, v in items)
    K = eps * vmax / n
    scaled = [(w, int(v // K)) for w, v in items]
    V = sum(s for _, s in scaled)
    INF = float("inf")
    dp = [0] + [INF] * V          # dp[s] = min weight reaching scaled value s
    pick = [[] for _ in range(V + 1)]
    for i, (w, s) in enumerate(scaled):
        for t in range(V, s - 1, -1):
            if dp[t - s] + w < dp[t]:
                dp[t] = dp[t - s] + w
                pick[t] = pick[t - s] + [i]
    t = max(t for t in range(V + 1) if dp[t] <= cap)
    return sum(items[i][1] for i in pick[t])

items = [(23, 505), (26, 352), (20, 458), (18, 220), (32, 354),
         (27, 414), (29, 498), (26, 545), (30, 473), (27, 543)]
cap = 67
ex = exact_knap(items, cap)
for eps in (0.5, 0.1, 0.01):
    f = fptas_knap(items, cap, eps)
    print(eps, ex, f, f >= (1 - eps) * ex)
print(greedy_knap(items, cap))
```

```text
0.5 1270 1270 True
0.1 1270 1270 True
0.01 1270 1270 True
1183
```

На этом входе FPTAS находит оптимум даже при `ε = 0,5` (гарантия — не хуже 635). Обычная жадность даёт 1183, то есть 93 % оптимума. Ошибка округления на каждом предмете меньше `K`, всего меньше `n·K = ε·vmax ≤ ε·OPT`, откуда и гарантия `(1 − ε)·OPT`. Время — `O(n³/ε)`: полином по `n` и `1/ε`.

## Метрическая задача коммивояжёра

Если расстояния удовлетворяют **неравенству треугольника** (`d(a, c) ≤ d(a, b) + d(b, c)`, как для евклидовых точек), есть простое 2-приближение: построить минимальное остовное дерево ([алгоритмы на графах](../../../algorithms/modules/09-shortest-paths-and-mst/overview.ru.md)) и обойти его в прямом порядке (preorder), пропуская повторные вершины.

Почему `≤ 2·OPT`: вес остова не больше длины оптимального маршрута (убери из тура одно ребро — получится остов), обход остова обходит каждое ребро дважды, а «спрямления» не удлиняют путь по неравенству треугольника.

```python
pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
d = lambda a, b: math.dist(pts[a], pts[b])

def length(t):
    return sum(d(t[i], t[(i + 1) % len(t)]) for i in range(len(t)))

def mst_tour():
    n = len(pts)
    in_t, adj = {0}, {i: [] for i in range(n)}
    while len(in_t) < n:
        a, b = min(((a, b) for a in in_t for b in range(n) if b not in in_t),
                   key=lambda e: d(*e))
        adj[a].append(b)
        in_t.add(b)
    tour = []
    def dfs(u):
        tour.append(u)
        for v in adj[u]:
            dfs(v)
    dfs(0)
    return tour

best = min(((0,) + p for p in itertools.permutations(range(1, len(pts)))), key=length)
m = mst_tour()
print(round(length(best), 2), round(length(m), 2), round(length(m) / length(best), 3),
      length(m) <= 2 * length(best))
```

```text
34.11 38.71 1.135 True
```

Алгоритм Кристофидеса улучшает коэффициент до 1,5 (десятилетиями это был лучший известный результат; в 2020 году его удалось улучшить лишь на ничтожную долю); для **общей** (неметрической) задачи любое приближение с постоянным коэффициентом невозможно, если `P ≠ NP` ([экспертный уровень](expert.ru.md)).

### Локальный поиск: 2-opt

**Локальный поиск** начинает с любого решения и пока может, заменяет его соседним лучшим. В задаче коммивояжёра соседство «2-opt»: выбрать два ребра тура, удалить и переподключить, развернув кусок маршрута между ними.

```python
def two_opt(t):
    t = t[:]
    improved = True
    while improved:
        improved = False
        for i in range(1, len(t) - 1):
            for j in range(i + 1, len(t)):
                new = t[:i] + t[i:j + 1][::-1] + t[j + 1:]
                if length(new) < length(t) - 1e-9:
                    t, improved = new, True
    return t

o = two_opt(m)
print(round(length(m), 2), "->", round(length(o), 2), round(length(best), 2))
```

```text
38.71 -> 34.11 34.11
```

Начав с 2-приближения (38,71), 2-opt дошёл до оптимума 34,11. Но это **локальный** оптимум: у метода нет гарантии. Практика: запускать с разных стартов и принимать иногда ухудшающие шаги (имитация отжига).

## SAT-решатели

SAT [NP-полна](../09-complexity-classes/advanced.ru.md#теорема-кука-левина), но современные решатели справляются с формулами в миллионы переменных. Основа — алгоритм DPLL: поиск с возвратом плюс **распространение единичных дизъюнктов** (если в дизъюнкте остался один литерал, он обязан быть истинным).

```python
def dpll(clauses, assign=None, stats=None):
    assign = dict(assign or {})
    if stats is not None:
        stats[0] += 1
    while True:                       # unit propagation
        unit, new = None, []
        for c in clauses:
            if any(assign.get(abs(l)) == (l > 0) for l in c):
                continue              # clause already satisfied
            rest = [l for l in c if abs(l) not in assign]
            if not rest:
                return None           # conflict: clause is falsified
            if len(rest) == 1:
                unit = rest[0]
            new.append(rest)
        clauses = new
        if unit is None:
            break
        assign[abs(unit)] = unit > 0
    if not clauses:
        return assign
    v = abs(clauses[0][0])
    for val in (True, False):         # branch on a variable
        r = dpll(clauses, {**assign, v: val}, stats)
        if r is not None:
            return r
    return None

print(dpll([[1, 2, 3], [-1, -2, 3], [1, -2, -3]]))
print(dpll([[1], [-1, 2], [-2]]))
```

```text
{1: True, 2: True, 3: True}
None
```

Литералы — целые числа: `-2` означает `¬x₂`. Первая формула выполнима; вторая — нет: из `x₁` и `x₁ → x₂` следует `x₂`, но есть `¬x₂`. Современные решатели (CDCL) добавляют **обучение на конфликтах** (из конфликта выводится новый дизъюнкт, запрещающий повторять ошибку), эвристики выбора переменных и перезапуски — подробности в [экспертном уровне](expert.ru.md).

Но у DPLL есть непробиваемые экземпляры. **Принцип Дирихле**: `n + 1` голубей нельзя рассадить по `n` клеткам по одному в клетку. Формула неудовлетворима, но простому поиску приходится перебирать почти всё:

```python
def php(n):
    var = lambda p, h: p * n + h + 1
    cl = [[var(p, h) for h in range(n)] for p in range(n + 1)]
    for h in range(n):
        for p1, p2 in itertools.combinations(range(n + 1), 2):
            cl.append([-var(p1, h), -var(p2, h)])
    return cl

for n in range(2, 8):
    s = [0]
    r = dpll(php(n), None, s)
    print(n, r is None, s[0])
```

```text
2 True 3
3 True 11
4 True 47
5 True 239
6 True 1439
7 True 10079
```

Число узлов растёт примерно как факториал. Принцип Дирихле — известный пример: для таких формул у «резолюционных» решателей доказательство неудовлетворимости обязано быть экспоненциальным (Haken, 1985).

## Выбор стратегии

| Ситуация | Инструмент |
|---|---|
| Малый параметр `k`, большой `n` | FPT, ядро |
| Нужна гарантия, есть неравенство треугольника | приближённый алгоритм (Кристофидес) |
| Нужно сколь угодно точное решение числовой задачи | FPTAS (рюкзак) |
| Задача сводится к SAT или целочисленному программированию | готовый решатель (CDCL SAT, MILP) |
| Просто хороший ответ быстро | локальный поиск, имитация отжига, генетические алгоритмы |

## Частые ошибки

- Применять метрическое 2-приближение к данным без неравенства треугольника (например, времени в пути с односторонними улицами): гарантия пропадает.
- Путать `f(k)·nᶜ` и `n^f(k)`: во втором случае (класс XP) параметр стоит в показателе степени, это не FPT.
- Считать FPTAS возможным для любой задачи: у сильно NP-трудных (например, TSP) его нет, если `P ≠ NP`.
- Писать свой SAT-решатель вместо готового: промышленные решатели (CaDiCaL, Kissat, MiniSat) на порядки быстрее наивного DPLL.

## Связанные материалы

- Пререквизиты: [базовая теория](basics.ru.md), [09 · Классы сложности: продвинутый уровень](../09-complexity-classes/advanced.ru.md).
- Следующие шаги: [экспертный уровень](expert.ru.md).
- Аналоги: [поиск с возвратом](../../../algorithms/modules/12-backtracking/overview.ru.md), [динамическое программирование](../../../algorithms/modules/11-dynamic-programming/overview.ru.md), [остовные деревья](../../../algorithms/modules/09-shortest-paths-and-mst/overview.ru.md).

## Источники

- [Cygan et al., Parameterized Algorithms](https://www.mimuw.edu.pl/~malcin/book/parameterized-algorithms.pdf)
- [Williamson, Shmoys: The Design of Approximation Algorithms](https://www.designofapproxalgs.com/)
- [Wikipedia: Parameterized complexity](https://en.wikipedia.org/wiki/Parameterized_complexity), [Kernelization](https://en.wikipedia.org/wiki/Kernelization), [Polynomial-time approximation scheme](https://en.wikipedia.org/wiki/Polynomial-time_approximation_scheme), [Knapsack problem](https://en.wikipedia.org/wiki/Knapsack_problem), [2-opt](https://en.wikipedia.org/wiki/2-opt), [DPLL algorithm](https://en.wikipedia.org/wiki/DPLL_algorithm), [Boolean satisfiability problem: algorithms](https://en.wikipedia.org/wiki/Boolean_satisfiability_problem#Algorithms_for_solving_SAT)
- [Haken, The intractability of resolution (1985)](https://doi.org/10.1016/0304-3975(85)90144-6)
