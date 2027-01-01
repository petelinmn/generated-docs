---
title: "Упражнения: 09 · Файлы"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · Файлы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Неделя в архиве

**Задача:** сохраните таблицу продаж и названия товаров в один `.npz`, прочитайте и выведите итог по каждому товару словарём.

<details>
<summary>Подсказка</summary>


Строки тоже хранятся в массиве; `tolist()` даёт обычные значения Python.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

np.savez("week.npz", sold=np.array([[3, 5], [1, 0]]), names=np.array(["tea", "cup"]))
with np.load("week.npz") as week:
    total = week["sold"].sum(axis=0)
    print(dict(zip(week["names"].tolist(), total.tolist())))
```

```text
{'tea': 4, 'cup': 5}
```


</details>

## 2. Запятая вместо точки

**Задача:** в файле разделитель — `;`, а дробная часть отделена запятой. Найдите сумму выручки.

<details>
<summary>Подсказка</summary>


Замените запятую на точку до разбора.


</details>

<details>
<summary>Решение</summary>


```python
from io import StringIO

import numpy as np

text = "shop;revenue\n1;100,5\n2;200,0\n"
table = np.loadtxt(StringIO(text.replace(",", ".")), delimiter=";", skiprows=1)
print(table[:, 1].sum())
```

```text
300.5
```

Замена безопасна, потому что запятая здесь не разделяет столбцы.


</details>

## 3. Среднее большого файла

**Задача:** посчитайте среднее столбцов файла `.npy`, держа в памяти не больше `chunk` строк.

<details>
<summary>Подсказка</summary>


`mmap_mode="r"`, срезы и накопление суммы в `float64`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def mean_by_chunks(path, chunk):
    data = np.load(path, mmap_mode="r")
    total = np.zeros(data.shape[1])
    for start in range(0, len(data), chunk):
        total += data[start:start + chunk].sum(axis=0, dtype=np.float64)
    return total / len(data)

rng = np.random.default_rng(3)
big = rng.random((100_000, 3), dtype=np.float32)
np.save("big.npy", big)
print(np.allclose(mean_by_chunks("big.npy", 8192), big.mean(axis=0, dtype=np.float64)))
```

```text
True
```


</details>

## 4. Записи прибора

**Задача:** касса пишет подряд записи: номер (4 байта без знака), цена (float32), количество (2 байта без знака), порядок little-endian. Прочитайте файл и найдите выручку.

<details>
<summary>Подсказка</summary>


Структурный `dtype` и `fromfile`.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

record = np.dtype([("id", "<u4"), ("price", "<f4"), ("count", "<u2")])
np.array([(1, 2.5, 3), (2, 9.0, 1)], dtype=record).tofile("sales.bin")

sales = np.fromfile("sales.bin", dtype=record)
print(record.itemsize, sales["id"], (sales["price"] * sales["count"]).sum())
```

```text
10 [1 2] 16.5
```

Запись занимает 10 байт: без `align=True` заполнителей нет, как и в файле кассы.


</details>
