---
title: "04 · Broadcasting: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 04 · Broadcasting: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Как повторить данные без копии

Адрес элемента вычисляется по шагам (strides): на сколько байтов сдвинуться по каждой оси. У растянутой оси шаг равен **нулю**: номер строки растёт, а адрес остаётся прежним.

```python
import numpy as np

row = np.array([1, 2, 3], dtype=np.int64)
big = np.broadcast_to(row, (1_000_000, 3))
print(big.shape, big.strides, row.nbytes, big.nbytes)
print(np.shares_memory(big, row), big.flags.writeable)
try:
    big[0, 0] = 5
except ValueError as error:
    print(error)
```

```text
(1000000, 3) (0, 8) 24 24000000
True False
assignment destination is read-only
```

Миллион строк хранится в 24 байтах. `nbytes` считает размер так, будто данные есть. Такой массив доступен только для чтения: запись в одну «ячейку» изменила бы миллион.

## Алгоритм

1. Дополнить короткие формы единицами слева.
2. Для каждой оси взять размер: если один из них 1 — другой; если не равны — ошибка. Размер 0 совместим с 0 и 1.
3. У растянутых осей поставить шаг 0.
4. Пройти общий набор координат итератором `nditer`, переставив оси так, чтобы внутренний цикл был самым длинным и непрерывным.

## Справочник

| Средство | Для чего |
|---|---|
| `np.broadcast_shapes(*shapes)` | форма результата без данных |
| `np.broadcast_to(a, shape)` | представление нужной формы, только чтение |
| `np.broadcast_arrays(*arrays)` | привести несколько массивов к общей форме |
| `np.expand_dims(a, axis)`, `np.newaxis` | добавить оси длиной 1 |
| `np.squeeze(a, axis)` | убрать оси длиной 1 |
| `np.ogrid`, `meshgrid(sparse=True)` | координаты столбцом и строкой |
| `np.mgrid`, `meshgrid` | полные координатные сетки |

```python
import numpy as np

x, y = np.meshgrid(np.arange(3), np.arange(2))
print(x.shape, y.shape)
x, y = np.ogrid[0:2, 0:3]
print(x.shape, y.shape, (x * 10 + y).tolist())
for name, arrays in {"b": np.broadcast_arrays(np.arange(3), np.zeros((2, 1)))}.items():
    print(name, [a.shape for a in arrays])
```

```text
(2, 3) (2, 3)
(2, 1) (1, 3) [[0, 1, 2], [10, 11, 12]]
b [(2, 3), (2, 3)]
```

## Присваивание и операции на месте

```python
import numpy as np

row = np.zeros(3)
table = np.ones((2, 3))
try:
    row += table
except ValueError as error:
    print(error)
table += row                     # the target is not stretched, the operand is
print(table.shape)

a = np.arange(3)
b = np.zeros((2, 3), dtype=np.int64)
b[:] = a                         # assignment broadcasts too
print(b)
```

```text
non-broadcastable output operand with shape (3,) doesn't match the broadcast shape (2,3)
(2, 3)
[[0 1 2]
 [0 1 2]]
```

Приёмник не растягивается никогда: `(3,) += (2, 3)` — ошибка. Источник растягивается как обычно.

## Обобщённые функции

Умножение матриц, `inv`, `solve` работают с последними осями, а остальные совмещают по правилам broadcasting. Это описывает **сигнатура**:

```python
import numpy as np

print(np.matmul.signature, np.linalg.inv(np.stack([np.eye(2), 2 * np.eye(2)])).shape)
a = np.ones((5, 2, 3))
b = np.ones((3, 4))
print((a @ b).shape)                                 # the stack axis is broadcast
mean_by_row = np.vectorize(lambda row: row.max() - row.min(), signature="(n)->()")
print(mean_by_row(np.array([[1, 5, 2], [7, 7, 9]])))
```

```text
(n?,k),(k,m?)->(n?,m?) (2, 2, 2)
(5, 2, 4)
[4 2]
```

`(n?,k),(k,m?)->(n?,m?)` означает: две последние оси — матрицы, знак вопроса — ось может отсутствовать. Пачка из пяти матриц умножилась на одну общую.

## Подвох: ошибка без сообщения

```python
import numpy as np

fact = np.array([3, 5, 2])             # (3,)
plan = np.array([[4], [5], [1]])       # (3, 1), for example from a table column
error = fact - plan
print(error.shape, (error ** 2).mean().round(2))
print(((fact - plan.ravel()) ** 2).mean().round(2))

square = np.arange(9).reshape(3, 3)
print(square - square.mean(axis=1))                  # the axis is wrong, no error
print(square - square.mean(axis=1, keepdims=True))
```

```text
(3, 3) 4.44
0.67
[[-1. -3. -5.]
 [ 2.  0. -2.]
 [ 5.  3.  1.]]
[[-1.  0.  1.]
 [-1.  0.  1.]
 [-1.  0.  1.]]
```

- Ряд `(3,)` минус столбец `(3, 1)` дал таблицу 3×3, и среднее квадратов посчитано по девяти числам. Такое случается, когда один массив пришёл из столбца таблицы, а второй — из модели.
- В квадратной таблице среднее по строкам без `keepdims` вычлось по столбцам.

Защита — проверка форм на входе функции: `assert fact.shape == plan.shape`.

## Вопросы с собеседований

<details>
<summary>Сформулируйте правило broadcasting.</summary>


Формы выравниваются справа, недостающие оси равны 1. По каждой оси размеры равны или один из них 1. Размер результата — наибольший.


</details>

<details>
<summary>Копируются ли данные?</summary>


Операнды — нет: у растянутых осей шаг 0. Результат операции — новый массив полного размера.


</details>

<details>
<summary>Форма результата `(8, 1, 6, 1)` и `(7, 1, 5)`?</summary>


`(8, 7, 6, 5)`.


</details>

<details>
<summary>Почему `(3, 4)` и `(3,)` несовместимы, хотя строк три?</summary>


Сравниваются последние оси: 4 и 3.


</details>

<details>
<summary>Как вычесть среднее каждой строки?</summary>


`a - a.mean(axis=1, keepdims=True)`.


</details>

<details>
<summary>Чем опасны формы `(n,)` и `(n, 1)` вместе?</summary>


Результат — таблица n×n без ошибки: неверный ответ и n² памяти.


</details>

<details>
<summary>Почему `broadcast_to` возвращает массив только для чтения?</summary>


Многие ячейки указывают на один адрес, запись была бы неоднозначной.


</details>

<details>
<summary>Как посчитать попарные расстояния и чем это ограничено?</summary>


`a[:, None] - b[None]`, сумма квадратов по последней оси. Память растёт как n·m·d; дальше — блоки, формула через `a @ b.T` или `cdist`.


</details>

<details>
<summary>Отличается ли broadcasting в PyTorch?</summary>


Правило то же. Различаются отдельные детали, например предупреждения и операции на месте.


</details>

<details>
<summary>Чем `ogrid` экономнее `mgrid`?</summary>


`ogrid` хранит строку и столбец, полная сетка возникает только в результате операции.


</details>

## Чек-лист code review

- Ориентация задана явно: `[:, None]` или `keepdims=True`.
- В функциях проверяются формы входа, а не только размеры.
- Оценён размер промежуточного результата при попарных операциях.
- Нет `tile` и `repeat` там, где хватает broadcasting.
- В тестах таблицы не квадратные: перепутанная ось сразу видна.

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Подготовка данных](../../../machine-learning/modules/03-data-preparation/overview.ru.md)
- [Соединения и перестройка таблиц в pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md)

## Источники

- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [numpy.broadcast_to](https://numpy.org/doc/stable/reference/generated/numpy.broadcast_to.html)
- [Generalized universal function API](https://numpy.org/doc/stable/reference/c-api/generalized-ufuncs.html)
- [Iterating over arrays](https://numpy.org/doc/stable/reference/arrays.nditer.html)
