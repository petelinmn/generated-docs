---
title: "05 · Формы и объединение: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Формы и объединение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Когда `reshape` копирует

```python
import numpy as np

a = np.arange(6)
b = a.reshape(2, 3)
print(np.shares_memory(a, b), np.shares_memory(a, b.T), np.shares_memory(a, b.T.ravel()))
print(np.shares_memory(b, b.ravel()), np.shares_memory(b, b.flatten()))
try:
    b.T.reshape(6, copy=False)
except ValueError as error:
    print(error)
b[0, 0] = 99
print(a)
```

```text
True True False
True False
Unable to avoid creating a copy while reshaping.
[99  1  2  3  4  5]
```

- `reshape` и `.T` возвращают представление, если новую форму можно описать шагами по той же памяти.
- После транспонирования соседние по смыслу элементы лежат не подряд, поэтому `b.T.ravel()` вынужден скопировать.
- `ravel` копирует только при необходимости, `flatten` — всегда.
- `reshape(..., copy=False)` (NumPy 2.1+) требует представления и падает, если оно невозможно.

Полагаться на то, что результат `reshape` — представление или копия, нельзя: это зависит от истории массива. Если запись должна попасть в исходный, используют `copy=False`.

## Порядок C и F

```python
import numpy as np

a = np.arange(6).reshape(2, 3)
print(a.ravel(order="C"), a.ravel(order="F"))
print(np.arange(6).reshape(2, 3, order="F"))
```

```text
[0 1 2 3 4 5] [0 3 1 4 2 5]
[[0 2 4]
 [1 3 5]]
```

`order="C"` читает и заполняет по строкам, `"F"` — по столбцам (как Fortran, MATLAB, R), `"A"` — так, как лежит в памяти, если это F. Параметр задаёт порядок **чтения индексов**, а не только размещение.

## Справочник

| Группа | Функции |
|---|---|
| форма | `reshape`, `ravel`, `flatten`, `resize`, `squeeze`, `expand_dims`, `atleast_1d/2d/3d` |
| оси | `transpose`, `permute_dims`, `swapaxes`, `moveaxis`, `rollaxis`, `.T`, `.mT`, `matrix_transpose` |
| склейка | `concatenate` (`concat`), `stack`, `vstack`, `hstack`, `dstack`, `column_stack`, `block` |
| разбиение | `split`, `array_split`, `hsplit`, `vsplit`, `dsplit`, `unstack` |
| повтор и дополнение | `repeat`, `tile`, `pad` |
| порядок элементов | `flip`, `fliplr`, `flipud`, `roll`, `rot90` |
| изменение состава | `delete`, `insert`, `append`, `trim_zeros`, `unique` |

`concatenate` принимает `axis=None` (вытянуть всё в ряд), `out`, `dtype`, `casting`. `delete`, `insert` и `append` каждый раз создают новый массив.

```python
import numpy as np

a, b = np.ones((2, 2), dtype=np.int64), np.zeros((2, 1), dtype=np.int64)
print(np.block([[a, b], [b.T, 7]]))
merged = np.concatenate([np.array([1, 2]), np.array([0.5])])
print(merged, merged.dtype)
out = np.empty(3, dtype=np.int64)
np.concatenate([[1, 2], [3]], out=out)
print(out)
```

```text
[[1 1 0]
 [1 1 0]
 [0 0 7]]
[1.  2.  0.5] float64
[1 2 3]
```

Тип результата склейки — общий для всех частей: один дробный массив делает дробным итог.

## Подвох: каналы изображения

```python
import numpy as np

image = np.arange(12).reshape(2, 2, 3)               # height x width x channels
wrong = image.reshape(3, 2, 2)                       # mixes the channels
right = image.transpose(2, 0, 1)                     # channels x height x width
print(wrong[0].tolist(), right[0].tolist())
print(image[..., 0].tolist())
```

```text
[[0, 1], [2, 3]] [[0, 3], [6, 9]]
[[0, 3], [6, 9]]
```

Нужно превратить «высота × ширина × каналы» в «каналы × высота × ширина». `reshape` дал правильную форму и неправильные данные: первый «канал» собран из соседних чисел разных каналов. Правильный ответ даёт `transpose(2, 0, 1)`, он совпадает с `image[..., 0]`.

## Подвох: две функции `resize`

```python
import numpy as np

print(np.resize(np.array([1, 2, 3]), 5))             # repeats the data
a = np.array([1, 2, 3])
a.resize(5, refcheck=False)                          # fills with zeros, in place
print(a)
```

```text
[1 2 3 1 2]
[1 2 3 0 0]
```

Функция повторяет данные до нужной длины, метод меняет массив на месте и дополняет нулями. Обычно вместо обоих нужен `pad` или новый массив.

## Вопросы с собеседований

<details>
<summary>Чем `reshape` отличается от `transpose`?</summary>


`reshape` сохраняет порядок элементов при чтении и меняет размеры, `transpose` меняет порядок осей, то есть порядок чтения.


</details>

<details>
<summary>Копирует ли `reshape` данные?</summary>


Обычно нет. Копирует, если новую форму нельзя выразить шагами, например после транспонирования.


</details>

<details>
<summary>`ravel` и `flatten`?</summary>


Первый — представление, когда возможно; второй всегда копия.


</details>

<details>
<summary>Что значит `-1` в `reshape`?</summary>


Размер вычисляется из общего числа элементов; допустим только один.


</details>

<details>
<summary>Чем `stack` отличается от `concatenate`?</summary>


`stack` добавляет новую ось, и формы должны совпадать полностью; `concatenate` продлевает существующую.


</details>

<details>
<summary>Как склеить тысячу файлов?</summary>


Прочитать каждый в список массивов и один раз вызвать `concatenate`. Если размеры известны — заранее создать результат и заполнять срезы.


</details>

<details>
<summary>Что делает `a.T` с одномерным массивом?</summary>


Ничего: ось одна. Для столбца нужен `a[:, None]`.


</details>

<details>
<summary>Как усреднить изображение по блокам 2×2?</summary>


`image.reshape(h//2, 2, w//2, 2).mean(axis=(1, 3))`.


</details>

<details>
<summary>Чем отличаются порядки C и F?</summary>


В C подряд лежат элементы строки, в F — столбца. Это влияет на скорость обхода и на результат `ravel` и `reshape` с этим параметром.


</details>

<details>
<summary>Безопасно ли писать в результат `reshape`?</summary>


Только если известно, что это представление: `copy=False` или `shares_memory`. Иначе запись может уйти в копию.


</details>

## Чек-лист code review

- Порядок осей описан в комментарии или в имени.
- `reshape` не используется для перестановки осей.
- Склейка вынесена из цикла.
- Отброшенный хвост при раскладке по периодам посчитан и замечен.
- `squeeze` вызван с осью.
- Запись в результат `reshape` не полагается на удачу.

## Связанные материалы

- [04 · Broadcasting](../04-broadcasting/overview.ru.md)
- [Соединения и перестройка таблиц в pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)

## Источники

- [Array manipulation routines](https://numpy.org/doc/stable/reference/routines.array-manipulation.html)
- [numpy.ravel](https://numpy.org/doc/stable/reference/generated/numpy.ravel.html)
- [numpy.resize](https://numpy.org/doc/stable/reference/generated/numpy.resize.html)
- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
