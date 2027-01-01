---
title: "05 · Формы и объединение: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Формы и объединение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [индексация](../02-indexing/overview.ru.md), [операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Касса магазина отдаёт продажи одним длинным рядом: день за днём. Вопросы же звучат про недели, дни недели, месяцы. Данные менять не нужно, нужна другая разметка. После модуля читатель умеет:

- превратить ряд в таблицу и обратно;
- поменять строки и столбцы местами;
- склеить несколько массивов и разбить один на части.

## Модель: лента и линейки

Числа массива можно представить лентой. `reshape` не трогает ленту, а проводит на ней линейки: «каждые семь чисел — новая строка». Порядок чисел при чтении слева направо и сверху вниз остаётся прежним.

```mermaid
flowchart LR
  A["лента из 14 чисел<br/>1 2 3 … 14"] -->|"reshape(2, 7)"| B["1 … 7<br/>8 … 14"]
  B -->|"ravel()"| A
  B -->|"T"| C["7 строк × 2 столбца<br/>порядок ленты другой"]
```

## `reshape`: новая разметка

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9])
print(sold.reshape(2, 3))
print(sold.reshape(3, 2))
print(sold.reshape(2, -1).shape, sold.reshape(-1, 1).shape)
try:
    sold.reshape(4, 2)
except ValueError as error:
    print(error)
print(sold.reshape(2, 3).ravel())
```

```text
[[3 5 0]
 [2 4 9]]
[[3 5]
 [0 2]
 [4 9]]
(2, 3) (6, 1)
cannot reshape array of size 6 into shape (4,2)
[3 5 0 2 4 9]
```

- Одни и те же шесть чисел стали таблицами 2×3 и 3×2.
- Один размер можно не считать: `-1` означает «сколько получится».
- Размеры обязаны вместить все элементы: 4 × 2 = 8, а чисел шесть.
- `ravel()` вытягивает таблицу обратно в ряд.

Минимальный пример обзора показывает пользу: после `reshape(2, 7)` сумма по `axis=1` — это недели, по `axis=0` — дни недели.

## Транспонирование: поменять оси

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])   # products x days
print(sales.T)
print(sales.shape, sales.T.shape)
print(sales.reshape(4, 3))        # not the same thing
```

```text
[[3 1 7]
 [5 0 2]
 [0 4 2]
 [2 6 1]]
(3, 4) (4, 3)
[[3 5 0]
 [2 1 0]
 [4 6 7]
 [2 2 1]]
```

`.T` превращает строки в столбцы: первая строка результата — продажи всех товаров в день 0. Последний вывод — предостережение. `reshape(4, 3)` даёт такую же форму, но числа просто разложены по три: строка `3 5 0` — это три дня первого товара, а не три товара. Перестановка осей и новая разметка — разные действия.

## Склейка

```python
import numpy as np

week1 = np.array([[3, 5], [1, 0]])
week2 = np.array([[2, 4], [6, 2]])
print(np.concatenate([week1, week2], axis=1))      # more days
print(np.concatenate([week1, week2], axis=0))      # more rows
print(np.stack([week1, week2]).shape)              # a new axis: weeks

total = week1.sum(axis=1)
print(np.column_stack([week1, total]))
```

```text
[[3 5 2 4]
 [1 0 6 2]]
[[3 5]
 [1 0]
 [2 4]
 [6 2]]
(2, 2, 2)
[[3 5 8]
 [1 0 1]]
```

- `concatenate(..., axis=1)` продлил каждую строку: дней стало больше.
- `axis=0` добавил строки.
- `stack` положил таблицы стопкой: появилась третья ось — неделя.
- `column_stack` удобен, когда к таблице нужно приставить столбец из одномерного ряда.

Массивы передаются одним списком. Все размеры, кроме оси склейки, обязаны совпадать.

## Разбиение

```python
import numpy as np

year = np.arange(12)
print(np.split(year, 4))
first, rest = np.split(year, [3])
print(first, rest)
print([part.tolist() for part in np.array_split(year, 5)])
```

```text
[array([0, 1, 2]), array([3, 4, 5]), array([6, 7, 8]), array([ 9, 10, 11])]
[0 1 2] [ 3  4  5  6  7  8  9 10 11]
[[0, 1, 2], [3, 4, 5], [6, 7], [8, 9], [10, 11]]
```

`split` с числом делит на равные части, со списком — режет по указанным номерам. Если поровну не делится, `split` вызовет ошибку, а `array_split` сделает части почти равными.

## Когда использовать

**Подходит:** периоды фиксированной длины, пакеты данных для модели, изображения, итоги рядом с данными.

**Не подходит, лучше взять другое:**

- месяцы разной длины и пропущенные даты → [временные ряды pandas](../../../pandas/modules/08-time-series/overview.ru.md): `reshape` не знает дат и молча сдвинет дни;
- соединение по ключу товара → `merge`;
- добавление по одной строке → список и одна склейка в конце.

| Функция | Меняет данные | Меняет число осей |
|---|---|---|
| `reshape` | нет | может |
| `.T`, `transpose` | нет, только порядок осей | нет |
| `concatenate` | новый массив | нет |
| `stack` | новый массив | +1 |
| `split` | нет, срезы исходного | нет |

## Попробуйте сами

<details>
<summary>`a = np.arange(6).reshape(2, 3)`. Чем отличаются `a.T.ravel()` и `a.ravel()`?</summary>


```python
import numpy as np

a = np.arange(6).reshape(2, 3)
print(a.T.ravel())
print(a.ravel())
```

```text
[0 3 1 4 2 5]
[0 1 2 3 4 5]
```

После транспонирования чтение идёт по столбцам исходной таблицы.


</details>

<details>
<summary>Ряд из 30 дней: что даст `reshape(-1, 7)`?</summary>


Ошибку: 30 не делится на 7. Лишние дни отбрасывают явно: `a[:28].reshape(-1, 7)`.


</details>

<details>
<summary>Какую форму даст `np.concatenate([a, b], axis=0)` для `(2, 7)` и `(3, 7)`?</summary>


`(5, 7)`: продлилась первая ось, вторая совпадает.


</details>

## Ошибки новичка

- ❌ `reshape` вместо `.T` → ✅ `.T` меняет оси, `reshape` — разметку.
- ❌ `np.concatenate(a, b)` → ✅ `np.concatenate([a, b])`.
- ❌ Склейка в цикле → ✅ собрать список, склеить один раз.
- ❌ Раскладывать по неделям ряд, который начинается не с понедельника → ✅ сначала выровнять начало.

## Итоги

- `reshape` меняет разметку, порядок и количество чисел прежние.
- `.T` и `transpose` переставляют оси.
- `concatenate` продлевает ось, `stack` создаёт новую.
- `split` требует равных частей, `array_split` — нет.

**Дальше:** до сих пор числа просто помещались в массив. Что будет, если не поместятся, и какой тип выбрать, объясняет [модуль 06](../06-dtypes/overview.ru.md).

## Связанные материалы

- [04 · Broadcasting](../04-broadcasting/overview.ru.md)
- [Соединения и перестройка таблиц в pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)

## Источники

- [Array manipulation routines](https://numpy.org/doc/stable/reference/routines.array-manipulation.html)
- [numpy.reshape](https://numpy.org/doc/stable/reference/generated/numpy.reshape.html)
- [numpy.concatenate](https://numpy.org/doc/stable/reference/generated/numpy.concatenate.html)
