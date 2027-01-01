---
title: "03 · Операции и агрегаты: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Операции и агрегаты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Куда записать результат

Каждая операция создаёт новый массив. Параметр `out` и операторы `+=`, `*=` пишут в готовый:

```python
import numpy as np

a = np.array([1.0, 2.0, 3.0])
buffer = np.empty_like(a)
np.multiply(a, 10, out=buffer)
print(buffer)
a *= 2                          # the same memory
print(a)

counts = np.array([1, 2, 3])
try:
    counts *= 1.5
except TypeError as error:
    print(error)
```

```text
[10. 20. 30.]
[2. 4. 6.]
Cannot cast ufunc 'multiply' output from dtype('float64') to dtype('int64') with casting rule 'same_kind'
```

`counts *= 1.5` запрещён: дробный результат не помещается в целый массив без потерь, а тип массива на месте не меняется. Решения: `counts = counts * 1.5` или сразу создать дробный массив.

## Нарастающий итог и скользящее среднее

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
print(sold.cumsum())
print(np.diff(sold))
print(np.maximum.accumulate(sold))

total = np.concatenate([[0], sold.cumsum()])
window = 3
print((total[window:] - total[:-window]) / window)
print(np.convolve(sold, np.ones(window) / window, mode="valid").round(2))
```

```text
[ 3  8  8 10 14 23 30]
[ 2 -5  2  2  5 -2]
[3 5 5 5 5 9 9]
[2.66666667 2.33333333 2.         5.         6.66666667]
[2.67 2.33 2.   5.   6.67]
```

- `cumsum` — нарастающий итог, `diff` — изменения от дня к дню (на один элемент короче).
- `np.maximum.accumulate` — максимум на текущий день.
- Сумма окна — разность двух накопленных итогов, поэтому время не зависит от ширины окна. `np.convolve` считает то же самое напрямую.

На дробных данных накопленная сумма копит ошибку округления: для очень длинных рядов с числами разного масштаба надёжнее `convolve`.

## Доли и взвешенное среднее

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 5], [7, 2, 0, 1]])
share = sales / sales.sum(axis=1, keepdims=True)
print(share)
print(share.sum(axis=1))
print(sales.sum(axis=(0, 1)), sales.sum(axis=-1))

price = np.array([250, 90, 400])
qty = np.array([1, 8, 1])
print(price.mean(), np.average(price, weights=qty))
```

```text
[[0.3 0.5 0.  0.2]
 [0.1 0.  0.4 0.5]
 [0.7 0.2 0.  0.1]]
[1. 1. 1.]
30 [10 10 10]
246.66666666666666 137.0
```

- `keepdims=True` оставляет свёрнутую ось длиной 1, и итог делится на таблицу без перестройки формы. Без него `(3, 4) / (3,)` вызвало бы ошибку.
- Несколько осей сворачивают кортежем, последнюю обозначают `-1`.
- Средняя цена товара и средняя цена **проданной единицы** — разные величины: вторую считает `np.average` с весами.

## Агрегат с условием

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6]])
print(sales.mean(axis=1))
print(sales.mean(axis=1, where=sales > 0))
print(np.max(sales, axis=1, where=sales < 5, initial=0))
```

```text
[2.5  2.75]
[3.33333333 3.66666667]
[3 4]
```

Среднее по дням с продажами считается без копирования и без `nan`. Для `max` и `min` нужен `initial`: если подходящих элементов нет, результатом станет он.

## Свои функции

```python
import timeit
import numpy as np

def label(x):
    return "low" if x < 5 else "ok"

stock = np.arange(100_000) % 10
vectorized = np.vectorize(label)
print(vectorized(stock[:6]), np.where(stock[:6] < 5, "low", "ok"))

slow = min(timeit.repeat(lambda: vectorized(stock), number=1, repeat=3))
fast = min(timeit.repeat(lambda: np.where(stock < 5, "low", "ok"), number=1, repeat=3))
print("np.where is faster at least 3 times:", slow / fast > 3)
```

```text
['low' 'low' 'low' 'low' 'low' 'ok'] ['low' 'low' 'low' 'low' 'low' 'ok']
np.where is faster at least 3 times: True
```

`np.vectorize` — удобная обёртка, а не ускорение: внутри обычный цикл Python. Условия переводят в `where` и `select`, остальное — в готовые функции; как быть, если не получается, показывает [модуль 11](../11-performance/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `nanmean` «на всякий случай» | пропуски никто не заметит | сначала посчитать `isnan().sum()` |
| среднее от средних | искажение при разных количествах | `average(weights=…)` или общая сумма / общее число |
| `divide(where=…)` без `out` | мусор в пропущенных местах | всегда передавать `out` |
| `np.vectorize` ради скорости | цикл Python | `where`, `select`, ufunc |

## Связанные материалы

- [02 · Индексация и срезы](../02-indexing/overview.ru.md)
- [Группировка в pandas](../../../pandas/modules/06-groupby/overview.ru.md)
- [Представление данных, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.ru.md)

## Источники

- [Universal functions](https://numpy.org/doc/stable/reference/ufuncs.html)
- [numpy.average](https://numpy.org/doc/stable/reference/generated/numpy.average.html)
- [numpy.convolve](https://numpy.org/doc/stable/reference/generated/numpy.convolve.html)
- [numpy.vectorize](https://numpy.org/doc/stable/reference/generated/numpy.vectorize.html)
