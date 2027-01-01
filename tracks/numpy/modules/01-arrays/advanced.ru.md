---
title: "01 · Массивы: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 01 · Массивы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## `arange` с дробным шагом

Число элементов `arange` вычисляет делением длины отрезка на шаг. У дробных чисел это деление неточное, и последний элемент то есть, то нет:

```python
import numpy as np

print(len(np.arange(0, 1, 0.1)), np.arange(0, 1, 0.1)[-1])
print(len(np.arange(1, 1.3, 0.1)), np.arange(1, 1.3, 0.1))
print(np.linspace(1, 1.3, 3, endpoint=False))
values, step = np.linspace(0, 100, 5, retstep=True)
print(values, step)
```

```text
10 0.9
4 [1.  1.1 1.2 1.3]
[1.  1.1 1.2]
[  0.  25.  50.  75. 100.] 25.0
```

Во второй строке вывода ожидалось три числа, а получилось четыре: правая граница `1.3` попала в результат. Правило простое: `arange` — для целых, `linspace` — для дробных. `endpoint=False` исключает правую границу, `retstep=True` возвращает ещё и шаг.

## Сколько занимает массив

```python
import sys
import numpy as np

n = 1_000_000
numbers = list(range(n))
list_bytes = sys.getsizeof(numbers) + sum(sys.getsizeof(x) for x in numbers)
print("list :", round(list_bytes / 2**20), "MiB")
for dtype in (np.int64, np.int32, np.int16):
    a = np.zeros(n, dtype=dtype)
    print(f"{a.dtype}:", round(a.nbytes / 2**20, 1), "MiB, item", a.itemsize, "bytes")
```

```text
list : 34 MiB
int64: 7.6 MiB, item 8 bytes
int32: 3.8 MiB, item 4 bytes
int16: 1.9 MiB, item 2 bytes
```

Список хранит восьмибайтовую ссылку и отдельный объект на каждое число. Массив хранит только значения: `nbytes = size * itemsize`. Меньший тип уменьшает память, но сужает диапазон: в `int16` помещаются числа до 32 767.

## Массив по образцу, из генератора, из функции

```python
import numpy as np

plan = np.array([[3.0, 5.0], [1.0, 2.0]], dtype=np.float32)
fact = np.zeros_like(plan)
print(fact.shape, fact.dtype)

days = np.fromiter((d * d for d in range(5)), dtype=np.int64, count=5)
print(days)

grid = np.fromfunction(lambda product, day: product * 10 + day, (3, 4), dtype=np.int64)
print(grid)
```

```text
(2, 2) float32
[ 0  1  4  9 16]
[[ 0  1  2  3]
 [10 11 12 13]
 [20 21 22 23]]
```

- `zeros_like`, `ones_like`, `full_like`, `empty_like` берут форму **и тип** образца.
- `fromiter` читает любой итерируемый объект, не создавая промежуточного списка. Если известно число элементов, `count` избавляет от перевыделений памяти.
- `fromfunction` один раз вызывает функцию с массивами индексов, а не по разу на ячейку.

## Почему массив не растёт

```python
import timeit
import numpy as np

def append_each(n):
    a = np.array([], dtype=np.int64)
    for i in range(n):
        a = np.append(a, i)      # a new array every time
    return a

def collect(n):
    rows = []
    for i in range(n):
        rows.append(i)
    return np.array(rows, dtype=np.int64)

slow = min(timeit.repeat(lambda: append_each(20_000), number=1, repeat=3))
fast = min(timeit.repeat(lambda: collect(20_000), number=1, repeat=3))
print("same result:", np.array_equal(append_each(100), collect(100)))
print("np.append is slower at least 10 times:", slow / fast > 10)
```

```text
same result: True
np.append is slower at least 10 times: True
```

`np.append` копирует все прежние элементы в новый массив, поэтому сбор n значений требует порядка n² копирований. Если размер известен, массив создают сразу и заполняют по индексу; если нет — собирают список.

## Вывод на экран

```python
import numpy as np

print(np.arange(2000))
with np.printoptions(precision=2, suppress=True):
    print(np.array([1 / 3, 1e-7, 1234.5678]))
print(np.array([1 / 3, 1e-7, 1234.5678]))
print(repr(np.array([1, 2], dtype=np.int16)))
```

```text
[   0    1    2 ... 1997 1998 1999]
[   0.33    0.   1234.57]
[3.33333333e-01 1.00000000e-07 1.23456780e+03]
array([1, 2], dtype=int16)
```

- Массив длиннее 1000 элементов сокращается многоточием: это только печать, данные целы.
- `printoptions` действует внутри `with`; `set_printoptions` меняет настройки для всей программы.
- `print` показывает `str`, а `repr` добавляет `dtype`, если он отличается от обычного.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `arange(0, 1, 0.1)` для шкалы | плавающая длина | `linspace` |
| `zeros(n)` под счётчики | дробные числа в отчёте | `dtype=np.int64` |
| `zeros_like(целый)` под средние | дробная часть пропадёт | `zeros_like(a, dtype=np.float64)` |
| `np.append` в цикле | квадратичное время | список или готовый размер |
| чтение `empty` до записи | случайные числа | `zeros` |

## Связанные материалы

- [NumPy за один модуль (pandas)](../../../pandas/modules/01-numpy-arrays/overview.ru.md)
- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Массивы и связные списки](../../../algorithms/modules/02-arrays-and-linked-lists/overview.ru.md)
- [Иерархия памяти и кеши](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)

## Источники

- [numpy.arange](https://numpy.org/doc/stable/reference/generated/numpy.arange.html)
- [numpy.linspace](https://numpy.org/doc/stable/reference/generated/numpy.linspace.html)
- [numpy.fromiter](https://numpy.org/doc/stable/reference/generated/numpy.fromiter.html)
- [numpy.set_printoptions](https://numpy.org/doc/stable/reference/generated/numpy.set_printoptions.html)
