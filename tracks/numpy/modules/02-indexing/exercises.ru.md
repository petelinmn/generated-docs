---
title: "Упражнения: 02 · Индексация и срезы"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · Индексация и срезы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Части таблицы

**Задача:** из таблицы 3×7 (товары × дни) получите рабочие дни (первые пять столбцов) и продажи последнего товара в обратном порядке.

<details>
<summary>Подсказка</summary>


Срез по второй оси; отрицательный номер и шаг −1.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

sales = np.arange(21).reshape(3, 7)
print(sales[:, :5])        # working days
print(sales[-1, ::-1])     # the last product, from the end
```

```text
[[ 0  1  2  3  4]
 [ 7  8  9 10 11]
 [14 15 16 17 18]]
[20 19 18 17 16 15 14]
```


</details>

## 2. Товары в наличии

**Задача:** выведите названия товаров дешевле 300, которые есть на складе. Затем обнулите цену отсутствующих.

<details>
<summary>Подсказка</summary>


Две маски через `&`; присваивание по маске.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

price = np.array([250, 90, 400, 120])
stock = np.array([3, 0, 8, 1])
names = np.array(["tea", "cup", "pot", "spoon"])

print(names[(stock > 0) & (price < 300)])
price[stock == 0] = 0
print(price)
```

```text
['tea' 'spoon']
[250   0 400 120]
```


</details>

## 3. Рейтинг

**Задача:** упорядочите названия и продажи по убыванию продаж и выведите два лучших товара.

<details>
<summary>Подсказка</summary>


`argsort` возвращает номера; один массив номеров применяется к обоим массивам.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

names = np.array(["tea", "cup", "pot", "spoon"])
sold = np.array([30, 12, 7, 45])
order = np.argsort(-sold)
print(names[order], sold[order])
print(names[order[:2]])
```

```text
['spoon' 'tea' 'cup' 'pot'] [45 30 12  7]
['spoon' 'tea']
```

Минус меняет порядок на убывающий. Для беззнаковых типов так делать нельзя: берут `np.argsort(sold)[::-1]`.


</details>

## 4. Безопасная очистка

**Задача:** напишите `clean(values, limit)`: значения больше предела заменяются пределом, вход не меняется.

<details>
<summary>Подсказка</summary>


`np.array` копирует по умолчанию, `np.asarray` — нет.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def clean(values, limit):
    result = np.array(values)      # always a copy
    result[result > limit] = limit
    return result

raw = np.array([3, 500, 7])
print(clean(raw, 100), raw)
```

```text
[  3 100   7] [  3 500   7]
```

Короче: `np.minimum(values, limit)` сразу возвращает новый массив.


</details>
