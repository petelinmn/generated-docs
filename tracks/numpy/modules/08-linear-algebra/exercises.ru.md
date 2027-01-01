---
title: "Упражнения: 08 · Линейная алгебра"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 08 · Линейная алгебра

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Закупка ингредиентов

**Задача:** известен расход муки и сахара на три вида выпечки и заказ на них. Сколько нужно каждого ингредиента?

<details>
<summary>Подсказка</summary>


Количество (3,) слева, рецепты (3, 2) справа.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

recipe = np.array([[200, 50], [100, 0], [0, 30]])      # product x (flour, sugar), grams
order = np.array([3, 5, 2])                            # how many of each product
print(order @ recipe)
```

```text
[1100  210]
```


</details>

## 2. Цены билетов

**Задача:** за три вечера известны проданные взрослые, детские и студенческие билеты и выручка 5850, 6600 и 8300. Найдите цены.

<details>
<summary>Подсказка</summary>


Три уравнения, три неизвестных.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

# adults, children and students: three evenings of a cinema
tickets = np.array([[10, 5, 2], [4, 8, 10], [20, 0, 1]])
revenue = np.array([5850, 6600, 8300])
price = np.linalg.solve(tickets, revenue)
print(price)
```

```text
[400. 250. 300.]
```


</details>

## 3. Кривая

**Задача:** напишите `fit(x, y, degree)`, которая подбирает многочлен методом наименьших квадратов.

<details>
<summary>Подсказка</summary>


Столбцы матрицы — степени x: `np.vander(..., increasing=True)`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def fit(x, y, degree):
    design = np.vander(x, degree + 1, increasing=True)
    return np.linalg.lstsq(design, y)[0]

x = np.array([0.0, 1, 2, 3, 4])
y = 2 + 3 * x - 0.5 * x**2
print(fit(x, y, 2).round(6))
```

```text
[ 2.   3.  -0.5]
```

Коэффициенты исходной кривой восстановлены: 2, 3 и −0,5.


</details>

## 4. Записи `einsum`

**Задача:** запишите через `einsum` умножение матриц, сумму по столбцам, сумму квадратов всех элементов и внешнее произведение; проверьте обычными функциями.

<details>
<summary>Подсказка</summary>


Пропавшая после стрелки буква суммируется; пустая правая часть — сумма всего.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

a = np.arange(6).reshape(2, 3)
b = np.arange(12).reshape(3, 4)
checks = [
    (np.einsum("ij,jk->ik", a, b), a @ b),
    (np.einsum("ij->j", a), a.sum(axis=0)),
    (np.einsum("ij,ij->", a, a), (a * a).sum()),
    (np.einsum("i,j->ij", a[0], b[0]), np.outer(a[0], b[0])),
]
print(all(np.array_equal(left, right) for left, right in checks))
```

```text
True
```


</details>
