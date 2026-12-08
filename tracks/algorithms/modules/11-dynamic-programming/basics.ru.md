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
updated: 2026-12-08
---

# Динамическое программирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [рекурсия](../04-recursion-and-binary-search/basics.ru.md) · **Время:** ~1 ч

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

## Ошибки новичка

- ❌ Писать код до определения состояния → ✅ сначала фраза «`dp[i]` — это …».
- ❌ Забыть базовые случаи → ✅ проверить пустой вход.
- ❌ Не различать «нет решения» и «ноль» → ✅ отдельное значение.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)

## Источники

- [Python: functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [cp-algorithms: Introduction to Dynamic Programming](https://cp-algorithms.com/dynamic_programming/intro-to-dp.html)
