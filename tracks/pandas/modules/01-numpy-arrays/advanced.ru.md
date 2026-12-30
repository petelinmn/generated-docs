---
title: "01 · Массивы NumPy: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Массивы NumPy: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Broadcasting

Массивы разной формы совмещаются по правилу: формы сравниваются с конца, измерения должны совпадать или одно из них равняться 1. Измерение длины 1 «растягивается» без копирования.

```python
import numpy as np

sales = np.array([[1, 2, 3], [4, 5, 6]])       # shape (2, 3)
price = np.array([100, 200, 300])              # shape (3,)
discount = np.array([[0.9], [0.5]])            # shape (2, 1)

print(sales * price)
print(sales * price * discount)
print((np.arange(3)[:, None] + np.arange(4)).shape)
try:
    sales + np.array([1, 2])
except ValueError as error:
    print(error)
```

```text
[[ 100  400  900]
 [ 400 1000 1800]]
[[ 90. 360. 810.]
 [200. 500. 900.]]
(3, 4)
operands could not be broadcast together with shapes (2,3) (2,)
```

| Формы | Результат |
|---|---|
| `(2, 3)` и `(3,)` | `(2, 3)` |
| `(2, 3)` и `(2, 1)` | `(2, 3)` |
| `(3, 1)` и `(4,)` | `(3, 4)` |
| `(2, 3)` и `(2,)` | ошибка |

## Представления и копии

Срез не копирует данные, а смотрит на ту же память. Индексация списком или маской при чтении даёт копию.

```python
import numpy as np

a = np.arange(6)
view = a[1:4]          # a slice is a view
view[0] = 100
print(a, view.base is a)

picked = a[[1, 2]]     # fancy indexing copies
picked[0] = -1
print(a[1], picked.base is a)

safe = a[1:4].copy()
safe[0] = 0
print(a[1])
a[a > 3] = 0           # assignment through a mask changes the original
print(a)
```

```text
[  0 100   2   3   4   5] True
100 False
100
[0 0 2 3 0 0]
```

Если функция не должна менять вход, делают `copy()` явно.

## Ветвления, сортировка, случайность

```python
import numpy as np

stock = np.array([0, 3, 12, 7])
print(np.where(stock == 0, "out", "ok"))
print(np.select([stock == 0, stock < 5], ["out", "low"], default="ok"))
print(np.clip(stock, 1, 10))
order = np.argsort(stock)[::-1]
print(order, stock[order])
values, counts = np.unique(np.array(["a", "b", "a", "a"]), return_counts=True)
print(values, counts)
rng = np.random.default_rng(seed=1)
print(rng.integers(0, 10, size=5), rng.choice(["x", "y"], size=3))
```

```text
['out' 'ok' 'ok' 'ok']
['out' 'low' 'ok' 'ok']
[ 1  3 10  7]
[2 3 1 0] [12  7  3  0]
['a' 'b'] [3 1]
[4 5 7 9 0] ['x' 'y' 'y']
```

- `where` — поэлементный `if`, `select` — цепочка условий.
- `argsort` возвращает позиции, ими упорядочивают связанные массивы.
- `default_rng(seed=…)` даёт воспроизводимую последовательность.

## Типичные ошибки

- Изменить срез и удивиться изменению оригинала.
- Использовать устаревший глобальный `np.random.seed` вместо генератора.
- Рассчитывать на broadcasting там, где форма совпала случайно.

## Связанные материалы

- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Машинное обучение](../../../machine-learning/overview.ru.md)

## Источники

- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [Random Generator](https://numpy.org/doc/stable/reference/random/generator.html)
