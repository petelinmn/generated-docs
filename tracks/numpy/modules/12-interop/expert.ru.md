---
title: "12 · Связь с другими инструментами: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Связь с другими инструментами: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Протоколы

| Протокол | Кто реализует | Назначение |
|---|---|---|
| буфер (PEP 3118) | `bytes`, `memoryview`, `array` | общая память на процессоре |
| `__array_interface__` | расширения на C | адрес, форма, шаги словарём |
| `__array__(dtype, copy)` | pandas, пользовательские классы | преобразование, возможна копия |
| `__array_ufunc__` | pandas, единицы измерения, Dask | своё поведение ufunc |
| `__array_function__` | Dask, CuPy | своё поведение остальных функций `np` |
| DLPack (`__dlpack__`) | PyTorch, JAX, CuPy, Arrow | обмен памятью, в том числе на GPU |
| `__array_namespace__` | библиотеки стандарта Array API | общий набор функций |

## Array API: один код для разных библиотек

```python
import numpy as np

def standardize(x):
    xp = x.__array_namespace__()                   # the library that owns x
    return (x - xp.mean(x)) / xp.std(x)

print(np.array([1.0]).__array_namespace__().__name__)
print(standardize(np.array([1.0, 2.0, 3.0])).round(3))
```

```text
numpy
[-1.225  0.     1.225]
```

Функция не упоминает `np`, поэтому тот же код работает с массивом CuPy на GPU. Стандарт описывает общую часть функций и их строгое поведение. NumPy 2 его поддерживает; для библиотек с отклонениями есть пакет `array-api-compat`. SciPy и scikit-learn постепенно принимают такие массивы.

## DLPack

```python
import numpy as np
import pyarrow as pa

column = pa.array([1.0, 2.0, 3.0])
view = np.from_dlpack(column)
print(view, view.flags.writeable)
print(np.shares_memory(view, column.to_numpy()))
```

```text
[1. 2. 3.] False
True
```

Передаётся только описание памяти. Тензор PyTorch на процессоре и массив NumPy тоже могут делить данные: `torch.from_numpy(a)` и `tensor.numpy()`; изменение одного видно в другом.

## Свой тип данных: `__array_ufunc__`

```python
import numpy as np

class Money:
    """An array with a currency: only the same currency can be added."""

    def __init__(self, amount, currency):
        self.amount, self.currency = np.asarray(amount, dtype=float), currency

    def __array_ufunc__(self, ufunc, method, *inputs, **kwargs):
        if method != "__call__" or ufunc not in (np.add, np.subtract):
            return NotImplemented
        if not all(isinstance(x, Money) and x.currency == self.currency for x in inputs):
            raise TypeError("different currencies")
        return Money(ufunc(*(x.amount for x in inputs), **kwargs), self.currency)

    def __repr__(self):
        return f"{self.amount} {self.currency}"

usd = Money([5, 7], "USD")
print(np.add(usd, usd))
for action in (lambda: np.add(usd, Money([1, 1], "EUR")), lambda: np.multiply(usd, usd)):
    try:
        action()
    except TypeError as error:
        print(str(error)[:60])
```

```text
[10. 14.] USD
different currencies
operand type(s) all returned NotImplemented from __array_ufu
```

NumPy передаёт вызов объекту, а тот решает, что делать. `NotImplemented` от всех участников превращается в `TypeError`. Это проще и надёжнее наследования от `ndarray`, при котором атрибуты теряются без `__array_finalize__`.

## Вызов C

```python
import ctypes

import numpy as np

source = np.arange(10, dtype=np.float64)[::2]      # not contiguous
ready = np.ascontiguousarray(source)
target = np.empty(5)
ctypes.memmove(target.ctypes.data, ready.ctypes.data, ready.nbytes)
print(target)

wrong = np.empty(5)
ctypes.memmove(wrong.ctypes.data, source.ctypes.data, source.nbytes)
print(wrong, "strides were ignored")
```

```text
[0. 2. 4. 6. 8.]
[0. 1. 2. 3. 4.] strides were ignored
```

Функция на C видит только адрес: шаги, тип и длину нужно обеспечить и передать самому. `np.ctypeslib.ndpointer` проверяет тип и непрерывность в `argtypes`. Для серьёзных расширений берут Cython, pybind11, nanobind или PyO3 (пакет `numpy` для Rust).

## Переход на NumPy 2

```python
import numpy as np

print(np.float32(3) + 3.0, (np.float32(3) + 3.0).dtype)    # NumPy 1: float64
try:
    np.uint8(1) + 300
except OverflowError as error:
    print(error)
print(repr(np.float64(1.5)))                               # NumPy 1: 1.5
try:
    np.array(range(3), copy=False)
except ValueError as error:
    print(str(error).split(".")[0])
print(hasattr(np, "float_"), hasattr(np, "in1d"), np.trapezoid([1, 2, 3]))
```

```text
6.0 float32
Python integer 300 out of bounds for uint8
np.float64(1.5)
Unable to avoid copy while creating an array as requested
False False 4.0
```

| Что изменилось | Последствие |
|---|---|
| приведение скаляров (NEP 50) | тип определяет массив, а не значение; `uint8 + 300` — ошибка |
| `int` по умолчанию на Windows | `int64` вместо `int32` |
| `copy=False` в `np.array` | ошибка, если без копии нельзя; прежнее поведение — `asarray` |
| удалены `np.float_`, `np.in1d`, `np.trapz` и другие | `float64`, `isin`, `trapezoid` |
| вид скаляров при печати | `np.float64(1.5)`; ломает тесты, сравнивающие текст |
| двоичный интерфейс | пакеты, собранные под NumPy 1, нужно обновить |

Правило линтера `NPY201` в Ruff находит и исправляет большую часть старых имён.

## Подвохи

```python
import numpy as np
import pandas as pd

a = pd.Series([1, 2, 3], index=[0, 1, 2])
b = pd.Series([10, 20, 30], index=[2, 1, 0])
print(np.add(a, b).tolist(), (a.to_numpy() + b.to_numpy()).tolist())

values = [1.0, 2.0, 4.0]
print(np.std(values).round(3), pd.Series(values).std().round(3))
print(np.mean([1.0, np.nan]), pd.Series([1.0, np.nan]).mean())

source = np.array([1, 2, 3])
series = pd.Series(source)
source[0] = 99
print(series.tolist())
```

```text
[31, 22, 13] [11, 22, 33]
1.247 1.528
nan 1.0
[1, 2, 3]
```

- pandas складывает по подписям, массивы — по позициям.
- `std`: в NumPy `ddof=0`, в pandas `ddof=1`.
- pandas пропускает `nan`, NumPy — нет.
- В pandas 3 столбец, созданный из массива, — копия: правка массива его не меняет.

## Вопросы с собеседований

<details>
<summary>Чем `np.array(x)` отличается от `np.asarray(x)`?</summary>


`array` по умолчанию копирует, `asarray` возвращает тот же массив, если тип подходит.


</details>

<details>
<summary>`df.values` или `df.to_numpy()`?</summary>


`to_numpy()`: позволяет задать тип, копирование и замену пропусков.


</details>

<details>
<summary>Почему `to_numpy()` вернул `object`?</summary>


В таблице есть столбцы без общего числового типа: текст, даты вместе с числами.


</details>

<details>
<summary>Когда переход Arrow → NumPy без копии?</summary>


Числовой столбец одним куском без пропусков. Для `bool` копия нужна всегда: в Arrow это биты.


</details>

<details>
<summary>Почему среднее в NumPy и pandas разное?</summary>


В данных есть `nan`: pandas его пропускает. Для отклонения разный `ddof`.


</details>

<details>
<summary>Что такое zero-copy и чем он опасен?</summary>


Две библиотеки смотрят на одну память. Опасны скрытые изменения и срок жизни: память должна жить, пока её используют.


</details>

<details>
<summary>Как добиться, чтобы функция работала и на GPU?</summary>


Писать по стандарту Array API через `__array_namespace__` или `array-api-compat`, не вызывать `np.*` напрямую.


</details>

<details>
<summary>Зачем нужен `__array_priority__` или `__array_ufunc__ = None`?</summary>


Чтобы в выражении `массив * объект` управление получил объект, а не поэлементное преобразование NumPy.


</details>

<details>
<summary>Что сломается при переходе на NumPy 2?</summary>


Удалённые имена, приведение скаляров, `copy=False`, тесты на текст, расширения, собранные под старую версию.


</details>

<details>
<summary>Почему при передаче среза в C результат неверен?</summary>


Срез имеет шаг, а функция ждёт числа подряд. Нужен `np.ascontiguousarray`.


</details>

## Чек-лист code review

- Переход между библиотеками — на границах, а не внутри цикла.
- Порядок строк гарантирован там, где подписи отброшены.
- Тип результата `to_numpy` задан или проверен.
- Различия `ddof` и `nan` учтены.
- Наружу не уходят скаляры NumPy.
- Память, переданная в C, жива и непрерывна.
- Поддерживаемые версии NumPy указаны в зависимостях.

## Связанные материалы

- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Series и DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.ru.md)
- [Polars](../../../pandas/modules/11-polars/overview.ru.md)
- [Подготовка данных](../../../machine-learning/modules/03-data-preparation/overview.ru.md)

## Источники

- [Interoperability with NumPy](https://numpy.org/doc/stable/user/basics.interoperability.html)
- [Python array API standard](https://data-apis.org/array-api/latest/)
- [NumPy 2.0 migration guide](https://numpy.org/doc/stable/numpy_2_0_migration_guide.html)
- [torch.from_numpy](https://docs.pytorch.org/docs/stable/generated/torch.from_numpy.html)
- [numpy.ctypeslib](https://numpy.org/doc/stable/reference/routines.ctypeslib.html)
