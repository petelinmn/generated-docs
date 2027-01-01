---
title: "Упражнения: 10 · Устройство массива"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · Устройство массива

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Шаги в уме

**Задача:** для массива `float32` формы `(10, 20, 30)` назовите шаги его самого, `a.transpose(2, 0, 1)` и `a[:, ::5]`. Проверьте.

<details>
<summary>Подсказка</summary>


Последняя ось — 4 байта, каждая предыдущая умножается на размер следующей.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

a = np.zeros((10, 20, 30), dtype=np.float32)
print(a.strides, a.transpose(2, 0, 1).strides, a[:, ::5].strides)
```

```text
(2400, 120, 4) (4, 2400, 120) (2400, 600, 4)
```


</details>

## 2. Диагональ без копии

**Задача:** получите диагональ матрицы как представление через `as_strided`.

<details>
<summary>Подсказка</summary>


Шаг «вниз и вправо» — сумма двух шагов.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def diagonal_view(a):
    step = sum(a.strides)
    return np.lib.stride_tricks.as_strided(
        a, shape=(min(a.shape),), strides=(step,), writeable=False)

a = np.arange(12).reshape(3, 4)
print(diagonal_view(a), np.diagonal(a))
```

```text
[ 0  5 10] [ 0  5 10]
```

Так же устроена `np.diagonal`: она возвращает представление только для чтения.


</details>

## 3. Скользящее среднее по строкам

**Задача:** напишите `moving_average(values, size)` для последней оси массива любой размерности.

<details>
<summary>Подсказка</summary>


`sliding_window_view` принимает `axis`, окно становится последней осью.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def moving_average(values, size):
    return np.lib.stride_tricks.sliding_window_view(values, size, axis=-1).mean(axis=-1)

sales = np.array([[1, 2, 3, 4], [10, 20, 30, 40]])
print(moving_average(sales, 2))
```

```text
[[ 1.5  2.5  3.5]
 [15.  25.  35. ]]
```


</details>

## 4. Что получилось

**Задача:** для четырёх выражений предскажите: представление или копия, непрерывны ли данные. Проверьте функцией.

<details>
<summary>Подсказка</summary>


Флаг `contiguous` — непрерывность в порядке C.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def describe(part, whole):
    shared = np.shares_memory(part, whole)
    return f"{'view' if shared else 'copy'}, contiguous: {part.flags.contiguous}"

a = np.arange(24).reshape(4, 6)
for part in (a[1:3], a[:, 1:3], a[[1, 2]], a.reshape(-1)[::2]):
    print(describe(part, a))
```

```text
view, contiguous: True
view, contiguous: False
copy, contiguous: True
view, contiguous: False
```

Строки подряд непрерывны, часть столбцов — нет; список строк скопирован в новый непрерывный массив.


</details>
