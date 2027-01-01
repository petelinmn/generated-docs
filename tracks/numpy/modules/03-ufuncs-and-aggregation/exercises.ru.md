---
title: "Упражнения: 03 · Операции и агрегаты"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Операции и агрегаты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Отчёт за неделю

**Задача:** для таблицы 3×7 выведите продажи каждого товара за неделю, средние продажи по дням и номер лучшего товара в каждый день.

<details>
<summary>Подсказка</summary>


Спросите себя, какая ось должна исчезнуть.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

sales = np.array([[3, 5, 0, 2, 4, 9, 7], [1, 0, 4, 6, 2, 3, 8], [7, 2, 2, 1, 0, 5, 5]])
print("week by product:", sales.sum(axis=1))
print("average per day:", sales.mean(axis=0).round(1))
print("best product of each day:", sales.argmax(axis=0))
```

```text
week by product: [30 24 22]
average per day: [3.7 2.3 2.  3.  2.  5.7 6.7]
best product of each day: [2 0 1 1 0 0 1]
```


</details>

## 2. Датчик с пропусками

**Задача:** посчитайте число пропусков и среднее по известным значениям, затем заполните пропуски этим средним.

<details>
<summary>Подсказка</summary>


`isnan`, `nanmean`, `where`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

t = np.array([21.5, np.nan, 19.0, np.nan, 22.5])
print(np.isnan(t).sum(), np.nanmean(t))
print(np.where(np.isnan(t), np.nanmean(t), t))
```

```text
2 21.0
[21.5 21.  19.  21.  22.5]
```


</details>

## 3. Конверсия

**Задача:** напишите `conversion(orders, visits)`: доля заказов от визитов, а где визитов не было — `nan`. Предупреждений быть не должно.

<details>
<summary>Подсказка</summary>


`np.divide` с `where` и `out`, заполненным `nan`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def conversion(orders, visits):
    orders = np.asarray(orders, dtype=np.float64)
    visits = np.asarray(visits, dtype=np.float64)
    result = np.full(np.broadcast_shapes(orders.shape, visits.shape), np.nan)
    return np.divide(orders, visits, out=result, where=visits > 0)

print(conversion([5, 0, 3], [100, 0, 20]))
```

```text
[0.05  nan 0.15]
```

`nan` честнее нуля: «неизвестно» не смешивается с «никто не купил».


</details>

## 4. Просадка баланса

**Задача:** по ряду балансов найдите для каждого дня падение относительно прошлого максимума и день наибольшего падения.

<details>
<summary>Подсказка</summary>


`np.maximum.accumulate`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

balance = np.array([100, 120, 90, 95, 130, 80])
peak = np.maximum.accumulate(balance)
drop = (peak - balance) / peak
print(peak)
print(drop.round(3), drop.argmax())
```

```text
[100 120 120 120 130 130]
[0.    0.    0.25  0.208 0.    0.385] 5
```


</details>
