---
title: "Динамическое программирование: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Динамическое программирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

ДП — это обход ориентированного ациклического [графа](../08-graphs/overview.ru.md) состояний в топологическом порядке. Мемоизация находит этот порядок сама, табуляция требует задать его явно.

**ДП по подмножествам.** Если важно, какие элементы уже использованы, множество кодируют битами. Задача коммивояжёра: `O(2ⁿ·n²)` вместо `O(n!)`.

```python
from functools import cache

dist = [[0, 10, 15, 20], [10, 0, 35, 25], [15, 35, 0, 30], [20, 25, 30, 0]]
n = len(dist)

@cache
def tour(city, visited):
    if visited == (1 << n) - 1:
        return dist[city][0]
    return min(dist[city][t] + tour(t, visited | 1 << t) for t in range(n) if not visited >> t & 1)

print(tour(0, 1))
```

```text
80
```

## Справочник

| Класс | Состояние | Пример | Время |
|---|---|---|---|
| линейное | позиция | лестница, грабитель | `O(n)` |
| рюкзак | предмет и вместимость | 0/1, неограниченный | `O(n·W)` |
| две строки | два префикса | LCS, расстояние | `O(n·m)` |
| на отрезках | левая и правая граница | перемножение матриц | `O(n³)` |
| на деревьях | вершина и выбор | независимое множество | `O(n)` |
| по подмножествам | битовая маска | коммивояжёр | `O(2ⁿ·n²)` |
| по цифрам | позиция и ограничение | подсчёт чисел | `O(длина·состояния)` |

`O(n·W)` для рюкзака **псевдополиномиально**: `W` растёт экспоненциально от числа бит его записи.

## Подвохи

### Порядок циклов меняет смысл подсчёта

```python
def combinations_count(amount, coins):
    dp = [1] + [0] * amount
    for c in coins:                      # coins outside: order does not matter
        for a in range(c, amount + 1):
            dp[a] += dp[a - c]
    return dp[amount]

def sequences_count(amount, coins):
    dp = [1] + [0] * amount
    for a in range(1, amount + 1):       # amount outside: order matters
        dp[a] = sum(dp[a - c] for c in coins if c <= a)
    return dp[amount]

print(combinations_count(4, [1, 2]), sequences_count(4, [1, 2]))
```

```text
3 5
```

### Направление обхода в рюкзаке

```python
def zero_one(capacity, items, downward):
    dp = [0] * (capacity + 1)
    for value, weight in items:
        order = range(capacity, weight - 1, -1) if downward else range(weight, capacity + 1)
        for c in order:
            dp[c] = max(dp[c], dp[c - weight] + value)
    return dp[capacity]

print(zero_one(10, [(7, 5)], True), zero_one(10, [(7, 5)], False))
```

```text
7 14
```

Проход вверх берёт один предмет несколько раз — это уже неограниченный рюкзак.

### `[[0] * m] * n` — одна и та же строка

```python
wrong = [[0] * 3] * 2
wrong[0][0] = 1
right = [[0] * 3 for _ in range(2)]
right[0][0] = 1
print(wrong)
print(right)
```

```text
[[1, 0, 0], [1, 0, 0]]
[[1, 0, 0], [0, 0, 0]]
```

### Глубокая мемоизация упирается в стек

```python
from functools import cache

@cache
def count(n):
    return 0 if n == 0 else 1 + count(n - 1)

try:
    count(100_000)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

## Компромиссы и альтернативы

- **Мемоизация или табуляция:** первая считает только нужные состояния, вторая без накладных расходов на вызовы и без переполнения стека.
- **Память или восстановление:** сжатая таблица экономит память, но теряет путь.
- **ДП или жадность:** жадность быстрее, но верна не всегда.

## Вопросы с собеседований

**1. Когда применимо ДП?**

<details><summary>Ответ</summary>

Есть перекрывающиеся подзадачи и оптимальная подструктура.

</details>

**2. Чем ДП отличается от «разделяй и властвуй»?**

<details><summary>Ответ</summary>

Подзадачи перекрываются.

</details>

**3. Как оценить сложность?**

<details><summary>Ответ</summary>

Число состояний на стоимость перехода.

</details>

**4. Почему в рюкзаке 0/1 идут сверху вниз?**

<details><summary>Ответ</summary>

Чтобы использовать значения предыдущего шага и не взять предмет дважды.

</details>

**5. Полиномиален ли алгоритм рюкзака?**

<details><summary>Ответ</summary>

Псевдополиномиален.

</details>

**6. Как восстановить ответ?**

<details><summary>Ответ</summary>

Хранить выбор в каждом состоянии или пройти таблицу назад.

</details>

**7. Где применяют редакционное расстояние?**

<details><summary>Ответ</summary>

Проверка орфографии, нечёткий поиск, сравнение последовательностей.

</details>

**8. Что такое оптимальная подструктура?**

<details><summary>Ответ</summary>

Оптимальное решение состоит из оптимальных решений подзадач.

</details>

**9. Почему самый длинный простой путь так не решается?**

<details><summary>Ответ</summary>

Подзадачи не независимы: путь нельзя повторно проходить через вершины.

</details>

**10. Что делать, если состояний слишком много?**

<details><summary>Ответ</summary>

Искать более компактное состояние, приближения или другие методы.

</details>

## Шпаргалка

| Задача | Состояние |
|---|---|
| минимум монет | сумма |
| рюкзак | вместимость |
| две строки | пара префиксов |
| соседей брать нельзя | взял или нет |
| какие уже использованы | битовая маска |

## Связанные материалы

- [Перебор с возвратом](../12-backtracking/overview.ru.md)
- [Кратчайшие пути](../09-shortest-paths-and-mst/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: functools](https://docs.python.org/3/library/functools.html)
- [cp-algorithms: Knapsack](https://cp-algorithms.com/dynamic_programming/knapsack.html)
