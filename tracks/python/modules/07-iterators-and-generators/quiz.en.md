---
title: "Quiz: Iterators and generators"
lang: en
track: python
kind: module
doc: quiz
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Iterators and generators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `def g(): yield 1; yield 2`. `x = g()`. What does `print(list(x), list(x))` print?

- A) `TypeError`
- B) `[1, 2] []`
- C) `[1, 2] [1, 2]`
- D) `[] []`

<details><summary>Answer</summary>

**B.** A generator is exhausted once.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A generator function prints `run` before `yield`. What does `x = g(); print("created")` print?

- A) Nothing
- B) `created`, then `run`
- C) Only `created`
- D) `run`, then `created`

<details><summary>Answer</summary>

**C.** The body does not run until `next()`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `for` do when the iterator is exhausted?

- A) Returns `None`
- B) Starts over
- C) Raises `IndexError`
- D) Catches `StopIteration` and leaves the loop

<details><summary>Answer</summary>

**D.** This is the iterator protocol.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How does `(x*x for x in data)` differ from `[x*x for x in data]`?

- A) Values are computed lazily, one at a time
- B) No difference
- C) A tuple is created
- D) Works only with numbers

<details><summary>Answer</summary>

**A.** Round brackets mean a generator.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is true about `iter(it) is it` for an iterator `it`?

- A) `TypeError`
- B) Always `True`
- C) Always `False`
- D) Depends on the element type

<details><summary>Answer</summary>

**B.** An iterator returns itself.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 `h` yields 1 and does `return 2`; `g` does `r = yield from h(); yield r`. `list(g())`?

- A) `[2]`
- B) `[1, None]`
- C) `[1, 2]`
- D) `[1]`

<details><summary>Answer</summary>

**C.** `yield from` returns the value of `return`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why should a container return a new iterator from `__iter__`?

- A) For speed
- B) `len` requires it
- C) Otherwise `SyntaxError`
- D) So that it can be traversed many times

<details><summary>Answer</summary>

**D.** An iterator gets exhausted.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What must be done before the first `gen.send(10)`?

- A) `next(gen)` to reach a `yield`
- B) Nothing
- C) `gen.close()`
- D) `iter(gen)`

<details><summary>Answer</summary>

**A.** Otherwise `TypeError`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `gen.close()` do?

- A) Restarts the generator
- B) Raises `GeneratorExit` at the pause point, `finally` runs
- C) Deletes the generator from memory
- D) Nothing if the generator is not exhausted

<details><summary>Answer</summary>

**B.** It is a way to release resources.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does `list(itertools.batched(range(5), 2))` return?

- A) `[[0, 1], [2, 3], [4]]`
- B) `ValueError`
- C) `[(0, 1), (2, 3), (4,)]`
- D) `[(0, 1), (2, 3)]`

<details><summary>Answer</summary>

**C.** The last batch may be shorter.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 `n = (x for x in range(5))`. What does `print(2 in n, list(n))` print?

- A) `True [0, 1, 2, 3, 4]`
- B) `True []`
- C) `False [3, 4]`
- D) `True [3, 4]`

<details><summary>Answer</summary>

**D.** `in` consumed the elements up to 2.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does a `StopIteration` raised from a generator body become?

- A) `RuntimeError`
- B) A normal end of the generator
- C) `GeneratorExit`
- D) `ValueError`

<details><summary>Answer</summary>

**A.** PEP 479.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does `groupby("abab")` give four groups?

- A) `key=str` is needed
- B) It groups only adjacent equal keys
- C) It is a CPython bug
- D) It groups by position

<details><summary>Answer</summary>

**B.** Sort first.
→ [Expert theory](expert.en.md)

</details>
