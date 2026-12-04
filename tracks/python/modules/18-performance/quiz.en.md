---
title: "Quiz: Performance"
lang: en
track: python
kind: module
doc: quiz
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Quiz: Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where do you start if a program is slow?

- A) Replace loops with comprehensions
- B) Profile it
- C) Rewrite it in C
- D) Add threads

<details><summary>Answer</summary>

**B.** Without a profile, optimization is guessing.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which value do you take from `timeit.repeat`?

- A) The sum
- B) The first
- C) The minimum
- D) The maximum

<details><summary>Answer</summary>

**C.** The minimum is the least distorted by noise.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `tottime` mean in a `cProfile` report?

- A) Time including nested calls
- B) Time per call
- C) The whole program's time
- D) Time in the function itself without nested calls

<details><summary>Answer</summary>

**D.** With nested calls — `cumtime`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which membership check is faster for 10,000 elements?

- A) `x in set`
- B) `x in list`
- C) `x in tuple`
- D) The same

<details><summary>Answer</summary>

**A.** A hash table is O(1).
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `functools.cache` require of the arguments?

- A) Nothing
- B) Hashability
- C) An immutable result
- D) A numeric type

<details><summary>Answer</summary>

**B.** The arguments are a dict key.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why is a sampling profiler better than `cProfile` for a production service?

- A) It measures memory
- B) It only works in 3.15
- C) Barely slows it down and attaches to a running process
- D) It gives the exact call count

<details><summary>Answer</summary>

**C.** `profiling.sampling attach`, py-spy.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What do you use to measure which lines allocated the most memory?

- A) `sys.getsizeof`
- B) `cProfile`
- C) `timeit`
- D) `tracemalloc`

<details><summary>Answer</summary>

**D.** Snapshots grouped by line.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why is `(arr * arr).sum()` in NumPy faster than `sum(v * v for v in values)`?

- A) A C loop over a contiguous typed array
- B) NumPy always uses all cores
- C) NumPy caches the result
- D) Because of the GIL

<details><summary>Answer</summary>

**A.** No Python object per element.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How do you find slow imports of a CLI?

- A) `tracemalloc`
- B) `python -X importtime`
- C) `python -O`
- D) `python -m timeit import`

<details><summary>Answer</summary>

**B.** The import time of every module.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How much memory does `sum(x * x for x in range(10**6))` take?

- A) Twice the list
- B) It depends on the GIL
- C) Almost none: one item at a time
- D) Like a list of a million numbers

<details><summary>Answer</summary>

**C.** A generator does not build a list.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What does the specializing interpreter (PEP 659) do?

- A) Compiles the whole module to C
- B) Disables the GIL
- C) Caches function results
- D) Replaces warm instructions with versions for the types seen

<details><summary>Answer</summary>

**D.** `BINARY_OP_ADD_INT` and so on.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is `timeit("60 * 60 * 24")` misleading?

- A) The expression is folded into a constant at compile time
- B) `timeit` cannot multiply
- C) Because of warm-up
- D) It is not misleading

<details><summary>Answer</summary>

**A.** It measures loading a constant.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 How do you turn on the JIT in the official CPython 3.15 build?

- A) `import jit`
- B) `PYTHON_JIT=1`
- C) `python -O`
- D) It is always on

<details><summary>Answer</summary>

**B.** Off by default.
→ [Expert theory](expert.en.md)

</details>
