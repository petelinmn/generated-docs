---
title: "Quiz: Decorators and closures"
lang: en
track: python
kind: module
doc: quiz
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Decorators and closures

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `@d` above `def f` equivalent to?

- A) `f = d(f())`
- B) `f = d(f)`
- C) `f = d()`
- D) `d = f(d)`

<details><summary>Answer</summary>

**B.** The decorator receives the function.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A decorator prints `d` and returns the function; after the definition `end` is printed. What is printed without calling the function?

- A) `end`, then `d`
- B) Nothing
- C) `d`, then `end`
- D) Only `end`

<details><summary>Answer</summary>

**C.** A decorator runs at definition time.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens with `count += 1` in a nested function without `nonlocal`?

- A) The outer `count` changes
- B) A new global is created
- C) `SyntaxError`
- D) `UnboundLocalError`

<details><summary>Answer</summary>

**D.** An assignment makes the name local.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why `functools.wraps`?

- A) To keep the function's name, docs and `__wrapped__`
- B) To speed up the call
- C) To make the function async
- D) To cache the result

<details><summary>Answer</summary>

**A.** Otherwise `wrapper` shows up.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 A wrapper calls `func(*args)` but does not `return`. What does the decorated function return?

- A) `TypeError`
- B) `None`
- C) The result of `func`
- D) The wrapper

<details><summary>Answer</summary>

**B.** A common mistake.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 In which order are `@a` and `@b` above `def f` applied?

- A) Simultaneously
- B) Only the top one
- C) First `b`, then `a`: `a(b(f))`
- D) First `a`, then `b`

<details><summary>Answer</summary>

**C.** Bottom up.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How many nesting levels does a decorator with parameters have?

- A) One
- B) Two
- C) Four
- D) Three: a factory, a decorator, a wrapper

<details><summary>Answer</summary>

**D.** `repeat(3)(f)`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does a synchronous wrapper around an `async def` return?

- A) A non-awaited coroutine — the body does not run in the wrapper
- B) The coroutine's result
- C) `SyntaxError`
- D) `None`

<details><summary>Answer</summary>

**A.** An `async def` wrapper with `await` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What must a class decorator return?

- A) A wrapper function
- B) A class (the same one or a replacement)
- C) `None`
- D) An instance of the class

<details><summary>Answer</summary>

**B.** Otherwise the class name becomes `None`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Which decorator registers a function without wrapping it?

- A) Only `@property`
- B) `@staticmethod`
- C) One that records the function in a registry and returns it
- D) None, it is impossible

<details><summary>Answer</summary>

**C.** This is how FastAPI routes work.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Three functions created in a loop `for name in "abc"` return `name`. What do the calls return?

- A) `['a', 'b', 'c']`
- B) `NameError`
- C) `['a', 'a', 'a']`
- D) `['c', 'c', 'c']`

<details><summary>Answer</summary>

**D.** Late binding.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does a class decorator without `__get__` break on a method?

- A) It is not a descriptor, `self` is not passed
- B) Classes cannot be called
- C) Methods cannot be decorated
- D) `@staticmethod` is needed

<details><summary>Answer</summary>

**A.** Functions are bound through `__get__`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Where are the variables captured by a closure stored?

- A) Copied into the function's `__dict__`
- B) In the `__closure__` cells
- C) In `globals()`
- D) In the outer function's frame

<details><summary>Answer</summary>

**B.** The cell is shared by the outer function and the closure.
→ [Expert theory](expert.en.md)

</details>
