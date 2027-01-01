---
title: "Quiz: 06 · Data types"
lang: en
track: numpy
kind: module
doc: quiz
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Data types

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `np.array([250], dtype=np.uint8) + np.array([10], dtype=np.uint8)`:

- A) `[260]`
- B) `[4]`
- C) `[255]`
- D) an error

<details>
<summary>Answer</summary>


**B.** 260 − 256. There is no saturation at 255 and no error either. → [Basics](basics.en.md)


</details>

## 2. 🟢 `np.array([2.9, -2.9]).astype(int)`:

- A) `[3 -3]`
- B) `[2 -3]`
- C) `[2 -2]`
- D) an error

<details>
<summary>Answer</summary>


**C.** The fraction is dropped towards zero. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to check that fractional numbers are equal?

- A) `a == b`
- B) `np.isclose(a, b)`
- C) `a is b`
- D) `np.equal(a, b)`

<details>
<summary>Answer</summary>


**B.** D is the same as `==`. → [Basics](basics.en.md)


</details>

## 4. 🟢 How much memory do a million `float32` values take?

- A) 4 MB
- B) 8 MB
- C) 32 MB
- D) 1 MB

<details>
<summary>Answer</summary>


**A.** 32 bits are 4 bytes. → [Basics](basics.en.md)


</details>

## 5. 🟢 Which type should order totals be stored in?

<details>
<summary>Answer</summary>


In integer cents, `int64`: addition is exact. `float64` stores `0.1` approximately, and the error accumulates. → [Basics](basics.en.md)


</details>

## 6. 🟡 What is the type of `float32_array * 2.5` in NumPy 2?

- A) `float32`
- B) `float64`
- C) `object`
- D) depends on the value

<details>
<summary>Answer</summary>


**A.** A Python number is weak and takes the type of the array. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 And of `float32_array * np.float64(2.5)`?

- A) `float32`
- B) `float64`

<details>
<summary>Answer</summary>


**B.** A NumPy scalar has its own type. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `a = np.array(["tea"]); a[0] = "coffee"`. What is in `a`?

- A) `coffee`
- B) `cof`
- C) an error
- D) `tea`

<details>
<summary>Answer</summary>


**B.** The type `<U3` holds three characters. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to get the month from a `datetime64[D]` array for grouping?

- A) `dates.month`
- B) `dates.astype("datetime64[M]")`
- C) `dates % 12`
- D) `np.month(dates)`

<details>
<summary>Answer</summary>


**B.** A exists in pandas, not in NumPy. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Order numbers around 10¹⁷ were put into `float64`. What happens?

<details>
<summary>Answer</summary>


`float64` does not distinguish all integers above 2⁵³ ≈ 9·10¹⁵: neighboring numbers coincide. → [Expert](expert.en.md)


</details>

## 11. 🔴 `np.abs(an np.int8 array with the value -128)`:

- A) `[128]`
- B) `[127]`
- C) `[-128]`
- D) an error

<details>
<summary>Answer</summary>


**C.** +128 does not fit into `int8`. → [Expert](expert.en.md)


</details>

## 12. 🔴 Numbers read from a network file look like `738263040` instead of `300`. Why?

<details>
<summary>Answer</summary>


The wrong byte order: the file is big-endian. `dtype=">i4"` is needed. → [Expert](expert.en.md)


</details>
