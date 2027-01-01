---
title: "01 · Массивы: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 01 · Массивы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Справочник: создание

| Функция | Что создаёт | Тип по умолчанию |
|---|---|---|
| `array(obj)` | копию данных | по содержимому |
| `asarray(obj)` | массив; без копии, если возможно | по содержимому |
| `zeros`, `ones` | нули, единицы | `float64` |
| `empty` | неинициализированную память | `float64` |
| `full(shape, v)` | одинаковые значения | тип `v` |
| `arange([start,] stop[, step])` | шаг задан | по аргументам |
| `linspace(a, b, num=50)` | число точек задано | `float64` |
| `logspace`, `geomspace` | точки по логарифмической шкале | `float64` |
| `eye(n, m, k)`, `identity(n)` | единичную матрицу, `k` сдвигает диагональ | `float64` |
| `diag(v)` | диагональную матрицу или диагональ | как у `v` |
| `tri`, `tril`, `triu` | треугольные матрицы | `float64` / как у входа |
| `fromiter`, `fromfunction` | из итератора, из функции индексов | задаётся |
| `frombuffer(buf, dtype)` | вид на чужую память | `float64` |
| `*_like(a)` | по форме и типу образца | как у `a` |
| `meshgrid`, `indices` | координатные сетки | по аргументам |

## Справочник: атрибуты

| Атрибут | Значение |
|---|---|
| `shape`, `ndim`, `size` | размеры, число осей, число элементов |
| `dtype`, `itemsize`, `nbytes` | тип, байтов на элемент, байтов всего |
| `T`, `mT` | транспонирование всех осей; только двух последних |
| `flat` | итератор по всем элементам подряд |
| `real`, `imag` | части комплексных чисел |
| `base`, `flags`, `strides`, `data` | устройство памяти — [модуль 10](../10-memory-model/overview.ru.md) |

Методы вывода в Python: `tolist()` — вложенные списки, `item()` — одно значение, `tobytes()` — байты, `astype(dtype)` — новый массив другого типа.

## `array`, `asarray` и параметр `copy`

```python
import numpy as np

a = np.array([1, 2, 3])
print(np.asarray(a) is a, np.array(a) is a)
print(np.shares_memory(np.array(a, copy=None), a))

try:
    np.array([1, 2, 3], copy=False)
except ValueError as error:
    print(str(error).splitlines()[0])

def total(values):
    values = np.asarray(values, dtype=np.float64)
    return values.sum()

print(total([1, 2, 3]), total(a), total((0.5, 1)))
```

```text
True False
True
Unable to avoid copy while creating an array as requested.
6.0 6.0 1.5
```

- `np.array` по умолчанию копирует всегда, `np.asarray` — только когда иначе нельзя.
- В NumPy 2 параметр `copy` имеет три значения: `True` — копировать, `None` — при необходимости, `False` — **никогда**: если без копии не обойтись, возникает `ValueError`. В NumPy 1 `copy=False` означало «при необходимости».
- Функция, принимающая «массивоподобное», начинается с `np.asarray`: она работает и со списком, и с массивом. Если функция меняет данные, нужна явная копия.

## Скаляры NumPy и `0-d` массивы

```python
import numpy as np

a = np.array([3, 5])
x = a[0]
print(type(x), repr(x), x.item(), type(x.item()))
print(np.array(7).shape, np.array(7).ndim, np.array([7]).shape)
print(isinstance(x, int), isinstance(np.float64(1.5), float))

import json
try:
    json.dumps({"sold": x})
except TypeError as error:
    print(error)
print(json.dumps({"sold": x.item(), "days": a.tolist()}))
```

```text
<class 'numpy.int64'> np.int64(3) 3 <class 'int'>
() 0 (1,)
False True
Object of type int64 is not JSON serializable
{"sold": 3, "days": [3, 5]}
```

- Один элемент — это скаляр NumPy (`np.int64`), а не `int`. Он ведёт себя как число, но `int` не является.
- `np.float64` унаследован от `float`, поэтому с дробными несовместимость реже заметна.
- Стандартный `json` не знает `np.int64`. Значения переводят методом `item()`, массив — `tolist()`.
- `np.array(7)` имеет форму `()`: ноль осей, один элемент. Это не то же, что `np.array([7])` с формой `(1,)`.

## Подвох: строки разной длины

```python
import numpy as np

try:
    np.array([[1, 2, 3], [4, 5]])
except ValueError as error:
    print(error)

ragged = np.array([[1, 2, 3], [4, 5]], dtype=object)
print(ragged.shape, ragged.dtype, ragged * 2)
```

```text
setting an array element with a sequence. The requested array has an inhomogeneous shape after 1 dimensions. The detected shape was (2,) + inhomogeneous part.
(2,) object [list([1, 2, 3, 1, 2, 3]) list([4, 5, 4, 5])]
```

Неровные данные — ошибка, начиная с NumPy 1.24. С `dtype=object` массив получится, но хранит он ссылки на списки: умножение на 2 повторило списки, скорости и поэлементной арифметики нет. Такие данные дополняют до прямоугольника или хранят одним массивом с границами строк.

## Подвох: `empty`, истинность, пустой массив

```python
import numpy as np

a = np.empty(3)
print(a.shape, a.dtype)
a[:] = [1, 2, 3]
print(a)
try:
    bool(np.array([1, 2]))
except ValueError as error:
    print(error)
print(np.array([]).sum(), np.array([]).dtype)
```

```text
(3,) float64
[1. 2. 3.]
The truth value of an array with more than one element is ambiguous. Use a.any() or a.all()
0.0 float64
```

- `empty` не обнуляет память: до записи в ней что угодно, иногда и нули, из-за чего ошибка прячется в тестах.
- У массива нет общего «истинно/ложно»: нужен `any()` или `all()`.
- Сумма пустого массива — ноль, его тип — `float64`. А вот `max` пустого массива вызывает ошибку.

## Вопросы с собеседований

<details>
<summary>Почему NumPy быстрее цикла по списку?</summary>


Значения одного типа лежат подряд без отдельных объектов. Цикл выполняется в скомпилированном коде: нет проверки типов и создания объекта на каждый шаг, работают кеш процессора и SIMD-инструкции.


</details>

<details>
<summary>Всегда ли массив быстрее списка?</summary>


Нет. Каждый вызов NumPy имеет постоянные накладные расходы, поэтому на нескольких элементах список не хуже. Чтение массива по одному элементу в цикле Python медленнее списка: каждый раз создаётся скаляр.


</details>

<details>
<summary>Чем `np.array` отличается от `np.asarray`?</summary>


Первый по умолчанию копирует, второй возвращает тот же объект, если тип подходит.


</details>

<details>
<summary>Что изменилось в `copy=False` в NumPy 2?</summary>


Раньше — «копировать при необходимости», теперь — «не копировать никогда», иначе `ValueError`. Прежнее поведение — `copy=None` или `asarray`.


</details>

<details>
<summary>Чем `arange` отличается от `linspace`?</summary>


В первом задан шаг и правая граница не входит, во втором — число точек и граница входит. Для дробных надёжнее `linspace`.


</details>

<details>
<summary>`shape` равен `(5,)` и `(5, 1)`: в чём разница?</summary>


Первый массив одномерный, второй — таблица из пяти строк и одного столбца. Они по-разному совмещаются с другими массивами: это тема broadcasting.


</details>

<details>
<summary>Что такое `dtype=object`?</summary>


Массив ссылок на объекты Python. Операции вызывают методы объектов по одному: скорость и память — как у списка.


</details>

<details>
<summary>Почему `json.dumps` падает на значении из массива?</summary>


`np.int64` не наследует `int`. Помогают `item()` и `tolist()`.


</details>

<details>
<summary>Как эффективно собрать массив неизвестной длины?</summary>


Накопить список, или список кусков, и один раз вызвать `np.array` или `np.concatenate`.


</details>

<details>
<summary>Когда уместен `np.empty`?</summary>


Когда весь массив сразу будет перезаписан и время на обнуление заметно. В остальных случаях — `zeros`.


</details>

## Чек-лист code review

- Нет `np.append` и `np.concatenate` внутри цикла.
- Дробные шкалы построены через `linspace`.
- Тип указан явно там, где данные приходят извне.
- `empty` полностью заполняется до чтения.
- Публичные функции начинаются с `asarray` и не меняют вход без предупреждения.
- На границе с JSON и базой данных значения переводятся через `item()` или `tolist()`.

## Связанные материалы

- [NumPy за один модуль (pandas)](../../../pandas/modules/01-numpy-arrays/overview.ru.md)
- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Массивы и связные списки](../../../algorithms/modules/02-arrays-and-linked-lists/overview.ru.md)
- [Иерархия памяти и кеши](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)

## Источники

- [Array creation routines](https://numpy.org/doc/stable/reference/routines.array-creation.html)
- [The N-dimensional array](https://numpy.org/doc/stable/reference/arrays.ndarray.html)
- [Scalars](https://numpy.org/doc/stable/reference/arrays.scalars.html)
- [NumPy 2.0 migration guide](https://numpy.org/doc/stable/numpy_2_0_migration_guide.html)
