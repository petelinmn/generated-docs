---
title: "Упражнения: 05 · Формы и объединение"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Формы и объединение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Почасовые данные

**Задача:** ряд из 48 почасовых значений. Получите суммы по дням и средние по шестичасовым отрезкам.

<details>
<summary>Подсказка</summary>


Разложите по 24 и по 6.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

hours = np.arange(48)                # two days of hourly data
day = hours.reshape(-1, 24)
print(day.shape, day.sum(axis=1))
print(hours.reshape(-1, 6).mean(axis=1))
```

```text
(2, 24) [276 852]
[ 2.5  8.5 14.5 20.5 26.5 32.5 38.5 44.5]
```


</details>

## 2. Итоги рядом с данными

**Задача:** добавьте к таблице товаров строку «итого по дням» и столбец «итого по товарам», включая общий итог в углу.

<details>
<summary>Подсказка</summary>


Сначала строка через `vstack`, затем столбец по расширенной таблице.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

sales = np.array([[3, 5], [1, 0], [7, 2]])
with_days = np.vstack([sales, sales.sum(axis=0)])
with_total = np.column_stack([with_days, with_days.sum(axis=1)])
print(with_total)
```

```text
[[ 3  5  8]
 [ 1  0  1]
 [ 7  2  9]
 [11  7 18]]
```


</details>

## 3. Уменьшение изображения

**Задача:** замените каждый блок `size × size` его средним.

<details>
<summary>Подсказка</summary>


Разложите каждую ось на две: `(h/size, size, w/size, size)`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def blocks_mean(image, size):
    h, w = image.shape
    if h % size or w % size:
        raise ValueError("the size must divide both sides")
    return image.reshape(h // size, size, w // size, size).mean(axis=(1, 3))

image = np.arange(16).reshape(4, 4)
print(image)
print(blocks_mean(image, 2))
```

```text
[[ 0  1  2  3]
 [ 4  5  6  7]
 [ 8  9 10 11]
 [12 13 14 15]]
[[ 2.5  4.5]
 [10.5 12.5]]
```

Среднее берётся по двум «внутренним» осям.


</details>

## 4. Пакеты

**Задача:** разбейте данные на пакеты по 4 элемента; последний может быть короче.

<details>
<summary>Подсказка</summary>


`np.split` принимает список границ.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def batches(data, size):
    return np.split(data, range(size, len(data), size))

for part in batches(np.arange(10), 4):
    print(part)
```

```text
[0 1 2 3]
[4 5 6 7]
[8 9]
```


</details>
