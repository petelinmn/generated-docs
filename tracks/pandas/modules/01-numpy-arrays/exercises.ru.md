---
title: "Упражнения: 01 · Массивы NumPy"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 01 · Массивы NumPy

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Выручка

**Задача:** цены `[500, 400, 900]`, количества `[3, 0, 2]`: общая выручка и товары без продаж.

<details>
<summary>Подсказка</summary>


Поэлементное умножение и маска `qty == 0`.


</details>

<details>
<summary>Решение</summary>


```python
prices = np.array([500, 400, 900])
qty = np.array([3, 0, 2])
print((prices * qty).sum())        # 3300
print(np.flatnonzero(qty == 0))    # [1]
```


</details>

## 2. Доли и стандартизация

**Задача:** для матрицы продаж посчитайте долю каждой недели внутри товара и z-оценку по столбцам.

<details>
<summary>Подсказка</summary>


`keepdims=True` сохраняет форму для broadcasting.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

sales = np.array([[10, 20, 30], [5, 5, 10]])
share = sales / sales.sum(axis=1, keepdims=True)
print(share.round(2))
z = (sales - sales.mean(axis=0)) / sales.std(axis=0)
print(z)
```

```text
[[0.17 0.33 0.5 ]
 [0.25 0.25 0.5 ]]
[[ 1.  1.  1.]
 [-1. -1. -1.]]
```


</details>

## 3. Категории остатка

**Задача:** по массиву остатков получить `out`, `low` (меньше 5), `ok`.

<details>
<summary>Подсказка</summary>


`np.select`.


</details>

<details>
<summary>Решение</summary>


```python
np.select([stock == 0, stock < 5], ["out", "low"], default="ok")
```

Порядок условий важен: берётся первое истинное.


</details>

## 4. Три лучших

**Задача:** индексы трёх самых продаваемых товаров по убыванию.

<details>
<summary>Подсказка</summary>


`argsort` и срез с конца.


</details>

<details>
<summary>Решение</summary>


```python
top3 = np.argsort(qty)[::-1][:3]
```


</details>
