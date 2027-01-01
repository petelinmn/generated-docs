---
title: "12 · Связь с другими инструментами: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Связь с другими инструментами: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Apache Arrow

Arrow — общий формат столбцов в памяти для разных языков. Числа лежат подряд, как в NumPy, а пропуски отмечены в отдельной битовой карте.

```python
import numpy as np
import pyarrow as pa

column = pa.array([3, 5, 2])
view = column.to_numpy()                           # zero_copy_only=True by default
print(view, view.flags.writeable)

gaps = pa.array([3, None, 2])
try:
    gaps.to_numpy()
except pa.ArrowInvalid as error:
    print(str(error).split(",")[0][:70])
print(gaps.to_numpy(zero_copy_only=False))

numbers = np.array([1.5, 2.5])
print(pa.array(numbers).type, pa.array(np.array([1.0, np.nan]), from_pandas=True).null_count)
```

```text
[3 5 2] False
Needed to copy 1 chunks with 1 nulls
[ 3. nan  2.]
double 1
```

- Без пропусков столбец отдаётся без копии и только для чтения: данные Arrow неизменяемы.
- С пропусками нулевой копии нет: целые становятся `float64` с `nan`.
- `from_pandas=True` при обратном переходе считает `nan` пропуском, иначе это обычное число.

## SciPy и разрежённые матрицы

```python
import numpy as np
from scipy import optimize, sparse

orders = np.zeros((1000, 1000))
orders[[1, 5, 7], [2, 2, 9]] = 1
packed = sparse.csr_array(orders)
size = packed.data.nbytes + packed.indices.nbytes + packed.indptr.nbytes
print(orders.nbytes, size, packed.nnz)
print(np.array_equal(packed @ np.ones(1000), orders @ np.ones(1000)))

profit = optimize.minimize_scalar(lambda price: -(price - 100) * (500 - price))
print(round(profit.x))                             # the price with the largest profit
```

```text
8000000 4040 3
True
300
```

SciPy принимает массивы NumPy во всех функциях. Таблица, где почти всё нули, в формате CSR занимает тысячи байт вместо 8 МБ. Функции NumPy с разрежёнными матрицами работают не все: используют методы самого объекта и `@`.

Там же — оптимизация, интегрирование, статистические тесты, обработка сигналов, [специальные разложения](../08-linear-algebra/overview.ru.md).

## Протокол буфера

```python
import array

import numpy as np

numbers = array.array("d", [1.0, 2.0, 3.0])        # a standard library array
shared = np.asarray(numbers)
shared[0] = 10
print(numbers[0], np.shares_memory(shared, np.asarray(numbers)))

image = memoryview(bytes(range(12))).cast("B", (2, 2, 3))
print(np.asarray(image).shape, np.asarray(image)[1, 1])
```

```text
10.0 True
(2, 2, 3) [ 9 10 11]
```

Объекты с протоколом буфера (`bytes`, `bytearray`, `array.array`, `memoryview`, кадры изображений) превращаются в массив без копии. Изменения видны обоим владельцам.

## Функция, которая принимает всё

```python
import numpy as np
import pandas as pd

def revenue(count, price):
    """Accept lists, arrays and Series; return a float."""
    count = np.asarray(count)
    price = np.asarray(price, dtype=np.float64)
    if count.shape != price.shape:
        raise ValueError(f"shapes differ: {count.shape} and {price.shape}")
    return float(count @ price)

print(revenue([3, 5], (250, 90)))
print(revenue(pd.Series([3, 5]), np.array([250, 90])))
```

```text
1200.0
1200.0
```

- `np.asarray` не копирует готовый массив, а списки и столбцы превращает.
- Формы проверены явно: иначе broadcasting молча даст не то.
- Возвращён обычный `float`, который примет любой код.

Для подсказок типов есть `numpy.typing`: `ArrayLike` — всё, что годится на вход, `NDArray[np.float64]` — массив на выходе.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| цепочка pandas → NumPy → pandas в цикле | копии на каждом шаге | один переход в начале и в конце |
| `np.array(x)` вместо `asarray` | лишняя копия | `np.asarray` |
| плотная таблица почти из нулей | нехватка памяти | `scipy.sparse` |
| Arrow с пропусками в целых | дробный тип, потеря больших чисел | обработать пропуски отдельно |

## Связанные материалы

- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Series и DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.ru.md)
- [Polars](../../../pandas/modules/11-polars/overview.ru.md)
- [Подготовка данных](../../../machine-learning/modules/03-data-preparation/overview.ru.md)

## Источники

- [PyArrow: NumPy integration](https://arrow.apache.org/docs/python/numpy.html)
- [scipy.sparse](https://docs.scipy.org/doc/scipy/reference/sparse.html)
- [numpy.typing](https://numpy.org/doc/stable/reference/typing.html)
