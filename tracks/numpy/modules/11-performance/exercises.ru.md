---
title: "Упражнения: 11 · Производительность"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 11 · Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Уровень покупателя

**Задача:** без цикла присвойте покупателям уровни: от 1000 — gold, от 300 — silver, остальным — basic.

<details>
<summary>Подсказка</summary>


`np.select` проверяет условия по порядку.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def grade(amount):
    return np.select([amount >= 1000, amount >= 300], ["gold", "silver"], default="basic")

print(grade(np.array([50, 300, 1200, 999])))
```

```text
['basic' 'silver' 'gold' 'silver']
```


</details>

## 2. Таблица «день × товар»

**Задача:** по спискам дней и товаров каждой продажи постройте таблицу количества продаж без цикла.

<details>
<summary>Подсказка</summary>


Превратите пару в один номер: `np.ravel_multi_index`, затем `bincount`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def count_pairs(day, product, days, products):
    flat = np.ravel_multi_index((day, product), (days, products))
    return np.bincount(flat, minlength=days * products).reshape(days, products)

day = np.array([0, 0, 1, 2, 2, 2])
product = np.array([1, 1, 0, 2, 0, 2])
print(count_pairs(day, product, 3, 3))
```

```text
[[0 2 0]
 [1 0 0]
 [1 0 2]]
```


</details>

## 3. Скользящее среднее за O(n)

**Задача:** посчитайте среднее по окну так, чтобы время не зависело от размера окна.

<details>
<summary>Подсказка</summary>


Сумма окна — разность двух накопленных сумм.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def moving_mean(values, size):
    total = np.cumsum(np.concatenate(([0.0], values)))
    return (total[size:] - total[:-size]) / size

print(moving_mean(np.array([3.0, 5, 4, 8, 6, 7, 9]), 3).round(2))
```

```text
[4.   5.67 6.   7.   7.33]
```

На очень длинных рядах накопленная сумма теряет точность; тогда окна считают частями.


</details>

## 4. Похожие пары

**Задача:** посчитайте пары векторов с косинусным сходством выше порога, не создавая таблицу n × n целиком.

<details>
<summary>Подсказка</summary>


Умножайте по `chunk` строк на все и считайте `count_nonzero`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def similar_pairs(vectors, limit, chunk=1000):
    unit = vectors / np.linalg.norm(vectors, axis=1, keepdims=True)
    found = 0
    for start in range(0, len(unit), chunk):
        found += np.count_nonzero(unit[start:start + chunk] @ unit.T > limit)
    return (found - len(unit)) // 2                # without self-pairs, each pair once

vectors = np.random.default_rng(1).random((3000, 20))
unit = vectors / np.linalg.norm(vectors, axis=1, keepdims=True)
expected = (np.count_nonzero(unit @ unit.T > 0.95) - 3000) // 2
print(similar_pairs(vectors, 0.95) == expected)
```

```text
True
```


</details>
