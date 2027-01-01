---
title: "10 · Устройство массива: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 10 · Устройство массива: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Порядок C и порядок F

Порядок C: подряд лежат строки, быстрее всего меняется последний индекс. Порядок F (Fortran): подряд лежат столбцы.

```python
import numpy as np

c = np.array([[1, 2, 3], [4, 5, 6]])
f = np.asfortranarray(c)
print(c.strides, f.strides, np.array_equal(c, f))
print(c.ravel(order="K"), f.ravel(order="K"))      # the order in memory
print(c.flags.c_contiguous, c.T.flags.c_contiguous, c.T.flags.f_contiguous)
```

```text
(24, 8) (8, 16) True
[1 2 3 4 5 6] [1 4 2 5 3 6]
True False True
```

Значения равны, различается только раскладка. Транспонирование превращает один порядок в другой без копирования. Порядок F нужен библиотекам с корнями в Fortran (LAPACK) и анализу по столбцам.

## Кэш процессора

Процессор читает память строками кэша (cache line), обычно по 64 байта — восемь чисел `float64` сразу. При обходе подряд семь из восьми чисел уже на месте. При обходе поперёк каждое число — новая загрузка.

```python
from timeit import repeat

import numpy as np

table = np.ones((5000, 5000))

def by_rows():
    return sum(table[i].sum() for i in range(5000))

def by_columns():
    return sum(table[:, i].sum() for i in range(5000))

rows, columns = (min(repeat(f, number=1, repeat=3)) for f in (by_rows, by_columns))
print("columns are slower at least 2 times:", columns > 2 * rows)
```

```text
columns are slower at least 2 times: True
```

Сумма и число операций одинаковы, разница — только в порядке доступа. Подробнее об устройстве кэша — в треке [архитектуры компьютера](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md). Функции с `axis` сами выбирают удобный порядок, поэтому `table.sum(axis=0)` лучше цикла по столбцам.

## Скользящие окна

```python
import numpy as np

sold = np.array([3, 5, 4, 8, 6, 7, 9])
windows = np.lib.stride_tricks.sliding_window_view(sold, 3)
print(windows.shape, windows.strides, np.shares_memory(sold, windows))
print(windows.mean(axis=1).round(2))
print(windows.max(axis=1))
```

```text
(5, 3) (8, 8) True
[4.   5.67 6.   7.   7.33]
[5 8 8 8 9]
```

Семь чисел «превратились» в таблицу 5×3 без копирования: оба шага по 8 байт. Для каждой недели так считают среднее и максимум за три дня. Расход времени — размер окна × длина; для больших окон среднее выгоднее считать через `cumsum`.

## Перекрытие источника и результата

```python
import numpy as np

a = np.arange(6)
a[1:] = a[:-1]                                     # NumPy notices the overlap
print(a)
b = np.arange(6)
b[1:] += b[:-1]                                    # also through a temporary copy
print(b)
print(np.may_share_memory(a[::2], a[1::2]), np.shares_memory(a[::2], a[1::2]))
```

```text
[0 0 1 2 3 4]
[0 1 3 5 7 9]
True False
```

Копирование массива «в себя со сдвигом» даёт верный результат: при перекрытии NumPy делает временную копию. `may_share_memory` сравнивает только границы и может ошибиться в сторону «да»; `shares_memory` проверяет точно, но в редких случаях долго.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| цикл по столбцам в порядке C | в разы медленнее | `axis` или порядок F |
| запись в окна `sliding_window_view` | по умолчанию запрещена | писать в исходный массив |
| функция меняет аргумент | побочный эффект у вызывающего | `copy()` или документация |
| `np.append` в цикле | копия при каждом шаге | список или готовый массив |

## Связанные материалы

- [02 · Индексация](../02-indexing/overview.ru.md)
- [05 · Формы и объединение](../05-reshaping/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)

## Источники

- [Glossary: C и Fortran order](https://numpy.org/doc/stable/glossary.html)
- [sliding_window_view](https://numpy.org/doc/stable/reference/generated/numpy.lib.stride_tricks.sliding_window_view.html)
- [numpy.shares_memory](https://numpy.org/doc/stable/reference/generated/numpy.shares_memory.html)
