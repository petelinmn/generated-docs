---
title: "Quiz: Data analysis"
lang: en
track: python
kind: module
doc: quiz
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Data analysis

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `np.array([[1, 2], [3, 4]]).sum(axis=0)` print?

- A) `[1 2 3 4]`
- B) `[4 6]`
- C) `[3 7]`
- D) `10`

<details><summary>Answer</summary>

**B.** `axis=0` — down the columns.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you filter rows where `qty > 5` and `region == "north"`?

- A) `df.filter(qty > 5)`
- B) `df.loc[qty > 5, north]`
- C) `df[(df.qty > 5) & (df.region == "north")]`
- D) `df[df.qty > 5 and df.region == "north"]`

<details><summary>Answer</summary>

**C.** `and` with a `Series` raises an error.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How does `iloc[0:2]` differ from `loc[0:2]` with an index 0..N?

- A) No difference
- B) `loc` — 2, `iloc` — 3
- C) `loc` does not support slices
- D) `iloc` — 2 rows, `loc` — 3 (the end is included)

<details><summary>Answer</summary>

**D.** Labels versus positions.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do you compute revenue per product?

- A) `df.groupby("product")["revenue"].sum()`
- B) `df.sum("product")`
- C) `df["product"].sum()`
- D) A loop over rows

<details><summary>Answer</summary>

**A.** Split–apply–combine.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is broadcasting?

- A) Copying an array
- B) Matching array shapes for element-wise operations
- C) Parallel execution
- D) Sending data to processes

<details><summary>Answer</summary>

**B.** Dimensions are compared from the end.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why `validate="many_to_one"` in `merge`?

- A) To drop missing values
- B) To sort the result
- C) To catch unexpected duplicate keys on the right
- D) To speed up the join

<details><summary>Answer</summary>

**C.** Duplicates multiply rows.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is `df.apply(f, axis=1)` slow?

- A) It is always single-threaded C
- B) It copies the file
- C) It is not slow
- D) A Python function call per row

<details><summary>Answer</summary>

**D.** Look for a vector replacement.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `pl.scan_csv(...)` do?

- A) Creates a lazy plan; the file is read on `collect()`
- B) Reads the file immediately
- C) Checks the format
- D) Converts to Parquet

<details><summary>Answer</summary>

**A.** The optimizer sees the whole query.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why is Parquet better than CSV for analytics?

- A) It needs no libraries
- B) Columnar, compressed, stores types
- C) People can read it
- D) It is text

<details><summary>Answer</summary>

**B.** You can read a subset of columns.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How do you aggregate sales by month with a date index?

- A) `df.rolling(30).sum()`
- B) `df.shift(30)`
- C) `df.resample("MS").sum()`
- D) `df.groupby("month")` without a column

<details><summary>Answer</summary>

**C.** `MS` — month start.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 In pandas 3: `sub = df[df.a > 1]; sub["b"] = 0`. Does `df` change?

- A) Yes
- B) There is a `SettingWithCopyError`
- C) It depends on the size
- D) No, Copy-on-Write

<details><summary>Answer</summary>

**D.** Change it with `df.loc[mask, "b"]`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why did an integer column become `float64` after a `left merge`?

- A) NaN appeared, and NumPy `int64` cannot hold them
- B) A pandas bug
- C) Because of sorting
- D) It always happens with `merge`

<details><summary>Answer</summary>

**A.** The fix is `Int64`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What does `np.array([2_000_000_000] * 2, dtype=np.int32).sum()` print?

- A) `inf`
- B) `4000000000` — the sum is computed in int64
- C) A negative number
- D) `OverflowError`

<details><summary>Answer</summary>

**B.** `sum` promotes the accumulator type, but `a + a` does not.
→ [Expert theory](expert.en.md)

</details>
