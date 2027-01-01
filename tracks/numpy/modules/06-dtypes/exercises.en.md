---
title: "Exercises: 06 · Data types"
lang: en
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

# Exercises: 06 · Data types

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The smallest type

**Task:** write a function that chooses by the values the smallest integer type that holds both the minimum and the maximum.

<details>
<summary>Hint</summary>


`np.iinfo` gives the boundaries of a type. If there are no negative values, unsigned types fit.


</details>

<details>
<summary>Solution</summary>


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

`[-1, 200]` needs both the sign and 200, so eight bits are not enough. The ready `np.min_scalar_type` answers for a single value only.


</details>

## 2. Weekends

**Task:** by dates and sales compute the sum for weekends and for working days.

<details>
<summary>Hint</summary>


`np.is_busday` returns a mask.


</details>

<details>
<summary>Solution</summary>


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

## 3. The brightness of an image

**Task:** add a number to `uint8` pixels so that the values do not wrap around but stop at 0 and 255.

<details>
<summary>Hint</summary>


Widen the type, add, cut with `np.clip`, narrow.


</details>

<details>
<summary>Solution</summary>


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

## 4. An exact sum

**Task:** the prices came as strings. Convert them to integer cents and compute the total of an order with the quantities 3, 1 and 7.

<details>
<summary>Hint</summary>


Rounding is needed before `astype(np.int64)`: `19.99 * 100` may turn out slightly less than 1999.


</details>

<details>
<summary>Solution</summary>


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
