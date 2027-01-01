---
title: "Упражнения: 12 · Связь с другими инструментами"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 12 · Связь с другими инструментами

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. JSON с числами NumPy

**Задача:** напишите кодировщик, чтобы `json.dumps` принимал массивы и скаляры NumPy.

<details>
<summary>Подсказка</summary>


Наследуйте `json.JSONEncoder`; общий предок скаляров — `np.generic`.


</details>

<details>
<summary>Решение</summary>


```python
import json

import numpy as np

class NumpyEncoder(json.JSONEncoder):
    def default(self, value):
        if isinstance(value, np.ndarray):
            return value.tolist()
        if isinstance(value, np.generic):
            return value.item()
        return super().default(value)

report = {"total": np.int64(5), "mean": np.float64(2.5), "days": np.array([1, 2])}
print(json.dumps(report, cls=NumpyEncoder))
```

```text
{"total": 5, "mean": 2.5, "days": [1, 2]}
```


</details>

## 2. Нормализация в таблице

**Задача:** приведите числовые столбцы таблицы к среднему 0 и отклонению 1, не трогая текстовый.

<details>
<summary>Подсказка</summary>


`select_dtypes("number")`, расчёт в NumPy, присваивание по списку столбцов.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np
import pandas as pd

sales = pd.DataFrame({"city": ["A", "B", "C"], "tea": [1.0, 2.0, 3.0], "cup": [10.0, 20.0, 60.0]})
numeric = sales.select_dtypes("number")
values = numeric.to_numpy()
sales[numeric.columns] = (values - values.mean(axis=0)) / values.std(axis=0)
print(sales.round(2))
```

```text
  city   tea   cup
0    A -1.22 -0.93
1    B  0.00 -0.46
2    C  1.22  1.39
```


</details>

## 3. Общая ли память?

**Задача:** проверьте, делит ли столбец Arrow память с исходным массивом: для обычного, для среза с шагом и для `bool`.

<details>
<summary>Подсказка</summary>


Arrow хранит числа только подряд, а логические значения — битами.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np
import pyarrow as pa

def shares(array):
    """Is the memory of an Arrow column shared with the NumPy source?"""
    column = pa.array(array)
    return np.shares_memory(array, column.to_numpy(zero_copy_only=False))

print(shares(np.arange(5)), shares(np.arange(10)[::2]), shares(np.array([True, False])))
```

```text
True False False
```

Общая только у непрерывного числового массива.


</details>

## 4. Свой контейнер

**Задача:** напишите класс с методом `__array__` и проверьте, когда NumPy его вызывает.

<details>
<summary>Подсказка</summary>


В NumPy 2 метод принимает `dtype` и `copy`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

class Loud:
    def __init__(self, data):
        self.data = data

    def __array__(self, dtype=None, copy=None):
        print("converted")
        return np.array(self.data, dtype=dtype, copy=copy)

box = Loud([1, 2, 3])
print(np.asarray(box) + 1)
print(np.mean(box))
```

```text
converted
[2 3 4]
converted
2.0
```

Преобразование происходит при каждом обращении, поэтому тяжёлое преобразование делают один раз.


</details>
