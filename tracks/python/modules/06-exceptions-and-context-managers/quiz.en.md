---
title: "Quiz: Exceptions and context managers"
lang: en
track: python
kind: module
doc: quiz
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Exceptions and context managers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `def f(): try: return "try" finally: print("finally")`. What does `print(f())` print?

- A) Only `finally`
- B) `finally`, then `try`
- C) `try`, then `finally`
- D) Only `try`

<details><summary>Answer</summary>

**B.** `finally` runs before the value is returned to the caller.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 When does the `else` of `try` run?

- A) Always
- B) After `finally`
- C) If there was no exception in `try`
- D) If the exception was not caught

<details><summary>Answer</summary>

**C.** `finally` always, `else` only on success.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you read a traceback?

- A) Top down: the first line is the cause
- B) Only the first line
- C) The order does not matter
- D) Bottom up: the last line is the type and message

<details><summary>Answer</summary>

**D.** Above it is the chain of calls.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which class should a custom exception inherit from?

- A) `Exception`
- B) `BaseException`
- C) `object`
- D) `RuntimeError` — always

<details><summary>Answer</summary>

**A.** `BaseException` is for system ones.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `with open(...) as f:` guarantee?

- A) The file will not be created
- B) The file is closed on leaving the block, even on an exception
- C) Exceptions inside the block are suppressed
- D) The file is opened read-only

<details><summary>Answer</summary>

**B.** `__exit__` is always called.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does `raise B from a` differ from `raise B` inside `except`?

- A) `from` suppresses `a`
- B) Without `from` the exception `a` is lost completely
- C) `from` sets the explicit cause `__cause__`
- D) No difference

<details><summary>Answer</summary>

**C.** Without `from` an implicit `__context__` remains.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `__exit__` returned `True`. What happens to the exception from the block?

- A) It propagates
- B) It becomes a `RuntimeError`
- C) The block runs again
- D) Suppressed, execution continues after `with`

<details><summary>Answer</summary>

**D.** A true value suppresses the exception.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why `try/finally` around `yield` in `@contextmanager`?

- A) So that the exit code runs on an exception in the block too
- B) Otherwise the generator does not start
- C) For speed
- D) It is optional

<details><summary>Answer</summary>

**A.** The exception is raised at the `yield` point.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `except* ValueError` do with an `ExceptionGroup` of a ValueError and a TypeError?

- A) `SyntaxError`
- B) Handles the ValueError, the TypeError keeps propagating
- C) Handles the whole group
- D) Does not fire

<details><summary>Answer</summary>

**B.** The unhandled part of the group goes on.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does a bare `raise` in `except` do?

- A) `SyntaxError`
- B) Suppresses the exception
- C) Re-raises the same exception with its original traceback
- D) Raises `RuntimeError`

<details><summary>Answer</summary>

**C.** Handy after logging.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 A loop with `except:` calls `sys.exit(0)`. What happens?

- A) The program exits
- B) `SyntaxError`
- C) Infinite recursion
- D) `SystemExit` is caught, the program does not exit

<details><summary>Answer</summary>

**D.** A bare `except` catches `BaseException`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does `print(e)` print after the block `except ZeroDivisionError as e:`?

- A) `NameError`: the name is deleted
- B) The exception message
- C) `None`
- D) An empty string

<details><summary>Answer</summary>

**A.** Python does `del e`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why is `assert` unsuitable for validating input data?

- A) It does not work in functions
- B) With `-O` the checks are removed
- C) It is slow
- D) It catches only `TypeError`

<details><summary>Answer</summary>

**B.** Use `if … raise`.
→ [Expert theory](expert.en.md)

</details>
