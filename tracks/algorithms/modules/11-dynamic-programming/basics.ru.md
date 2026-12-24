---
title: "Динамическое программирование: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Динамическое программирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [рекурсия](../04-recursion-and-binary-search/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Рекурсия](../04-recursion-and-binary-search/basics.ru.md) легко описывает задачу через подзадачи, но может решать одни и те же подзадачи миллионы раз, а [жадность](../10-greedy/basics.ru.md) не всегда верна. Динамическое программирование (ДП) соединяет оба подхода. К концу модуля читатель умеет:

- превращать рекурсию в решение с запоминанием (`functools.cache`);
- заполнять таблицу снизу вверх и восстанавливать сам ответ, а не только число;
- формулировать состояние ДП одной фразой до написания кода.

## Модель: записная книжка

Вычислитель записывает каждый результат в книжку и перед работой заглядывает в неё: повторов нет. **Динамическое программирование** применимо, если задача разбивается на **подзадачи**, которые повторяются (перекрываются), а ответ строится из ответов на подзадачи (оптимальная подструктура). **Состояние** — набор параметров, однозначно задающий подзадачу (`dp[i]`, `best[i][w]`). Два способа: **мемоизация** (сверху вниз: рекурсия с кэшем, считаются только нужные состояния) и **табуляция** (снизу вверх: таблица в порядке, где нужные значения уже готовы).

```mermaid
flowchart TD
  A["fib(5)"] --> B["fib(4)"]
  A --> C["fib(3)"]
  B --> D["fib(3)"]
  B --> E["fib(2)"]
  D -.-> F["computed once, then cached"]
```

## Зачем это нужно

Наивная рекурсия для чисел Фибоначчи вычисляет одни и те же значения миллионы раз. Достаточно их запоминать.

## Мемоизация

Обычная рекурсия плюс кеш. Вызовов становится столько, сколько разных аргументов.

```python
from functools import cache

calls = 0

@cache
def fib(n):
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)

print(fib(80), calls)
```

```text
23416728348467685 81
```

## Табуляция

Заполняем таблицу в порядке, при котором нужные значения уже готовы. Сколькими способами подняться по лестнице шагами 1, 2, 3:

```python
def ways(n, steps=(1, 2, 3)):
    dp = [1] + [0] * n                 # dp[i]: number of ways to reach step i
    for i in range(1, n + 1):
        dp[i] = sum(dp[i - s] for s in steps if s <= i)
    return dp[n]

print(ways(4), ways(30))
```

```text
7 53798080
```

## Размен монет с восстановлением ответа

`best[a]` — минимум монет для суммы `a`; чтобы получить сами монеты, запоминаем последнюю.

```python
def min_coins(amount, coins):
    INF = amount + 1
    best, last = [0] + [INF] * amount, [0] * (amount + 1)
    for a in range(1, amount + 1):
        for c in coins:
            if c <= a and best[a - c] + 1 < best[a]:
                best[a], last[a] = best[a - c] + 1, c
    if best[amount] == INF:
        return None
    used = []
    while amount:
        used.append(last[amount])
        amount -= last[amount]
    return used

print(min_coins(6, [1, 3, 4]), min_coins(7, [2, 4]))
```

```text
[3, 3] None
```

## Сценарий: рюкзак и счётчик вызовов

Сначала измеряется выигрыш от запоминания, затем решается задача о рюкзаке: выбрать вещи с максимальной суммарной ценностью при ограничении по весу. Таблица заполняется по подзадачам «лучшее значение для первых `i` вещей и вместимости `w`».

```python
from functools import cache

naive_calls = 0
def fib_naive(n):
    global naive_calls
    naive_calls += 1
    return n if n < 2 else fib_naive(n - 1) + fib_naive(n - 2)

cached_calls = 0
@cache
def fib_cached(n):
    global cached_calls
    cached_calls += 1
    return n if n < 2 else fib_cached(n - 1) + fib_cached(n - 2)

fib_naive(27); fib_cached(27)
print("fib(27) calls: naive", naive_calls, "cached", cached_calls)

# 0/1 knapsack: pick items for a backpack of limited weight
items = [("server", 6, 30), ("laptop", 5, 24), ("camera", 5, 24)]   # name, weight, value
CAPACITY = 10

def knapsack(items, capacity):
    # best[i][w]: the best value using the first i items with capacity w
    best = [[0] * (capacity + 1) for _ in range(len(items) + 1)]
    for i, (_, weight, value) in enumerate(items, 1):
        for w in range(capacity + 1):
            best[i][w] = best[i - 1][w]                       # skip the item
            if weight <= w:
                best[i][w] = max(best[i][w], best[i - 1][w - weight] + value)   # take it
    chosen, w = [], capacity
    for i in range(len(items), 0, -1):                        # walk back to find the items
        if best[i][w] != best[i - 1][w]:
            chosen.append(items[i - 1][0])
            w -= items[i - 1][1]
    return best[-1][-1], chosen[::-1]

print("dynamic programming:", knapsack(items, CAPACITY))

# Greedy by value per weight for comparison
left, total, picked = CAPACITY, 0, []
for name, weight, value in sorted(items, key=lambda x: x[2] / x[1], reverse=True):
    if weight <= left:
        left -= weight; total += value; picked.append(name)
print("greedy by density:  ", (total, picked))
```

```text
fib(27) calls: naive 635621 cached 28
dynamic programming: (48, ['laptop', 'camera'])
greedy by density:   (30, ['server'])
```

### Разбор

- Наивная рекурсия для `fib(27)` делает 635 621 вызов, кэшированная — 28 (по одному на каждый аргумент от 0 до 27). Подзадачи пересекаются, поэтому запоминание убирает повторы.
- В рюкзаке состояние — пара «сколько вещей рассмотрено, какая вместимость». Для каждой вещи два варианта: пропустить (`best[i-1][w]`) или взять (`best[i-1][w - weight] + value`). Ответ лежит в правом нижнем углу таблицы; время и память `O(n · W)`.
- Восстановление: если `best[i][w]` отличается от `best[i-1][w]`, вещь `i` была взята, и вместимость уменьшается на её вес.
- Жадность по ценности на единицу веса взяла `server` (30 против 48): после него места не осталось, а две вещи по 5 дали бы больше. Здесь делимости нет, и лучшая «плотность» не гарантирует оптимума. Это та же причина, по которой не работает жадный размен ([модуль 10](../10-greedy/basics.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| число способов, минимум или максимум по выбору (лестница, размен, рюкзак) | ДП | перебор |
| подзадачи пересекаются | ДП | обычная рекурсия |
| подзадачи не пересекаются (сортировка слиянием) | «разделяй и властвуй» | ДП |
| локально лучший выбор верен | жадность ([модуль 10](../10-greedy/basics.ru.md)) | ДП (избыточно) |
| нужны все решения, а не одно число | возврат ([модуль 12](../12-backtracking/basics.ru.md)) | ДП по числу |

Сравнение с аналогами: Мемоизация проще писать и считает только нужное, но рекурсия упирается в лимит глубины ([модуль 04](../04-recursion-and-binary-search/basics.ru.md)); табуляция быстрее и допускает хранение только последней строки таблицы. ДП даёт точный оптимум, в отличие от жадности, но стоит `O(число состояний)` памяти и времени. См. [продвинутую теорию](advanced.ru.md).

## Попробуйте сами

1. Сколько вызовов сделает `fib_cached(27)`, если сначала вызвать `fib_cached(30)`?
2. Какова сложность рюкзака по времени и памяти для 100 вещей и вместимости 10 000?
3. Как хранить только две строки таблицы рюкзака, и что теряется?

<details>
<summary>Ответы</summary>

1. Ни одного нового: значения для 0–27 уже в кэше при вычислении 30-го.
2. Таблица имеет 101 × 10 001 ≈ 1 млн ячеек: время и память `O(n · W)`. Зависимость от `W` — «псевдополиномиальная»: вместимость растёт от числа бит экспоненциально.
3. Строка `i` зависит только от строки `i-1`, поэтому хватит двух (или одной при проходе `w` в обратную сторону); теряется возможность восстановить набор вещей по таблице.

</details>

## Ошибки новичка

- ❌ Писать код до определения состояния → ✅ сначала фраза «`dp[i]` — это …».
- ❌ Забыть базовые случаи → ✅ проверить пустой вход.
- ❌ Не различать «нет решения» и «ноль» → ✅ отдельное значение.

## Итоги

- ДП применимо при перекрывающихся подзадачах и оптимальной подструктуре.
- Мемоизация — рекурсия с кэшем (`@cache`); табуляция — таблица снизу вверх.
- Сначала формулируется состояние («`dp[i]` — это …»), затем переход и базовые случаи.
- Сам ответ восстанавливается проходом назад по таблице или запоминанием последнего выбора.
- Время ДП равно числу состояний, умноженному на стоимость перехода.

**Дальше:** как перебирать все решения, а не только считать лучшее, — возвратом, в [модуле 12](../12-backtracking/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)

## Источники

- [Python: functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [cp-algorithms: Introduction to Dynamic Programming](https://cp-algorithms.com/dynamic_programming/intro-to-dp.html)
