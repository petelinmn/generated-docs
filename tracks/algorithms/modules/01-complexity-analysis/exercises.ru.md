---
title: "Упражнения: анализ сложности"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 01-complexity-analysis
part: 1
tags: [computer-science, algorithms, complexity, big-o, amortized-analysis]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: анализ сложности

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Пара с заданной суммой

**Задача:** верни `True`, если в списке есть два разных элемента с суммой `target`. Требуется `O(n)` в среднем.

**Ожидаемый результат:**

```text
[2, 7, 11], 9 -> True
[5], 10 -> False
```

<details><summary>Подсказка</summary>

Какое число нужно было увидеть раньше, чтобы пара с текущим сложилась?

</details>

<details><summary>Решение</summary>

```python
def has_pair(items, target):
    seen = set()
    for x in items:
        if target - x in seen:
            return True
        seen.add(x)
    return False

print(has_pair([2, 7, 11], 9), has_pair([5], 10))
```

```text
True False
```

Память `O(n)` обменивается на время: поиск дополнения в множестве константен в среднем. Проверка идёт до добавления, поэтому элемент не образует пару сам с собой.

</details>

## 2. 🟡 Префиксные суммы

**Задача:** есть список чисел и много запросов «сумма элементов с `i` по `j` не включительно». Сделай запрос за `O(1)`.

**Ожидаемый результат:**

```text
[3, 1, 4, 1, 5]: (0, 3) -> 8, (2, 5) -> 10
```

<details><summary>Подсказка</summary>

Сумма отрезка — это разность двух сумм от начала.

</details>

<details><summary>Решение</summary>

```python
from itertools import accumulate

prefix = list(accumulate([3, 1, 4, 1, 5], initial=0))

def range_sum(i, j):
    return prefix[j] - prefix[i]

print(range_sum(0, 3), range_sum(2, 5))
```

```text
8 10
```

Предобработка `O(n)` времени и памяти, затем каждый запрос `O(1)` вместо `O(j − i)`.

</details>

## 3. 🔴 Фибоначчи без экспоненты

**Задача:** вычисли `n`-е число Фибоначчи за `O(n)` арифметических операций и с `O(1)` переменных.

**Ожидаемый результат:**

```text
fib(10) -> 55, fib(90) -> 2880067194370816120
```

<details><summary>Подсказка</summary>

Для следующего числа нужны только два предыдущих.

</details>

<details><summary>Решение</summary>

```python
def fib(n):
    a, b = 0, 1
    for _ in range(n):
        a, b = b, a + b
    return a

print(fib(10), fib(90))
```

```text
55 2880067194370816120
```

Операций `O(n)`. Но сами числа растут и занимают `Θ(n)` бит, поэтому для огромных `n` сложение уже не константно и общая работа становится `Θ(n²)` по битам.

</details>
