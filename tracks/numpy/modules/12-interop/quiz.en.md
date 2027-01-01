---
title: "Quiz: 12 · Working with other tools"
lang: en
track: numpy
kind: module
doc: quiz
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 12 · Working with other tools

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What type does `to_numpy()` give for a table with `int64` and `float64` columns?

- A) `int64`
- B) `float64`
- C) `object`
- D) structured

<details>
<summary>Answer</summary>


**B.** The common type. `object` appears with text. → [Basics](basics.en.md)


</details>

## 2. 🟢 `s.to_numpy()[0] = 5` raised an error in pandas 3. Why?

- A) the column is empty
- B) the view is read-only
- C) `to_numpy` returns a list
- D) `iloc` is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to put an array into JSON?

- A) `json.dumps(a)`
- B) `json.dumps(a.tolist())`
- C) `json.dumps(a.T)`
- D) `json.dumps(np.asarray(a))`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `np.sqrt(series)` return?

- A) an array without labels
- B) a `Series` with the same labels
- C) a list
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is it dangerous to add `a.to_numpy() + b.to_numpy()` for two tables?

<details>
<summary>Answer</summary>


The addition goes by positions: if the order of rows differs, different products are added. → [Basics](basics.en.md)


</details>

## 6. 🟡 An Arrow column with a gap → NumPy. What is true?

- A) always without a copy
- B) a copy is needed, integers become fractional
- C) the gap becomes zero
- D) the conversion is impossible

<details>
<summary>Answer</summary>


**B.** `zero_copy_only=False`, the gap is `nan`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why `np.asarray(x)` at the start of a function and not `np.array(x)`?

- A) `asarray` computes faster
- B) there is no extra copy if it is already an array
- C) `array` does not accept lists
- D) there is no difference

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A table 10⁶ × 10⁵ with a million non-zero values. Where to keep it?

- A) `np.zeros` with `float32`
- B) `scipy.sparse`
- C) `object`
- D) a list of lists

<details>
<summary>Answer</summary>


**B.** A dense one would take 400 GB. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 `shared = np.asarray(bytearray_object)`. What happens at `shared[0] = 1`?

<details>
<summary>Answer</summary>


The `bytearray` changes too: the memory is shared. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `np.std(x)` and `pd.Series(x).std()` differ. Why?

- A) a rounding error
- B) a different `ddof`: 0 and 1
- C) pandas uses `float32`
- D) a different order of elements

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 What does `x.__array_namespace__()` give?

<details>
<summary>Answer</summary>


The module of functions of the library that owns `x`. The code is not tied to NumPy and works on a GPU. → [Expert](expert.en.md)


</details>

## 12. 🔴 After moving to NumPy 2 the line `np.array(x, copy=False)` fails. What to do?

<details>
<summary>Answer</summary>


Replace it with `np.asarray(x)`: "copy only if needed". Now `copy=False` forbids a copy. → [Expert](expert.en.md)


</details>
