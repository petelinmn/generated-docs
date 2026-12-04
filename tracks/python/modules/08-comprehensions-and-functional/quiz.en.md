---
title: "Quiz: Comprehensions and functional style"
lang: en
track: python
kind: module
doc: quiz
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Comprehensions and functional style

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `print([x for x in range(6) if x % 2 if x > 2])` print?

- A) `[4, 5]`
- B) `[3, 5]`
- C) `[1, 3, 5]`
- D) `SyntaxError`

<details><summary>Answer</summary>

**B.** Several `if`s mean `and`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where does a conditional expression go correctly?

- A) `[for x in xs a if c else b]`
- B) Nowhere, it is forbidden
- C) `[a if c else b for x in xs]`
- D) `[x for x in xs if c else b]`

<details><summary>Answer</summary>

**C.** It is part of the expression — before `for`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `print({x % 3 for x in range(10)})` print?

- A) A list of 10 elements
- B) A dict
- C) `{0: 0, 1: 1, 2: 2}`
- D) `{0, 1, 2}`

<details><summary>Answer</summary>

**D.** Curly braces without `:` mean a set.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `sorted(["b", "C", "a"])` return?

- A) `['C', 'a', 'b']`
- B) `['a', 'b', 'C']`
- C) `['b', 'C', 'a']`
- D) `TypeError`

<details><summary>Answer</summary>

**A.** Uppercase letters come before lowercase; case-insensitive — `key=str.lower`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `map(int, ["1", "2"])` return?

- A) `None`
- B) A lazy iterator
- C) A list `[1, 2]`
- D) A tuple

<details><summary>Answer</summary>

**B.** `list(...)` is needed to get a list.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `[(a, b) for a in range(2) for b in range(a)]` give?

- A) `[]`
- B) `NameError`
- C) `[(1, 0)]`
- D) `[(0, 0), (1, 0)]`

<details><summary>Answer</summary>

**C.** The outer `for` comes first; with `a=0` the inner one is empty.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `reduce(lambda a, b: a * 10 + b, [1, 2, 3])` = ?

- A) `6`
- B) `321`
- C) `60`
- D) `123`

<details><summary>Answer</summary>

**D.** ((1·10+2)·10+3).
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `partial(int, base=2)("101")` return?

- A) `5`
- B) `101`
- C) `'101'`
- D) `TypeError`

<details><summary>Answer</summary>

**A.** `int("101", base=2)`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is required of the arguments of a function with `@cache`?

- A) No more than three
- B) Hashability
- C) An immutable result
- D) Only positional

<details><summary>Answer</summary>

**B.** The arguments are a dict key.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What is `itemgetter("age")` equivalent to?

- A) `lambda x: x.get("age", 0)`
- B) `lambda x: "age" in x`
- C) `lambda x: x["age"]`
- D) `lambda x: x.age`

<details><summary>Answer</summary>

**C.** For attributes — `attrgetter`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 `fs = [lambda: i for i in range(3)]`. What does `[f() for f in fs]` give?

- A) `[0, 1, 2]`
- B) `NameError`
- C) `[0, 0, 0]`
- D) `[2, 2, 2]`

<details><summary>Answer</summary>

**D.** Late binding.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does a comprehension in a class body not see another class attribute?

- A) The class scope is not visible to nested scopes
- B) The attributes are not created yet
- C) It is a CPython bug
- D) `self` is needed

<details><summary>Answer</summary>

**A.** Only the first iterable is available.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What does `x = 'outer'; [x for x in range(3)]; print(x)` print?

- A) `[0, 1, 2]`
- B) `outer`
- C) `2`
- D) `NameError`

<details><summary>Answer</summary>

**B.** The comprehension variable does not leak.
→ [Expert theory](expert.en.md)

</details>
