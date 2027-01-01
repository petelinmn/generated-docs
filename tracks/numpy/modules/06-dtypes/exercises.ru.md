---
title: "Упражнения: 06 · Типы данных"
lang: ru
track: numpy
kind: module
doc: exercises
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · Типы данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Наименьший тип

**Задача:** напишите функцию, которая по значениям подбирает наименьший целый тип, вмещающий и минимум, и максимум.

<details>
<summary>Подсказка</summary>


Границы типа даёт `np.iinfo`. Если отрицательных нет, подходят беззнаковые типы.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def smallest_int(values):
    low, high = min(values), max(values)
    kinds = (np.uint8, np.uint16, np.uint32, np.uint64) if low >= 0 else (np.int8, np.int16, np.int32, np.int64)
    for kind in kinds:
        if np.iinfo(kind).min <= low and high <= np.iinfo(kind).max:
            return np.dtype(kind)
    raise OverflowError("no integer type fits")

for values in ([0, 200], [-5, 100], [0, 70_000], [-1, 200]):
    print(values, smallest_int(values))
```

```text
[0, 200] uint8
[-5, 100] int8
[0, 70000] uint32
[-1, 200] int16
```

Для `[-1, 200]` нужны и знак, и 200, поэтому восьми бит не хватает. Готовая `np.min_scalar_type` отвечает только для одного значения.


</details>

## 2. Выходные

**Задача:** по датам и продажам посчитайте сумму за выходные и за рабочие дни.

<details>
<summary>Подсказка</summary>


`np.is_busday` возвращает маску.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

dates = np.array(["2026-01-05", "2026-01-06", "2026-01-07", "2026-01-10", "2026-01-11"], dtype="datetime64[D]")
sold = np.array([3, 5, 2, 9, 7])
weekend = ~np.is_busday(dates)
print("weekend:", sold[weekend].sum(), "working days:", sold[~weekend].sum())
```

```text
weekend: 16 working days: 10
```


</details>

## 3. Яркость изображения

**Задача:** прибавьте к пикселям `uint8` число так, чтобы значения не заворачивались, а останавливались на 0 и 255.

<details>
<summary>Подсказка</summary>


Расширить тип, прибавить, обрезать `np.clip`, сузить.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

def brighten(image, delta):
    wide = image.astype(np.int16) + delta
    return np.clip(wide, 0, 255).astype(np.uint8)

image = np.array([10, 200, 250], dtype=np.uint8)
print(brighten(image, 20), brighten(image, -50))
```

```text
[ 30 220 255] [  0 150 200]
```


</details>

## 4. Точная сумма

**Задача:** цены пришли строками. Переведите их в целые копейки и посчитайте сумму заказа с количествами 3, 1 и 7.

<details>
<summary>Подсказка</summary>


Перед `astype(np.int64)` нужно округление: `19.99 * 100` может оказаться чуть меньше 1999.


</details>

<details>
<summary>Решение</summary>


```python
import numpy as np

price = np.array(["19.99", "5.01", "0.10"])
cents = np.round(price.astype(np.float64) * 100).astype(np.int64)
total = (cents * np.array([3, 1, 7])).sum()
print(cents, total, f"{total // 100}.{total % 100:02}")
```

```text
[1999  501   10] 6568 65.68
```


</details>
