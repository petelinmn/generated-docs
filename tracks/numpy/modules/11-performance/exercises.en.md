---
title: "Exercises: 11 · Performance"
lang: en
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

# Exercises: 11 · Performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A customer level

**Task:** assign levels to customers without a loop: from 1000 gold, from 300 silver, the others basic.

<details>
<summary>Hint</summary>


`np.select` checks the conditions in order.


</details>

<details>
<summary>Solution</summary>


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

## 2. A "day × product" table

**Task:** from the lists of the days and products of every sale build a table of the number of sales without a loop.

<details>
<summary>Hint</summary>


Turn a pair into one number: `np.ravel_multi_index`, then `bincount`.


</details>

<details>
<summary>Solution</summary>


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

## 3. A moving average in O(n)

**Task:** compute the mean over a window so that the time does not depend on the window size.

<details>
<summary>Hint</summary>


The sum of a window is the difference of two cumulative sums.


</details>

<details>
<summary>Solution</summary>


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

On very long series a cumulative sum loses precision; then the windows are computed in chunks.


</details>

## 4. Similar pairs

**Task:** count the pairs of vectors with a cosine similarity above a threshold without creating the whole n × n table.

<details>
<summary>Hint</summary>


Multiply `chunk` rows by all of them and use `count_nonzero`.


</details>

<details>
<summary>Solution</summary>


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
