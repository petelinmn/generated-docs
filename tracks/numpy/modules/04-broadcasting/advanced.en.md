---
title: "04 · Broadcasting: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 04 · Broadcasting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## An each-with-each table

```python
import numpy as np

price = np.array([250, 90, 400])
quantity = np.array([1, 5, 10])
print(price[:, None] * quantity)
print(np.array_equal(price[:, None] * quantity, np.multiply.outer(price, quantity)))

names = np.array(["tea", "cup", "pot"])
print((names[:, None] == np.array(["pot", "tea"])).any(axis=1))
```

```text
[[ 250 1250 2500]
 [  90  450  900]
 [ 400 2000 4000]]
True
[ True False  True]
```

A column and a row give all the combinations. Comparison works the same way: every name is checked against every one in the list, and `any(axis=1)` answers "is it found". For long lists there is `np.isin`, which does not build the full table.

## Normalizing columns

```python
import numpy as np

features = np.array([[250.0, 3.0], [90.0, 12.0], [400.0, 1.0]])   # price, sales
mean = features.mean(axis=0)
std = features.std(axis=0)
scaled = (features - mean) / std
print(scaled.round(2))
print(scaled.mean(axis=0).round(10) + 0, scaled.std(axis=0))

low = features.min(axis=1, keepdims=True)
print((features - low).tolist())
```

```text
[[ 0.03 -0.49]
 [-1.24  1.39]
 [ 1.21 -0.91]]
[0. 0.] [1. 1.]
[[247.0, 0.0], [78.0, 0.0], [399.0, 0.0]]
```

The mean along `axis=0` has the shape `(2,)` and lies on every row without preparation. Totals by rows need `keepdims=True`. This is how features are prepared for [machine learning](../../../machine-learning/modules/03-data-preparation/overview.en.md).

## Distances between two sets of points

```python
import numpy as np

clients = np.array([[0, 0], [3, 4], [6, 8]])
warehouses = np.array([[0, 0], [6, 0]])

delta = clients[:, None, :] - warehouses[None, :, :]
print(delta.shape)
distance = np.sqrt((delta ** 2).sum(axis=-1))
print(distance.round(2))
print("nearest warehouse:", distance.argmin(axis=1))
```

```text
(3, 2, 2)
[[ 0.  6.]
 [ 5.  5.]
 [10.  8.]]
nearest warehouse: [0 0 1]
```

The added axes separate the sets: the shape `(3, 1, 2)` against `(1, 2, 2)` gives `(3, 2, 2)`, that is client, warehouse, coordinate. The sum along the last axis leaves the table of distances.

## The memory of an intermediate result

Broadcasting itself does not copy the operands, but the **result** has the full size. For 100,000 points and 10,000 centers the table of differences would take 16 GB. It is computed in blocks:

```python
import numpy as np

def nearest(points, centers, block=1000):
    result = np.empty(len(points), dtype=np.int64)
    for start in range(0, len(points), block):
        part = points[start:start + block]
        delta = part[:, None, :] - centers[None, :, :]
        result[start:start + block] = (delta ** 2).sum(axis=-1).argmin(axis=1)
    return result

rng = np.random.default_rng(1)
points, centers = rng.random((5000, 2)), rng.random((50, 2))
whole = ((points[:, None, :] - centers[None, :, :]) ** 2).sum(axis=-1).argmin(axis=1)
print(np.array_equal(nearest(points, centers), whole))
print("whole delta:", 5000 * 50 * 2 * 8 / 1e6, "MB, block:", 1000 * 50 * 2 * 8 / 1e6, "MB")
```

```text
True
whole delta: 4.0 MB, block: 0.8 MB
```

The size of a block is chosen by the memory. There are ready tools for distances: `scipy.spatial.distance.cdist` and `cKDTree`.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `(n,)` minus `(n, 1)` | an n×n table instead of a row | `ravel()` or equal shapes |
| `a - a.mean(axis=1)` | an error, and for a square one a wrong answer | `keepdims=True` |
| all pairwise differences at once | out of memory | blocks, `cdist` |
| `np.tile` before the operation | an extra copy | broadcasting |

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)

## Sources

- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [numpy.isin](https://numpy.org/doc/stable/reference/generated/numpy.isin.html)
- [scipy.spatial.distance.cdist](https://docs.scipy.org/doc/scipy/reference/generated/scipy.spatial.distance.cdist.html)
