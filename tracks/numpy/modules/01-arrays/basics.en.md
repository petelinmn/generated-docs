---
title: "01 · Arrays: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 01 · Arrays: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Python: [types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md), [functions](../../../python/modules/03-control-flow-and-functions/overview.en.md) · **Time:** ~1 h

## What this module is about

An online shop keeps its sales: how many items of every product were sold on every day. It needs the revenue, the best day, a comparison of weeks. With Python lists these are loops inside loops: the code is long, and on millions of numbers it is also slow. NumPy replaces them with an array and one line of computation. After the module the reader can:

- create arrays from data and from scratch;
- read the shape and the type of an array;
- compute without a loop;
- choose between an array and a list.

## The model: a tray with equal cells

A Python list is like a shelf of labels: every label says where the thing is, and the things themselves differ and are scattered around the warehouse. An **array** (`ndarray`, n-dimensional array) is like an egg tray: cells of the same size stand side by side, and each holds a value of one kind.

```mermaid
flowchart LR
  subgraph L[list]
    direction LR
    p1[reference] --> o1((3))
    p2[reference] --> o2((5))
    p3[reference] --> o3((0))
  end
  subgraph A[array]
    direction LR
    c1[3] --- c2[5] --- c3[0]
  end
```

Everything else follows from this:

- there is one value type for the whole array, so it need not be checked for every element;
- the address of any cell is computed at once, so the traversal is fast;
- a cell cannot be inserted in the middle: the tray has to be built again.

## Setup

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "numpy==2.6.*"
```

Every example below is a separate file: save it and run `python name.py`. The library is conventionally imported under the short name `np`.

## The first computation

One product that costs 250, sales for seven days:

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
price = 250

revenue = sold * price
print(revenue)
print("total:", revenue.sum(), "best day:", revenue.argmax())
```

```text
[ 750 1250    0  500 1000 2250 1750]
total: 7500 best day: 5
```

- `np.array([...])` turned the list into an array.
- `sold * price` multiplied **every** element by 250: this is called a **vector operation**, and there is no loop in the code.
- `sum()` added the elements, and `argmax()` returned the **position** of the largest one. Days are counted from zero, so 5 is the sixth day.

## Shape and type

There is usually more than one product. The rows of the array are products, the columns are days:

```python
import numpy as np

# rows are products, columns are days
sales = np.array([
    [3, 5, 0, 2],
    [1, 0, 4, 6],
    [7, 2, 2, 1],
])
print(sales)
print("ndim: ", sales.ndim)
print("shape:", sales.shape)
print("size: ", sales.size)
print("dtype:", sales.dtype)
print(sales[1, 3], len(sales))
```

```text
[[3 5 0 2]
 [1 0 4 6]
 [7 2 2 1]]
ndim:  2
shape: (3, 4)
size:  12
dtype: int64
6 3
```

| Attribute | The question it answers | In the example |
|---|---|---|
| `ndim` | how many dimensions (axes) | 2: products and days |
| `shape` | how many elements along every dimension | 3 products, 4 days |
| `size` | how many elements in total | 12 |
| `dtype` | what type the elements have | `int64`, a 64-bit integer |

An element is taken by all the axes at once: `sales[1, 3]` is product number 1, day number 3. The `len` function returns the size of the first axis only.

## How an array differs from a list

```python
import numpy as np

as_list = [3, 5, 2]
as_array = np.array([3, 5, 2])

print(as_list * 2, as_array * 2)
print(as_list + [1, 1, 1], as_array + [1, 1, 1])
try:
    as_list * 1.5
except TypeError as error:
    print("list: ", error)
print("array:", as_array * 1.5)
```

```text
[3, 5, 2, 3, 5, 2] [ 6 10  4]
[3, 5, 2, 1, 1, 1] [4 6 3]
list:  can't multiply sequence by non-int of type 'float'
array: [4.5 7.5 3. ]
```

The same sign means different things. `*` repeats a list but multiplies an array. `+` joins lists but adds arrays element by element. A list cannot be multiplied by `1.5` at all.

## One type for all

```python
import numpy as np

print(np.array([1, 2, 3]).dtype)
print(np.array([1, 2.5, 3]), np.array([1, 2.5, 3]).dtype)
print(np.array([1, "two", 3]), np.array([1, "two", 3]).dtype)

stock = np.array([10, 4, 7])
stock[0] = 8.9
print(stock)
```

```text
int64
[1.  2.5 3. ] float64
['1' 'two' '3'] <U21
[8 4 7]
```

- Integers give `int64`.
- A single fractional number makes the whole array fractional: `1` became `1.`.
- A single string turns everything else into strings: `<U21` is text of up to 21 characters. Such an array can no longer be used in computations, and it is a common trace of an error in the data.
- On writing to an existing array, on the contrary, the value changes: `8.9` got into the integer array as `8`. There is no warning.

[Module 06](../06-dtypes/overview.en.md) covers types in detail; for now `int64`, `float64` and `bool` are enough.

## Creation without source data

An array is often needed in advance: for a result or as a scale.

```python
import numpy as np

print(np.zeros(4))
print(np.zeros(4, dtype=np.int64))
print(np.ones((2, 3)))
print(np.full((2, 2), 99))
print(np.arange(7))
print(np.arange(10, 31, 5))
print(np.linspace(0, 1, 5))
```

```text
[0. 0. 0. 0.]
[0 0 0 0]
[[1. 1. 1.]
 [1. 1. 1.]]
[[99 99]
 [99 99]]
[0 1 2 3 4 5 6]
[10 15 20 25 30]
[0.   0.25 0.5  0.75 1.  ]
```

- Without a type, `zeros` and `ones` give fractional numbers, hence the dot after the zero. For counters specify `dtype=np.int64`.
- A shape of two numbers is passed as a tuple: `np.ones((2, 3))`.
- `arange` works like `range`: the right boundary is excluded.
- `linspace` divides the interval into the given **number of points**, and the right boundary is included.

## Is it faster

```python
import timeit
import numpy as np

n = 1_000_000
numbers = list(range(n))
array = np.arange(n)

loop = min(timeit.repeat(lambda: [x * 2 for x in numbers], number=5, repeat=3)) / 5
vector = min(timeit.repeat(lambda: array * 2, number=5, repeat=3)) / 5
print("array is faster at least 5 times:", loop / vector > 5)
```

```text
array is faster at least 5 times: True
```

At every step a Python loop fetches an object, checks its type and creates a new object. `array * 2` runs one loop inside a library written in C, where the type is already known. The exact ratio depends on the computer, the operation and the size; on short arrays of a few elements there is no gain.

## When to use it

**Suitable:**

- sales, sensor readings, prices: many numbers of one type;
- images and sound, which are also grids of numbers;
- preparing data for [machine learning](../../../machine-learning/overview.en.md).

**Not suitable, take something else:**

- table rows with a name, a date and a price → [pandas](../../../pandas/overview.en.md);
- a queue of orders that grows and shrinks → a list or a `deque`;
- lookup by a key → a dictionary.

| | List | `array.array` | NumPy |
|---|---|---|---|
| Element types | any | one numeric | one |
| An operation on everything at once | no | no | yes |
| Several dimensions | a list of lists | no | yes |
| Appending to the end | cheap | cheap | a new array |
| Needs installation | no | no | yes |

## Try it yourself

<details>
<summary>Three products, seven days, zeros at first. The first product got 5 for all days, then all products got 10 more on the last day. What is the result?</summary>


```python
import numpy as np

sales = np.zeros((3, 7), dtype=np.int64)
sales[0] = 5
sales[:, 6] += 10
print(sales)
```

```text
[[ 5  5  5  5  5  5 15]
 [ 0  0  0  0  0  0 10]
 [ 0  0  0  0  0  0 10]]
```

`sales[0] = 5` filled the whole first row, and `sales[:, 6]` is the last column. Both actions met in the upper right corner: 15.


</details>

<details>
<summary>In the first example replace `price = 250` with `price = 249.5`. What changes in the output?</summary>


All the numbers become fractional: `[ 748.5 1247.5 ...]`. Multiplying an integer array by a fractional number gives a `float64` array.


</details>

<details>
<summary>What does `np.array([[1, 2], [3, 4]]) * 10` print?</summary>


An array of the same shape `[[10 20] [30 40]]`: the number of dimensions does not matter for an element-wise operation.


</details>

## Beginner mistakes

- ❌ `np.array(1, 2, 3)` → ✅ `np.array([1, 2, 3])`: the data is passed as one list.
- ❌ `np.zeros(3, 4)` → ✅ `np.zeros((3, 4))`: the second argument is the type, not a size.
- ❌ A `for` loop over an array for the sake of a sum → ✅ `array.sum()`.
- ❌ `np.append` in a loop → ✅ collect a list and call `np.array` once.
- ❌ A fractional value into an integer array → ✅ create it with `dtype=np.float64` from the start.

## Summary

- An array is a dense grid of values of one type.
- `shape` describes the sizes, `dtype` the type of the elements.
- Arithmetic is element-wise, without a loop in Python.
- `zeros`, `full`, `arange`, `linspace` create arrays without source data.
- An array is good for computations, a list for growing and mixed data.

**Next:** parts have to be taken out of an array: a product, a week, the days without sales. That is [module 02](../02-indexing/overview.en.md).

## Related materials

- [NumPy in one module (pandas)](../../../pandas/modules/01-numpy-arrays/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Arrays and linked lists](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)
- [Memory hierarchy and caches](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [NumPy: the absolute basics for beginners](https://numpy.org/doc/stable/user/absolute_beginners.html)
- [Array creation](https://numpy.org/doc/stable/user/basics.creation.html)
- [NumPy quickstart](https://numpy.org/doc/stable/user/quickstart.html)
