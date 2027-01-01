---
title: "02 · Индексация и срезы: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 02 · Индексация и срезы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Представление и копия

Срез не копирует данные. Он создаёт **представление** (view): новый объект-массив, который смотрит на ту же память. Маска и список номеров выбирают элементы вразброс, поэтому результат складывается в новую память — это **копия**.

```python
import numpy as np

sales = np.array([3, 5, 0, 2, 4])
part = sales[1:3]             # a view
part[0] = 100
print(sales)

chosen = sales[[1, 2]]        # a copy
chosen[0] = -1
print(sales)
print(np.shares_memory(sales, part), np.shares_memory(sales, chosen))

safe = sales[1:3].copy()
safe[:] = 0
print(sales)
```

```text
[  3 100   0   2   4]
[  3 100   0   2   4]
True False
[  3 100   0   2   4]
```

| Как получили | Чтение | Присваивание `a[...] = x` |
|---|---|---|
| число, срез, `...`, `newaxis` | представление | меняет исходный |
| маска, список номеров | копия | меняет исходный |
| `copy()` | копия | — |

Присваивание слева от `=` меняет исходный массив при любом способе. Разница видна, только когда часть сначала сохранили в переменную. Представление экономит память и время, но функция, которая правит полученный срез, незаметно портит чужие данные. Проверка — `np.shares_memory`.

## Список номеров и пары координат

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])
print(sales[[2, 0]])                    # rows in the given order
print(sales[[0, 1, 2], [1, 3, 0]])      # pairs: (0,1) (1,3) (2,0)
print(sales[np.ix_([0, 2], [1, 3])])    # every row with every column
```

```text
[[7 2 2 1]
 [3 5 0 2]]
[5 6 7]
[[5 2]
 [2 1]]
```

- Один список выбирает строки, причём в любом порядке и с повторами.
- Два списка читаются **парами**: первая строка с первым столбцом, вторая со вторым.
- Чтобы получить пересечение «эти строки × эти столбцы», нужен `np.ix_`.

## Номера по условию и `where`

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 0])
print(np.flatnonzero(sold == 0))
print(np.where(sold == 0, 1, sold))

sales = np.array([[3, 0], [0, 6]])
rows, columns = np.nonzero(sales == 0)
print(rows, columns)
print(np.argwhere(sales == 0))
```

```text
[2 4]
[3 5 1 2 1]
[0 1] [1 0]
[[0 1]
 [1 0]]
```

`np.where` с тремя аргументами — поэлементное «если — то — иначе», без изменения исходного. С одним аргументом это то же, что `nonzero`: массивы номеров по каждой оси. Для одномерного случая удобнее `flatnonzero`.

## Лучший день каждого товара

`argmax(axis=1)` даёт номер лучшего столбца в каждой строке. Сами значения берут парами «номер строки — номер столбца»:

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])
best = sales.argmax(axis=1)
print(best)
print(sales[np.arange(3), best])
print(np.take_along_axis(sales, best[:, None], axis=1).ravel())
```

```text
[1 3 0]
[5 6 7]
[5 6 7]
```

`take_along_axis` делает то же для любого числа осей: ему нужен массив номеров с тем же числом измерений.

## Добавить ось и пропустить оси

```python
import numpy as np

sold = np.array([3, 5, 0])
print(sold[:, np.newaxis].shape, sold[None, :].shape)
cube = np.zeros((2, 3, 4))
print(cube[..., 0].shape, cube[0, ...].shape, cube[:, None, :, 0].shape)
```

```text
(3, 1) (1, 3)
(2, 3) (3, 4) (2, 1, 3)
```

`np.newaxis` (это просто `None`) вставляет ось длины 1: так массив готовят к broadcasting. Многоточие `...` заменяет столько двоеточий, сколько не хватает.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| менять срез, полученный аргументом | портятся данные вызвавшего | `copy()` в начале функции |
| `a[[0, 2], [1, 3]]` вместо блока | два числа вместо таблицы | `a[np.ix_([0, 2], [1, 3])]` |
| `a[mask][0] = x` | запись в копию пропадёт | `a[np.flatnonzero(mask)[0]] = x` |
| хранить маленький срез большого массива | вся память остаётся занятой | `copy()` |

## Связанные материалы

- [01 · Массивы](../01-arrays/overview.ru.md)
- [Отбор и фильтрация в pandas](../../../pandas/modules/04-selecting-and-filtering/overview.ru.md)
- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)

## Источники

- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [Advanced indexing](https://numpy.org/doc/stable/user/basics.indexing.html#advanced-indexing)
- [numpy.ix_](https://numpy.org/doc/stable/reference/generated/numpy.ix_.html)
- [numpy.where](https://numpy.org/doc/stable/reference/generated/numpy.where.html)
