---
title: "10 · Устройство массива: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 10 · Устройство массива: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Что хранит `ndarray`

| Поле | Смысл |
|---|---|
| `data` | адрес первого элемента (не обязательно начала буфера) |
| `dtype` | тип и порядок байтов |
| `shape`, `strides`, `ndim` | форма и шаги в байтах |
| `base` | объект, которому принадлежит память, или `None` |
| `flags` | свойства: непрерывность, запись, владение |

Адрес элемента: `data + Σ индексᵢ · strideᵢ`. У `a[::-1]` адрес `data` указывает на последнюю строку, а шаг отрицателен.

```python
import numpy as np

a = np.arange(6).reshape(2, 3)
print(a.flags)
print(a.T.flags.owndata, a.T.base is not None)
constant = np.arange(3)
constant.flags.writeable = False
try:
    constant[0] = 9
except ValueError as error:
    print(error)
```

```text
  C_CONTIGUOUS : True
  F_CONTIGUOUS : False
  OWNDATA : False
  WRITEABLE : True
  ALIGNED : True
  WRITEBACKIFCOPY : False

False True
assignment destination is read-only
```

| Флаг | Значение |
|---|---|
| `C_CONTIGUOUS`, `F_CONTIGUOUS` | данные непрерывны в порядке C или F |
| `OWNDATA` | массив сам владеет памятью |
| `WRITEABLE` | запись разрешена; `False` защищает константы |
| `ALIGNED` | адреса кратны размеру, который нужен процессору |
| `WRITEBACKIFCOPY` | служебный: изменения вернутся в исходный массив |

Здесь `OWNDATA` равен `False`: `a` — представление безымянного результата `arange`.

## `as_strided`: шаги вручную

```python
import numpy as np
from numpy.lib.stride_tricks import as_strided

a = np.arange(5, dtype=np.int64)
windows = as_strided(a, shape=(3, 3), strides=(8, 8), writeable=False)
print(windows.tolist())

shared = as_strided(a, shape=(3, 3), strides=(8, 8))
shared[0, 2] = 100                                 # one number, three cells
print(shared.tolist(), a)
```

```text
[[0, 1, 2], [1, 2, 3], [2, 3, 4]]
[[0, 1, 100], [1, 100, 3], [100, 3, 4]] [  0   1 100   3   4]
```

Одно число видно в трёх клетках, поэтому запись в одну меняет три. Границы не проверяются: неверная форма прочитает чужую память или обрушит процесс. Почти всегда хватает `sliding_window_view` и `broadcast_to`.

## Обмен памятью без копий

```python
import numpy as np

raw = bytearray(8)
numbers = np.frombuffer(raw, dtype=np.int32)
numbers[0] = 258
print(raw.hex(" "), memoryview(numbers).format)

class Box:
    def __init__(self, array):
        self.array = array
        self.__array_interface__ = array.__array_interface__

source = np.arange(3)
view = np.asarray(Box(source))
view[0] = 7
print(source)
```

```text
02 01 00 00 00 00 00 00 l
[7 1 2]
```

`bytearray` и массив делят одни байты: 258 = 0x0102, младший байт записан первым. Любой объект с протоколом буфера, `__array_interface__` или `__array__` превращается в массив через `np.asarray` — так NumPy делит память с другими библиотеками. Новый обмен между библиотеками идёт через DLPack (`np.from_dlpack`).

## Подвохи

```python
import numpy as np

a = np.arange(6).reshape(2, 3)
try:
    np.reshape(a.T, 6, copy=False)
except ValueError as error:
    print(error)
flat = a.T.ravel()
flat[0] = 99
print(a[0, 0], "ravel made a copy")
print(a.T.copy().flags.c_contiguous, a.T.copy(order="K").flags.c_contiguous)
print(np.copy(a.T).flags.c_contiguous)

row = np.ones((1, 5))
print(row.flags.c_contiguous, row.flags.f_contiguous)
```

```text
Unable to avoid creating a copy while reshaping.
0 ravel made a copy
True False
False
True True
```

- `reshape` копирует молча, когда шагами обойтись нельзя; `copy=False` превращает это в ошибку.
- `ravel` иногда возвращает представление, иногда копию — писать в результат ненадёжно.
- Метод `a.copy()` по умолчанию делает порядок C, функция `np.copy(a)` сохраняет исходный.
- Таблица из одной строки непрерывна в обоих порядках сразу.

Память под данные NumPy выделяет через `malloc`/`calloc`. `np.zeros` для большого массива почти мгновенен: система отдаёт страницы по мере записи. `tracemalloc` эти выделения видит.

## Вопросы с собеседований

<details>
<summary>Почему транспонирование — O(1)?</summary>


Меняются местами форма и шаги в описании, данные не двигаются.


</details>

<details>
<summary>Что такое strides?</summary>


Число байтов до следующего элемента по каждой оси.


</details>

<details>
<summary>Когда `reshape` копирует?</summary>


Когда новая форма не выражается постоянными шагами по имеющейся памяти, например после `T`.


</details>

<details>
<summary>Чем `ravel` отличается от `flatten`?</summary>


`flatten` всегда копирует, `ravel` — только при необходимости.


</details>

<details>
<summary>Почему список индексов даёт копию, а срез — нет?</summary>


Произвольный набор индексов нельзя описать одним шагом.


</details>

<details>
<summary>Почему обход по столбцам медленный?</summary>


В порядке C соседние элементы столбца далеко друг от друга, и из каждой строки кэша используется одно число.


</details>

<details>
<summary>После `del big` память не освободилась. Почему?</summary>


Осталось представление, его `base` ссылается на буфер.


</details>

<details>
<summary>Как передать массив в C-функцию?</summary>


Сделать непрерывным нужного типа: `np.ascontiguousarray(a, dtype=...)`, передать `a.ctypes.data` и размеры. Следить, чтобы массив жил до конца вызова.


</details>

<details>
<summary>Чем опасен `as_strided`?</summary>


Нет проверки границ, а несколько элементов могут указывать на одну ячейку.


</details>

<details>
<summary>Что означает нулевой шаг?</summary>


Ось повторяет одни и те же данные: результат broadcasting.


</details>

## Чек-лист code review

- Функция не меняет входной массив без предупреждения.
- Нужные надолго кусочки больших массивов скопированы.
- Обход идёт вдоль памяти или через `axis`.
- В `ravel()` и `reshape()` не пишут в расчёте на исходный массив.
- `as_strided` заменён безопасным аналогом или закрыт на запись.
- Перед вызовом C обеспечены непрерывность и тип.

## Связанные материалы

- [02 · Индексация](../02-indexing/overview.ru.md)
- [05 · Формы и объединение](../05-reshaping/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)

## Источники

- [The N-dimensional array: внутреннее устройство](https://numpy.org/doc/stable/reference/arrays.ndarray.html)
- [ndarray.flags](https://numpy.org/doc/stable/reference/generated/numpy.ndarray.flags.html)
- [as_strided](https://numpy.org/doc/stable/reference/generated/numpy.lib.stride_tricks.as_strided.html)
- [The array interface protocol](https://numpy.org/doc/stable/reference/arrays.interface.html)
