---
title: "Exercises: 10 · How an array is built"
lang: en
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

# Exercises: 10 · How an array is built

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Strides in your head

**Task:** for a `float32` array of shape `(10, 20, 30)` name the strides of the array itself, of `a.transpose(2, 0, 1)` and of `a[:, ::5]`. Check them.

<details>
<summary>Hint</summary>


The last axis is 4 bytes, every previous one is multiplied by the size of the next.


</details>

<details>
<summary>Solution</summary>


```python
import numpy as np

a = np.zeros((10, 20, 30), dtype=np.float32)
print(a.strides, a.transpose(2, 0, 1).strides, a[:, ::5].strides)
```

```text
(2400, 120, 4) (4, 2400, 120) (2400, 600, 4)
```


</details>

## 2. A diagonal without a copy

**Task:** get the diagonal of a matrix as a view through `as_strided`.

<details>
<summary>Hint</summary>


The step "down and right" is the sum of two strides.


</details>

<details>
<summary>Solution</summary>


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

`np.diagonal` is built the same way: it returns a read-only view.


</details>

## 3. A moving average by rows

**Task:** write `moving_average(values, size)` for the last axis of an array of any number of dimensions.

<details>
<summary>Hint</summary>


`sliding_window_view` accepts `axis`, the window becomes the last axis.


</details>

<details>
<summary>Solution</summary>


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

## 4. What came out

**Task:** for four expressions predict: a view or a copy, is the data contiguous. Check with a function.

<details>
<summary>Hint</summary>


The `contiguous` flag is contiguity in C order.


</details>

<details>
<summary>Solution</summary>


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

Rows in a row are contiguous, a part of the columns is not; the list of rows is copied into a new contiguous array.


</details>
