---
title: "11 · Производительность: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Временные массивы

Формула `2 * x + 3 * x * x + 1` вычисляется по шагам, и каждый шаг создаёт массив того же размера.

```python
import tracemalloc

import numpy as np

x = np.random.default_rng(1).random(1_000_000)     # 8 MB

def simple():
    return 2 * x + 3 * x * x + 1

def reuse():
    result = 3 * x
    result += 2
    result *= x
    result += 1
    return result

for function in (simple, reuse):
    tracemalloc.start()
    function()
    print(f"{function.__name__:7} peak {tracemalloc.get_traced_memory()[1] / 1e6:.0f} MB")
    tracemalloc.stop()
print(np.allclose(simple(), reuse()))
```

```text
simple  peak 24 MB
reuse   peak 8 MB
True
```

Действия с присваиванием (`+=`, `*=`) пишут в уже выделенную память. Здесь формула ещё и переписана по схеме Горнера: `(3x + 2)·x + 1`. Выигрыш заметен на массивах больше кэша процессора; на маленьких читаемость важнее. Библиотека `numexpr` делает то же автоматически, обходя данные блоками.

## `out=`: готовый буфер

```python
import numpy as np

frames = np.random.default_rng(1).random((100, 50_000))
buffer = np.empty(50_000)
total = np.zeros(50_000)
for frame in frames:
    np.multiply(frame, 0.5, out=buffer)            # no new array at every step
    total += buffer
print(np.allclose(total, frames.sum(axis=0) * 0.5))
```

```text
True
```

Буфер выделен один раз и служит всем шагам цикла. Параметр `out` есть у ufunc и у большинства агрегатов.

## Обработка частями

Broadcasting «каждый с каждым» легко создаёт промежуточный массив больше памяти.

```python
import tracemalloc

import numpy as np

clients = np.random.default_rng(1).random((4000, 20))
shops = np.random.default_rng(2).random((500, 20))

def nearest_all():
    return ((clients[:, None, :] - shops[None, :, :]) ** 2).sum(axis=-1).argmin(axis=1)

def nearest_chunks(size=250):
    result = np.empty(len(clients), dtype=np.int64)
    for start in range(0, len(clients), size):
        part = clients[start:start + size, None, :] - shops[None, :, :]
        result[start:start + size] = (part ** 2).sum(axis=-1).argmin(axis=1)
    return result

for function in (nearest_all, nearest_chunks):
    tracemalloc.start()
    answer = function()
    print(f"{function.__name__:14} peak {tracemalloc.get_traced_memory()[1] / 1e6:4.0f} MB")
    tracemalloc.stop()
print(np.array_equal(nearest_all(), nearest_chunks()))
```

```text
nearest_all    peak  640 MB
nearest_chunks peak   41 MB
True
```

Ответ тот же, память — в десяток раз меньше, и часто это ещё и быстрее: блок помещается в кэш. Размер блока подбирают так, чтобы промежуточный массив занимал единицы или десятки мегабайт. Для ближайших соседей в больших данных есть `scipy.spatial.KDTree`.

## Приёмы без циклов

```python
import numpy as np

product = np.array([2, 0, 2, 1, 0, 2])
amount = np.array([5.0, 1.0, 3.0, 7.0, 2.0, 2.0])
print(np.bincount(product, weights=amount))        # the sum by group

stock = np.array([7, 3, 9])
print(stock[product])                              # a join by an index table

starts = np.array([0, 2, 5])
print(np.add.reduceat(amount, starts))             # sums of segments

moves = np.array([5, -2, -4, 6])
print(10 + np.cumsum(moves))                       # a running balance
run = np.array([4, 4, 7, 7, 7, 2])
print(np.flatnonzero(np.diff(run)))                # after these positions the value changes
```

```text
[ 3.  7. 10.]
[9 7 9 3 7 9]
[ 6. 12.  2.]
[15 13  9 15]
[1 4]
```

| Задача | Приём |
|---|---|
| сумма или количество по группам | `np.bincount(группа, weights=…)` |
| подстановка из справочника | `справочник[индексы]` |
| отрезки разной длины | `np.add.reduceat` |
| накопление | `cumsum`, `maximum.accumulate` |
| изменения и границы серий | `diff`, `flatnonzero` |
| поиск в отсортированном | `searchsorted` |

## Тип и порядок

`float32` вдвое меньше и на многих операциях примерно вдвое быстрее `float64`, но [точность](../06-dtypes/overview.ru.md) — около семи цифр. Обход должен идти [вдоль памяти](../10-memory-model/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `out=` и `+=` повсюду | нечитаемый код без выигрыша | только в горячих местах |
| `counts[индексы] += 1` | повторы учтены один раз | `np.bincount`, `np.add.at` |
| огромный промежуточный массив | `MemoryError`, подкачка на диск | обработка частями |
| цикл по столбцам таблицы | частые промахи кэша | `axis` |

## Связанные материалы

- [03 · Функции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Производительность pandas](../../../pandas/modules/10-performance-and-memory/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [Universal functions: параметр out](https://numpy.org/doc/stable/reference/ufuncs.html)
- [numpy.bincount](https://numpy.org/doc/stable/reference/generated/numpy.bincount.html)
- [numpy.ufunc.reduceat](https://numpy.org/doc/stable/reference/generated/numpy.ufunc.reduceat.html)
