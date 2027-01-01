---
title: "02 · Индексация и срезы: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 02 · Индексация и срезы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Справочник: что можно писать в скобках

| Элемент индекса | Вид индексации | Действие с осью |
|---|---|---|
| целое `i` | базовая | убирает |
| срез `i:j:k` | базовая | сохраняет, меняет длину |
| `...` | базовая | заменяет недостающие `:` |
| `None` / `np.newaxis` | базовая | добавляет ось длины 1 |
| массив или список целых | расширенная (advanced) | заменяет формой этого массива |
| булев массив | расширенная | заменяет `k` своих осей одной |

Индекс только из базовых элементов даёт представление. Хотя бы один массив или список — и результат копируется.

| Функция | Для чего |
|---|---|
| `take(a, idx, axis, mode)` | выбор по оси; `mode="wrap"` и `"clip"` вместо ошибки за границей |
| `compress(mask, a, axis)` | выбор по маске вдоль оси |
| `take_along_axis`, `put_along_axis` | чтение и запись по результату `argsort`, `argmax` |
| `put`, `putmask`, `place`, `copyto(where=)` | запись по номерам и маске |
| `select`, `choose`, `piecewise` | выбор из нескольких вариантов |
| `nonzero`, `flatnonzero`, `argwhere` | номера ненулевых |
| `unravel_index`, `ravel_multi_index` | сквозной номер ↔ координаты |
| `diag_indices`, `triu_indices`, `tril_indices` | номера диагонали и треугольников |

## Правило формы при смешанной индексации

```python
import numpy as np

a = np.zeros((2, 3, 4, 5))
print(a[:, [0, 1], :, 0].shape)        # 0 is an index too: separated by a slice
print(a[:, [0, 1], [0, 1], :].shape)   # adjacent index arrays stay in place
print(a[[0, 1], :, [0, 1]].shape)      # separated: the result axis goes first
```

```text
(2, 2, 4)
(2, 2, 5)
(2, 3, 5)
```

Индексные массивы сначала совмещаются между собой по правилам broadcasting. Дальше важно их расположение. Если они стоят рядом, их общая форма встаёт на их место. Если между ними есть срез, она переносится **в начало** результата. Целое число рядом с индексным массивом считается таким же массивом, поэтому первая строка вывода начинается с 2. Чтобы не гадать, индексацию разбивают на два шага.

## Подвох: повторяющиеся номера

```python
import numpy as np

counts = np.zeros(3, dtype=np.int64)
products = np.array([0, 2, 2, 2])
counts[products] += 1
print(counts)

counts[:] = 0
np.add.at(counts, products, 1)
print(counts, np.bincount(products, minlength=3))
```

```text
[1 0 1]
[1 0 3] [1 0 3]
```

`counts[products] += 1` — это «прочитать, прибавить, записать». Чтение даёт три одинаковых нуля, запись трижды кладёт туда 1. Накопление выполняет `np.add.at`, а для подсчёта быстрее `bincount`.

## Подвох: две пары скобок и список из `True`

```python
import numpy as np

sold = np.array([3, 5, 0, 2])
sold[sold > 2][0] = 99           # writes to a temporary copy
print(sold)
sold[np.flatnonzero(sold > 2)[0]] = 99
print(sold)

grid = np.zeros((2, 2), dtype=np.int64)
grid[[True, False]] = 7          # a mask over the first axis
grid[1, [False, True]] = 9
print(grid)
```

```text
[3 5 0 2]
[99  5  0  2]
[[7 7]
 [0 9]]
```

- В `sold[sold > 2][0] = 99` первая пара скобок создала копию, вторая записала в неё.
- Список `[True, False]` — это маска, а не номера 1 и 0.

## Подвох: форма маски

```python
import numpy as np

sales = np.arange(6).reshape(2, 3)
print(sales[np.array([True, False])])
print(sales[:, np.array([True, False, True])])
try:
    sales[np.array([True, False, True])]
except IndexError as error:
    print(error)
print(sales[True].shape, sales[False].shape)
```

```text
[[0 1 2]]
[[0 2]
 [3 5]]
boolean index did not match indexed array along axis 0; size of axis is 2 but size of corresponding boolean axis is 3
(1, 2, 3) (0, 2, 3)
```

- Маска меньшей размерности применяется к первым осям, её длина должна совпасть с осью.
- `a[True]` и `a[False]` допустимы: это маска без осей. Она добавляет ось длины 1 или 0. Обычно это след ошибки вроде `a[a is None]`.

## Подвох: срез держит всю память

```python
import numpy as np

log = np.zeros(10_000_000)
tail = log[-3:]
print(tail.nbytes, tail.base.nbytes)
tail = log[-3:].copy()
print(tail.nbytes, tail.base)
```

```text
24 80000000
24 None
```

Три числа удерживают массив на 80 МБ: представление ссылается на владельца данных через `base`. Если большой массив больше не нужен, берут копию.

## Вопросы с собеседований

<details>
<summary>Чем базовая индексация отличается от расширенной?</summary>


Базовая — числа, срезы, `...`, `newaxis`: результат представление. Расширенная — массивы и маски: результат копия.


</details>

<details>
<summary>`a[1:3] = 0` и `a[[1, 2]] = 0`: меняют ли они `a`?</summary>


Оба меняют: слева от `=` вызывается запись в исходный массив. Различие только в том, что возвращает чтение.


</details>

<details>
<summary>Почему `a[mask] += 1` работает, хотя `a[mask]` — копия?</summary>


Python читает `a[mask]`, складывает и вызывает запись `a[mask] = результат`. Последний шаг меняет `a`.


</details>

<details>
<summary>Что вернёт `a[[0, 1], [1, 0]]`?</summary>


Два элемента: `a[0, 1]` и `a[1, 0]`. Блок из строк и столбцов даёт `np.ix_`.


</details>

<details>
<summary>Почему результат маски всегда одномерный?</summary>


Число `True` в строках разное, прямоугольник не гарантирован. Маска по одной оси форму остальных осей сохраняет.


</details>

<details>
<summary>Как заменить все отрицательные числа нулём?</summary>


На месте — `a[a < 0] = 0` или `np.maximum(a, 0, out=a)`, в новый массив — `np.where(a < 0, 0, a)` или `a.clip(min=0)`.


</details>

<details>
<summary>`counts[idx] += 1` считает неверно. Почему?</summary>


Повторы в `idx` не накапливаются. Нужен `np.add.at` или `np.bincount`.


</details>

<details>
<summary>Как по `argsort` упорядочить каждую строку?</summary>


`np.take_along_axis(a, order, axis=1)`. `a[order]` переставил бы строки целиком.


</details>

<details>
<summary>Что делает `...`?</summary>


Заменяет все пропущенные оси двоеточиями; может стоять один раз.


</details>

<details>
<summary>Как узнать, представление ли это?</summary>


`np.shares_memory(a, b)` отвечает точно. `b.base is not None` говорит, что `b` не владеет памятью, но не называет чьей.


</details>

## Чек-лист code review

- Функция не меняет переданный срез без явного договора.
- Нет записи через две пары скобок после маски или списка.
- Условия в скобках, соединены `&` и `|`, а не `and` и `or`.
- Накопление по повторяющимся номерам — через `add.at` или `bincount`.
- Долгоживущие маленькие срезы скопированы.
- В смешанной индексации форма результата проверена.

## Связанные материалы

- [01 · Массивы](../01-arrays/overview.ru.md)
- [Отбор и фильтрация в pandas](../../../pandas/modules/04-selecting-and-filtering/overview.ru.md)
- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)

## Источники

- [Arrays: indexing routines](https://numpy.org/doc/stable/reference/routines.indexing.html)
- [Combining advanced and basic indexing](https://numpy.org/doc/stable/user/basics.indexing.html#combining-advanced-and-basic-indexing)
- [numpy.ufunc.at](https://numpy.org/doc/stable/reference/generated/numpy.ufunc.at.html)
- [numpy.shares_memory](https://numpy.org/doc/stable/reference/generated/numpy.shares_memory.html)
