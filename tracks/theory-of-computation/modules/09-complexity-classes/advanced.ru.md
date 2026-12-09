---
title: "Классы сложности: продвинутый уровень"
lang: ru
track: theory-of-computation
kind: module
doc: advanced
slug: 09-complexity-classes
part: 3
tags: [polynomial-reduction, np-complete, sat, cook-levin, independent-set, vertex-cover, clique, pseudo-polynomial]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Классы сложности: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [теория графов](../04-graph-theory/advanced.ru.md) · **Время:** ~4 ч

Примеры запускались на Python 3.15.

## Полиномиальное сведение

**Сведение** `A ≤ₚ B`: алгоритм, работающий за полиномиальное время, который превращает любой вход `x` задачи `A` во вход `f(x)` задачи `B` так, что `x` — «да» ⇔ `f(x)` — «да». Следствия:

- если `B` решается быстро, то и `A` (сведи и реши) — значит, `B` **не проще** `A`;
- если `A` трудна, то трудна и `B`.

В [модуле о вычислимости](../08-turing-machines/advanced.ru.md#редукции) сведения переносили неразрешимость; здесь они переносят **трудность** (полиномиальное время).

## NP-трудность и NP-полнота

- Задача **NP-трудна**, если к ней сводится любая задача из NP (она не проще всех NP-задач).
- Задача **NP-полна**, если она NP-трудна **и** лежит в NP.

Если хотя бы одну NP-полную задачу решить за полиномиальное время, то `P = NP`. Если же доказать, что для какой-то NP-полной задачи быстрого алгоритма нет, получится `P ≠ NP`.

## Теорема Кука — Левина

**SAT** — выполнима ли булева формула, то есть существует ли набор значений переменных, делающий её истинной. Теорема Кука — Левина (1971–1973): SAT NP-полна. Идея доказательства: вычисление недетерминированной МТ за полиномиальное время записывается как таблица (конфигурации на каждом шаге), а правила машины — как булева формула полиномиального размера, выполнимая ровно тогда, когда машина принимает вход. Дальше NP-полноту доказывают цепочкой сведений: достаточно свести **одну уже известную** NP-полную задачу к новой.

**3-SAT** — SAT, где каждая дизъюнкция содержит ровно три литерала; она тоже NP-полна. Её 2-вариант (по два литерала) лежит в P.

## Цепочка: 3-SAT → независимое множество → клика

**Независимое множество** — набор вершин без рёбер между ними; **клика** — набор попарно смежных вершин; **вершинное покрытие** — набор вершин, касающийся каждого ребра. Три задачи тесно связаны:

- множество `S` независимо ⇔ его дополнение `V \ S` — вершинное покрытие, поэтому `α(G) + τ(G) = n` (размер наибольшего независимого множества плюс размер наименьшего покрытия);
- независимое множество в `G` — это клика в дополнении `Ḡ`.

Проверим на циклах (дополнение — граф, где рёбра там, где в `G` их нет):

```python
import itertools

def cycle(n):
    return {frozenset({i, (i + 1) % n}) for i in range(n)}

def max_indep(n, edges):
    best = 0
    for mask in range(1 << n):
        S = [i for i in range(n) if mask >> i & 1]
        if all(frozenset({a, b}) not in edges for a, b in itertools.combinations(S, 2)):
            best = max(best, len(S))
    return best

def min_vc(n, edges):
    for k in range(n + 1):
        for C in itertools.combinations(range(n), k):
            if all(any(v in C for v in e) for e in edges):
                return k

def max_clique(n, edges):
    best = 0
    for mask in range(1 << n):
        S = [i for i in range(n) if mask >> i & 1]
        if all(frozenset({a, b}) in edges for a, b in itertools.combinations(S, 2)):
            best = max(best, len(S))
    return best

for n in (5, 6, 7):
    E = cycle(n)
    comp = {frozenset(p) for p in itertools.combinations(range(n), 2)} - E
    print(n, max_indep(n, E), min_vc(n, E), max_indep(n, E) + min_vc(n, E), max_clique(n, comp))
```

```text
5 2 3 5 2
6 3 3 6 3
7 3 4 7 3
```

Колонки: `n`, `α`, `τ`, `α + τ` (всегда `n`) и размер максимальной клики в дополнении (совпадает с `α`).

**Сведение 3-SAT → независимое множество.** Для формулы из `m` дизъюнкций строим граф: по вершине на каждый литерал каждой дизъюнкции, три вершины одной дизъюнкции соединены (треугольник), а литерал `x` соединён с литералом `¬x` в других дизъюнкциях. Формула выполнима ⇔ в графе есть независимое множество размера `m`: из каждого треугольника выбирают по одному литералу, и выбранные литералы не противоречат друг другу.

```python
import random

def brute_sat(clauses, nvars):
    for bits in itertools.product((False, True), repeat=nvars):
        if all(any((bits[abs(l) - 1] if l > 0 else not bits[abs(l) - 1]) for l in c) for c in clauses):
            return True
    return False

def sat_to_is(clauses):
    V = [(i, j) for i, c in enumerate(clauses) for j in range(len(c))]
    idx = {v: k for k, v in enumerate(V)}
    E = set()
    for i, c in enumerate(clauses):
        for a, b in itertools.combinations(range(len(c)), 2):
            E.add(frozenset({idx[(i, a)], idx[(i, b)]}))
    for (i, a), (j, b) in itertools.combinations(V, 2):
        if clauses[i][a] == -clauses[j][b]:
            E.add(frozenset({idx[(i, a)], idx[(j, b)]}))
    return len(V), E, len(clauses)

rng = random.Random(1)
agree = total = 0
for _ in range(60):
    nv = 3
    clauses = [tuple(rng.choice((-1, 1)) * rng.randint(1, nv) for _ in range(3)) for _ in range(rng.randint(2, 4))]
    n, E, m = sat_to_is(clauses)
    total += 1
    agree += brute_sat(clauses, nv) == (max_indep(n, E) >= m)
print(agree, total)
unsat = [(1, 1, 1), (-1, -1, -1)]
n, E, m = sat_to_is(unsat)
print(brute_sat(unsat, 1), max_indep(n, E), m)
```

```text
60 60
False 1 2
```

На 60 случайных формулах (фиксированное зерно генератора) выполнимость совпала с существованием независимого множества размера `m`. Невыполнимая формула `x ∧ ¬x` даёт максимум 1 < 2. Сведение строится за полиномиальное время, значит, «независимое множество» NP-трудно; а так как сертификат — само множество, она NP-полна. Далее по цепочке: клика, вершинное покрытие, гамильтонов цикл, раскраска, сумма подмножества и остальные из 21 задачи Карпа (1972).

## Лёгкая и трудная версии одной задачи

Малые изменения условия могут перевести задачу из P в NP-полные:

| Лёгкая (P) | Трудная (NP-полная) |
|---|---|
| 2-SAT | 3-SAT |
| 2-раскраска графа | 3-раскраска графа |
| эйлеров цикл | гамильтонов цикл |
| паросочетание в двудольном графе | трёхмерное паросочетание |
| кратчайший путь | самый длинный простой путь |

Сравним 2- и 3-раскраску на нечётном цикле из 7 вершин: для 2 цветов приходится перебрать все `2⁷ = 128` раскрасок и убедиться в отказе (алгоритм обхода в ширину ответил бы за `O(V + E)`), а 3-раскраска найдена на 276-й попытке перебора.

```python
def colorable(adj, k):
    vs = sorted(adj)
    count = 0
    for assign in itertools.product(range(k), repeat=len(vs)):
        count += 1
        col = dict(zip(vs, assign))
        if all(col[u] != col[v] for u in vs for v in adj[u]):
            return True, count
    return False, count

def cyc(n):
    return {i: {(i - 1) % n, (i + 1) % n} for i in range(n)}

print(colorable(cyc(7), 2), colorable(cyc(7), 3))
```

```text
(False, 128) (True, 276)
```

## Псевдополиномиальность

Сумму подмножества решает динамическое программирование за `O(n·T)`, где `T` — искомая сумма. Это **не полиномиальный** алгоритм: размер входа — число бит `T` (`log₂ T`), а время растёт как `T`, то есть экспоненциально по размеру записи.

```python
def subset_sum_table(nums, target):
    dp = [False] * (target + 1)
    dp[0] = True
    ops = 0
    for x in nums:
        for s in range(target, x - 1, -1):
            ops += 1
            if dp[s - x]:
                dp[s] = True
    return dp[target], ops

nums = [3, 34, 4, 12, 5, 2]
print(subset_sum_table(nums, 9))
print(subset_sum_table([x * 1000 for x in nums], 9000))
print(subset_sum_table([x * 1000000 for x in nums], 9_000_000)[1])
print((9).bit_length(), (9000).bit_length(), (9_000_000).bit_length())
```

```text
(True, 26)
(True, 22004)
22000004
4 14 24
```

Размер записи цели вырос с 4 до 24 бит (в 6 раз), а число операций — с 26 до 22 миллионов. Такие алгоритмы называют **псевдополиномиальными**; задачи, NP-полные даже при малых числах (3-SAT, гамильтонов цикл), называют NP-полными в сильном смысле.

## Частые ошибки

- ❌ Сводить «в обратную сторону» (новую задачу к известной трудной) → ✅ для доказательства трудности нужно свести **известную трудную** задачу **к новой**.
- ❌ Забывать проверить принадлежность NP → ✅ NP-полнота = NP-трудность + сертификат.
- ❌ Считать, что алгоритм ДП за `O(n·T)` — полиномиален → ✅ он псевдополиномиален.
- ❌ Применять NP-полноту к задачам оптимизации напрямую → ✅ она определена для задач распознавания; оптимизацию переводят в вопрос «существует ли решение не хуже `k`».

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [Теория графов: раскраска, гамильтоновы циклы](../04-graph-theory/advanced.ru.md), [алгоритмы: динамическое программирование](../../../algorithms/modules/11-dynamic-programming/overview.ru.md), [логика: выполнимость и DPLL](../01-logic-and-proofs/advanced.ru.md).

## Источники

- [Sipser, Introduction to the Theory of Computation, главы 7.3–7.5](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Karp's 21 NP-complete problems](https://en.wikipedia.org/wiki/Karp%27s_21_NP-complete_problems)
- [Wikipedia: Cook–Levin theorem](https://en.wikipedia.org/wiki/Cook%E2%80%93Levin_theorem), [Independent set](https://en.wikipedia.org/wiki/Independent_set_(graph_theory)), [Pseudo-polynomial time](https://en.wikipedia.org/wiki/Pseudo-polynomial_time)
