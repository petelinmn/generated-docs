---
title: "Упражнения: 04 · Broadcasting"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · Broadcasting

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Доли

**Задача:** для таблицы товары × дни посчитайте долю каждого дня в продажах товара и долю каждого товара в продажах дня. В один из дней продаж не было совсем.

<details>
<summary>Подсказка</summary>


Для строк нужен `keepdims=True`, для столбцов — нет. Нулевой знаменатель замените единицей.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 4, 0, 5], [7, 2, 0, 1]])
by_product = sales / sales.sum(axis=1, keepdims=True)
by_day = sales / np.maximum(sales.sum(axis=0), 1)
print(by_product)
print(by_day.round(2))
```

```text
[[0.3 0.5 0.  0.2]
 [0.1 0.4 0.  0.5]
 [0.7 0.2 0.  0.1]]
[[0.27 0.45 0.   0.25]
 [0.09 0.36 0.   0.62]
 [0.64 0.18 0.   0.12]]
```

`np.maximum(..., 1)` безопасен, потому что при нулевой сумме числитель тоже ноль.


</details>

## 2. Таблица умножения

**Задача:** получите таблицу умножения 5×5 без циклов.

<details>
<summary>Подсказка</summary>


Столбец на строку.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

product, day = np.arange(1, 6), np.arange(1, 6)
print(product[:, None] * day)
```

```text
[[ 1  2  3  4  5]
 [ 2  4  6  8 10]
 [ 3  6  9 12 15]
 [ 4  8 12 16 20]
 [ 5 10 15 20 25]]
```


</details>

## 3. Защита от перепутанной формы

**Задача:** напишите функцию, которая умножает строки таблицы на значения и отвергает всё, кроме формы «одно число на строку», даже если NumPy мог бы совместить.

<details>
<summary>Подсказка</summary>


Сравните `column.shape` с `(table.shape[0],)`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def check_column(table, column):
    table, column = np.asarray(table), np.asarray(column)
    if column.shape != (table.shape[0],):
        raise ValueError(f"expected one value per row: {(table.shape[0],)}, got {column.shape}")
    return table * column[:, None]

sales = np.ones((3, 3), dtype=np.int64)
print(check_column(sales, [1, 2, 3]))
try:
    check_column(sales, [[1], [2], [3]])
except ValueError as error:
    print(error)
```

```text
[[1 1 1]
 [2 2 2]
 [3 3 3]]
expected one value per row: (3,), got (3, 1)
```


</details>

## 4. Цветное изображение

**Задача:** изображение — массив «высота × ширина × 3 канала». Усильте каналы в 1.1, 1.0 и 0.5 раза, но только там, где маска «высота × ширина» истинна.

<details>
<summary>Подсказка</summary>


Маске не хватает последней оси: `mask[..., None]`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

image = np.array([[[200, 100, 50], [10, 20, 30]]], dtype=np.float64)   # height x width x channels
gain = np.array([1.1, 1.0, 0.5])
mask = np.array([[True, False]])
result = np.where(mask[..., None], image * gain, image)
print(result.round(1))
```

```text
[[[220. 100.  25.]
  [ 10.  20.  30.]]]
```


</details>
