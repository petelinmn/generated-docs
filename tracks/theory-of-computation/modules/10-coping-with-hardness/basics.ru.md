---
title: "Что делать с трудными задачами: основы"
lang: ru
track: theory-of-computation
kind: module
doc: basics
slug: 10-coping-with-hardness
part: 3
tags: [approximation-algorithm, heuristic, vertex-cover, set-cover, tsp, np-hard, greedy]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Что делать с трудными задачами: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Классы сложности](../09-complexity-classes/overview.ru.md), [жадные алгоритмы](../../../algorithms/modules/10-greedy/overview.ru.md) · **Время:** ~3 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+).

## Зачем это нужно

Доказательство NP-полноты — не конец работы, а начало выбора стратегии. Задачу всё равно нужно решать: расписание, маршруты, раскладка грузов не исчезают от того, что они NP-трудны. NP-трудность говорит лишь о том, что **быстрого точного алгоритма для всех входов**, скорее всего, нет. Но можно отказаться от одного из требований — быстроты, точности, универсальности или гарантий:

| Отказываемся от | Получаем | Пример |
|---|---|---|
| быстроты | точный алгоритм, пригодный для малых входов | перебор с отсечениями, динамическое программирование по подмножествам |
| точности | быстрый алгоритм с **гарантией** отклонения от оптимума | приближённый алгоритм: ответ не хуже чем в 2 раза |
| универсальности | быстрый и точный алгоритм для **подкласса** входов | 2-SAT вместо 3-SAT, деревья вместо произвольных графов |
| гарантий | быстрый алгоритм, который «обычно хорош» | эвристика: ближайший сосед, локальный поиск |

Эта карта — основа модуля: базовый уровень знакомит с приближёнными алгоритмами и эвристиками, [продвинутый](advanced.ru.md) — с параметризацией, схемами аппроксимации и SAT-решателями.

## Приближённые алгоритмы

Алгоритм **ρ-приближённый**, если для задачи минимизации он всегда возвращает решение не хуже `ρ · OPT`, где `OPT` — оптимум (для максимизации — не хуже `OPT / ρ`). Число `ρ` называется **коэффициентом аппроксимации** (approximation ratio). Это гарантия для **любого** входа, а не среднее.

### Вершинное покрытие: коэффициент 2

Вершинное покрытие — набор вершин, касающийся всех рёбер ([NP-полная задача](../09-complexity-classes/advanced.ru.md#цепочка-3-sat-независимое-множество-клика)). Простая идея: берём любое ребро, ещё не покрытое, и кладём в покрытие **оба** его конца.

```python
import itertools, math

# Petersen graph: 10 vertices, 15 edges
pet = ([(i, (i + 1) % 5) for i in range(5)]
       + [(i, i + 5) for i in range(5)]
       + [(5 + i, 5 + (i + 2) % 5) for i in range(5)])

def exact_vc(n, edges):
    for k in range(n + 1):
        for c in itertools.combinations(range(n), k):
            s = set(c)
            if all(a in s or b in s for a, b in edges):
                return k

def approx_vc(edges):
    cover = set()
    for a, b in edges:
        if a not in cover and b not in cover:
            cover |= {a, b}   # take both endpoints of an uncovered edge
    return cover

c = approx_vc(pet)
print(exact_vc(10, pet), len(c), sorted(c))
```

```text
6 10 [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
```

Оптимум — 6, алгоритм вернул 10 ≤ 2·6 = 12. Почему так всегда: выбранные рёбра не имеют общих вершин (это паросочетание), и любому покрытию нужна **хотя бы одна** вершина из каждого такого ребра, поэтому `OPT ≥ k`, где `k` — число выбранных рёбер, а наше покрытие содержит `2k` вершин. Значит, `2k ≤ 2·OPT`.

Улучшить коэффициент 2 до `2 − ε` не удаётся: это (при гипотезе уникальных игр) невозможно, см. [экспертный уровень](expert.ru.md).

### Покрытие множества: жадность и логарифм

Задача: выбрать наименьшее число множеств, чьё объединение содержит всё «универсум». Жадная стратегия — каждый раз брать множество, покрывающее больше всего ещё не покрытых элементов.

```python
def greedy_cover(universe, sets):
    left, chosen = set(universe), []
    while left:
        name = max(sets, key=lambda k: len(sets[k] & left))
        chosen.append(name)
        left -= sets[name]
    return chosen

def opt_cover(universe, sets):
    names = list(sets)
    for k in range(1, len(names) + 1):
        for c in itertools.combinations(names, k):
            if set().union(*(sets[x] for x in c)) >= universe:
                return list(c)

U = set(range(1, 29))
def cols(a, b):
    return set(range(1 + a, 1 + b)) | set(range(15 + a, 15 + b))

sets = {"R1": set(range(1, 15)), "R2": set(range(15, 29)),
        "X1": cols(0, 8), "X2": cols(8, 12), "X3": cols(12, 14)}
print(greedy_cover(U, sets), opt_cover(U, sets))
```

```text
['X1', 'X2', 'X3'] ['R1', 'R2']
```

Жадный алгоритм взял три «приманки» вместо двух строк. Для универсума размера `n` он гарантированно не хуже `H(n) ≈ ln n` от оптимума, и существенно улучшить эту оценку нельзя (при `P ≠ NP`): жадность здесь почти лучшее, что возможно.

## Эвристики

**Эвристика** — алгоритм без доказанной гарантии, который на практике обычно даёт хороший ответ. Типичный пример — задача коммивояжёра: построить кратчайший замкнутый маршрут через все города ([NP-трудна](../09-complexity-classes/expert.ru.md#справочник)). Эвристика «ближайший сосед»: из текущего города иди в ближайший непосещённый.

```python
pts = [(0, 0), (1, 5), (5, 2), (6, 6), (8, 3), (2, 8), (9, 9), (4, 4)]
d = lambda a, b: math.dist(pts[a], pts[b])

def length(t):
    return sum(d(t[i], t[(i + 1) % len(t)]) for i in range(len(t)))

def nn(start=0):
    t, left = [start], set(range(len(pts))) - {start}
    while left:
        nxt = min(left, key=lambda j: d(t[-1], j))
        t.append(nxt)
        left.remove(nxt)
    return t

best = min(((0,) + p for p in itertools.permutations(range(1, len(pts)))), key=length)
print(round(length(nn()), 2), round(length(best), 2), round(length(nn()) / length(best), 3))
```

```text
39.77 34.11 1.166
```

На 8 городах эвристика даёт маршрут на 16,6 % длиннее оптимума, зато работает за `O(n²)`, а перебор растёт как `(n − 1)!` ([подвох про число маршрутов](../09-complexity-classes/expert.ru.md#2-число-маршрутов-коммивояжёра)). Но **гарантий нет**: константы, ограничивающей ошибку, не существует, в худшем случае отношение длины к оптимуму растёт с числом городов (для метрического случая — как `log n`, Rosenkrantz, Stearns, Lewis, 1977).

| | Приближённый алгоритм | Эвристика |
|---|---|---|
| Гарантия на худший вход | есть (`ρ`) | нет |
| Доказательство | обязательно | не требуется |
| На практике | иногда хуже эвристик | часто лучше |

## Когда какая стратегия

- Вход мал (десятки элементов) — точный перебор с отсечением или динамическое программирование.
- Нужна гарантия качества — приближённый алгоритм.
- Нужен «просто хороший» ответ на большом входе — эвристика или локальный поиск ([продвинутый уровень](advanced.ru.md)).
- Входы имеют структуру — ищите **особый случай**, лежащий в P (дерево, малая ширина, малое `k`).

## Частые ошибки

- Считать, что приближённый алгоритм «примерно точен»: коэффициент 2 допускает ответ вдвое хуже оптимума.
- Выдавать эвристику за алгоритм с гарантией. Если гарантия не доказана, это эвристика.
- Решать приближённо то, что решается точно: сначала проверьте, не лежит ли ваш частный случай в P (кратчайший путь, паросочетание, поток).

## Что дальше

[Продвинутый уровень](advanced.ru.md): параметризованные алгоритмы, схемы аппроксимации (FPTAS), локальный поиск и SAT-решатели.

## Связанные материалы

- Пререквизиты: [09 · Классы сложности](../09-complexity-classes/overview.ru.md), [04 · Теория графов](../04-graph-theory/overview.ru.md).
- Аналоги в других треках: [жадные алгоритмы](../../../algorithms/modules/10-greedy/overview.ru.md), [поиск с возвратом](../../../algorithms/modules/12-backtracking/overview.ru.md), [динамическое программирование](../../../algorithms/modules/11-dynamic-programming/overview.ru.md).

## Источники

- [Williamson, Shmoys: The Design of Approximation Algorithms](https://www.designofapproxalgs.com/)
- [Wikipedia: Approximation algorithm](https://en.wikipedia.org/wiki/Approximation_algorithm), [Vertex cover](https://en.wikipedia.org/wiki/Vertex_cover), [Set cover problem](https://en.wikipedia.org/wiki/Set_cover_problem), [Nearest neighbour algorithm](https://en.wikipedia.org/wiki/Nearest_neighbour_algorithm), [Travelling salesman problem: heuristic algorithms](https://en.wikipedia.org/wiki/Travelling_salesman_problem#Heuristic_and_approximation_algorithms)
