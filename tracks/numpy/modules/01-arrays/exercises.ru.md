---
title: "Упражнения: 01 · Массивы"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Массивы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Склад

**Задача:** четыре товара, пять складов, на каждом по 10 штук; третий товар закончился везде. Создайте массив и выведите форму, число элементов, тип и объём данных.

<details>
<summary>Подсказка</summary>


`np.full` и присваивание целой строке.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

stock = np.full((4, 5), 10)
stock[2] = 0
print(stock)
print(stock.shape, stock.size, stock.dtype, stock.nbytes)
```

```text
[[10 10 10 10 10]
 [10 10 10 10 10]
 [ 0  0  0  0  0]
 [10 10 10 10 10]]
(4, 5) 20 int64 160
```

Тип целый, потому что заполнитель `10` — целое число.


</details>

## 2. Числа из текста

**Задача:** из файла пришли строки `["12", "7", "0", "31"]`. Получите массив `int32` и сумму.

<details>
<summary>Подсказка</summary>


Тип можно указать при создании.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

raw = ["12", "7", "0", "31"]
sold = np.array(raw, dtype=np.int32)
print(sold, sold.dtype, sold.sum())
```

```text
[12  7  0 31] int32 50
```

Строка вроде `"12 шт"` вызвала бы `ValueError`: данные проверяются сразу.


</details>

## 3. Шкала времени

**Задача:** магазин работает с 9 до 21. Постройте точки через каждые полчаса, включая обе границы.

<details>
<summary>Подсказка</summary>


Точек на одну больше, чем промежутков.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

hours = np.linspace(9, 21, 25)
print(hours[:4], hours[-1], hours[1] - hours[0])
```

```text
[ 9.   9.5 10.  10.5] 21.0 0.5
```

12 часов — это 24 промежутка и 25 точек.


</details>

## 4. Неровные строки

**Задача:** у товаров разное число дней с продажами: `[[3, 5, 2], [1], [4, 4]]`. Получите прямоугольный массив шириной 4, дополненный нулями.

<details>
<summary>Подсказка</summary>


Создайте нули нужной формы и записывайте строки в начало: `result[i, :len(row)]`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def to_matrix(rows, width):
    result = np.zeros((len(rows), width), dtype=np.int64)
    for i, row in enumerate(rows):
        result[i, :len(row)] = row
    return result

print(to_matrix([[3, 5, 2], [1], [4, 4]], width=4))
```

```text
[[3 5 2 0]
 [1 0 0 0]
 [4 4 0 0]]
```

Если ноль — настоящее значение, пропуски отмечают иначе: `np.nan` в дробном массиве.


</details>
