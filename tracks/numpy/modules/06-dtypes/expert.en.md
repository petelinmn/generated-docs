---
title: "06 · Data types: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Data types: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Reference of types

| Group | Types | Code |
|---|---|---|
| boolean | `bool` | `?` |
| signed integers | `int8`, `int16`, `int32`, `int64` | `i1`…`i8` |
| unsigned | `uint8`, `uint16`, `uint32`, `uint64` | `u1`…`u8` |
| fractional | `float16`, `float32`, `float64`, `longdouble` | `f2`…`f8` |
| complex | `complex64`, `complex128` | `c8`, `c16` |
| time | `datetime64[unit]`, `timedelta64[unit]` | `M8`, `m8` |
| text and bytes | `str_` (`U`), `bytes_` (`S`), `StringDType` | `U10`, `S10`, `T` |
| other | `object_`, structured, `void` | `O`, `V` |

```python
import numpy as np

print(np.dtype("int32") == np.int32, np.dtype("i4") == np.int32, np.dtype(float), np.dtype(int))
print(np.issubdtype(np.int16, np.integer), np.issubdtype(np.float32, np.number))
print(np.array([1, 2]).dtype.kind, np.array([1.0]).dtype.char, np.dtype("M8[s]"))
```

```text
True True float64 int64
True True
i d datetime64[s]
```

A Python `int` means `int64` on 64-bit systems. Before NumPy 2 it was `int32` on Windows, a common source of differences between machines. The size of `longdouble` depends on the platform.

| Function | Answer |
|---|---|
| `iinfo`, `finfo` | boundaries and precision |
| `result_type`, `promote_types` | the type of the result |
| `can_cast(from, to, casting)` | whether the conversion is allowed |
| `min_scalar_type(x)` | the smallest type for a value |
| `issubdtype(t, np.integer)` | membership in a group |

The `casting` modes: `no`, `equiv`, `safe`, `same_kind`, `unsafe`. `astype` uses `unsafe` by default, ufuncs use `same_kind`.

## Structured types

```python
import numpy as np

fields = [("id", np.int32), ("price", np.float64), ("name", "U10")]
order = np.dtype(fields)
orders = np.array([(1, 250.0, "tea"), (2, 90.0, "cup")], dtype=order)
print(orders["price"].mean(), orders[1])
print(orders[orders["price"] > 100]["name"])
print(order.itemsize, np.dtype(fields, align=True).itemsize, order.fields["price"])
```

```text
170.0 (2, 90.0, 'cup')
['tea']
52 56 (dtype('float64'), 4)
```

An array element is a record with named fields. Without alignment a record takes 52 bytes, with `align=True` it takes 56: the fields are shifted as in a C structure. Such types are needed for binary formats and exchange with C. For table analysis pandas is handier: the columns are stored separately there, and a computation over one column does not read the others.

## Byte order and `view`

```python
import numpy as np

raw = bytes([0, 0, 1, 44, 0, 0, 0, 7])
print(np.frombuffer(raw, dtype=">i4"), np.frombuffer(raw, dtype="<i4"))
native = np.frombuffer(raw, dtype=">i4").astype(np.int32)
print(native, native.dtype)
print(np.array([1, 256], dtype=np.int16).view(np.uint8))
```

```text
[300   7] [738263040 117440512]
[300   7] int32
[1 0 0 1]
```

- `>i4` means the high byte first (big-endian), which is how network protocols transfer data. A wrong order gives other numbers, not an error.
- `astype` to an ordinary type rearranges the bytes.
- `view(dtype)` reads the same bytes as another type without converting anything.

## Gotchas

```python
import numpy as np

print(np.abs(np.array([-128], dtype=np.int8)))
print(np.array([5, 3], dtype=np.uint32) - np.array([7, 1], dtype=np.uint32))
print(2 ** np.array([62, 63, 64]))
big = np.array([2**53, 2**53 + 1])
print(big, big.astype(np.float64).astype(np.int64))
print((np.array([2**63], dtype=np.uint64) + np.array([1])).dtype)
print(np.float16(2049), np.array([1e-8], dtype=np.float16))
```

```text
[-128]
[4294967294          2]
[ 4611686018427387904 -9223372036854775808                    0]
[9007199254740992 9007199254740993] [9007199254740992 9007199254740992]
float64
2.048e+03 [0.]
```

- `int8` has no +128, so the absolute value of −128 stayed negative.
- The difference of unsigned numbers went below zero and became huge.
- `2 ** 63` does not fit into `int64`, and `2 ** 64` turned into zero.
- `float64` does not distinguish all integers above 2⁵³: order numbers must not pass through a fractional type.
- `float16` distinguishes integers only up to 2048.

## Interview questions

<details>
<summary>What happens on `int32` overflow?</summary>


In an array it wraps around without a warning. For NumPy scalars there is a `RuntimeWarning`.


</details>

<details>
<summary>Why is `0.1 + 0.2 != 0.3`?</summary>


These fractions cannot be represented exactly in the binary system, and approximations are added.


</details>

<details>
<summary>How did NEP 50 change type promotion?</summary>


The value of a scalar used to matter: `np.float32(3) + 3.` gave `float64`, and `uint8([1]) + 300` was widened to `uint16`. Now only the types matter: a Python number is weak and takes the type of the array, and an integer that does not fit raises `OverflowError`.


</details>

<details>
<summary>`astype` and `view`: what is the difference?</summary>


`astype` converts the values and creates a copy. `view` interprets the same bytes differently.


</details>

<details>
<summary>How to store money?</summary>


As integer cents in `int64` or as `Decimal` outside an array. `float64` accumulates an error and requires rounding at every step.


</details>

<details>
<summary>When is `float32` enough?</summary>


When 6–7 digits suffice: images, weights of neural networks. Long sums are accumulated in `float64`.


</details>

<details>
<summary>What is `NaT`?</summary>


A missing date in `datetime64`; like `nan`, it is not equal to itself.


</details>

<details>
<summary>Why is the type `U10` dangerous?</summary>


Because of the fixed length: extra characters are dropped silently; every character takes 4 bytes.


</details>

<details>
<summary>What is the type of the sum of a `uint8` array?</summary>


`uint64`: for integers narrower than the machine word the accumulator is widened. Element-wise addition stays `uint8`.


</details>

<details>
<summary>Why could the results differ between Windows and Linux?</summary>


Before NumPy 2 the default integer on Windows was `int32`. Since NumPy 2 it is `int64` on all 64-bit systems.


</details>

## Code review checklist

- The type of the input data is explicit, not guessed.
- Small integers are widened before arithmetic.
- Subtraction of unsigned numbers is excluded.
- Identifiers do not pass through `float64`.
- Fractions are compared with meaningful `rtol` and `atol`.
- The byte order is given for binary data.

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)
- [Dates and time in Python](../../../python/modules/11b-dates-and-time/overview.en.md)

## Sources

- [Data type objects](https://numpy.org/doc/stable/reference/arrays.dtypes.html)
- [NEP 50: promotion rules](https://numpy.org/neps/nep-0050-scalar-promotion.html)
- [Structured arrays](https://numpy.org/doc/stable/user/basics.rec.html)
- [Byte-swapping](https://numpy.org/doc/stable/user/byteswapping.html)
