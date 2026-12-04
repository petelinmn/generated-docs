---
title: "Quiz: Logging setup"
lang: en
track: python
kind: recipe
doc: quiz
slug: logging-setup
part: 2
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-04
---

# Quiz: Logging setup

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you correctly get a logger in a module?

- A) `print`
- B) `logging.getLogger(__name__)`
- C) `logging.Logger()`
- D) `logging.root`

<details><summary>Answer</summary>

**B.** The module name forms the hierarchy.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does a logger at level INFO output for `log.debug(...)`?

- A) An error
- B) An INFO record
- C) Nothing
- D) A DEBUG record

<details><summary>Answer</summary>

**C.** Below the level — not output.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `log.exception("msg")` do?

- A) Raises an exception
- B) Exits the program
- C) Writes DEBUG
- D) Writes ERROR with the traceback of the current exception

<details><summary>Answer</summary>

**D.** Called inside `except`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why `log.info("x %s", v)` and not an f-string?

- A) Formatting is deferred until the record is needed
- B) It is shorter
- C) F-strings are forbidden
- D) No difference

<details><summary>Answer</summary>

**A.** With the level off the work is not done.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What should a library do about logging?

- A) Write to a file
- B) Only `getLogger(__name__)` and a `NullHandler`
- C) Call `basicConfig`
- D) Set a format

<details><summary>Answer</summary>

**B.** The application configures it.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is dangerous about `dictConfig` by default?

- A) It turns on DEBUG
- B) Nothing
- C) It disables previously created loggers
- D) It deletes files

<details><summary>Answer</summary>

**C.** You need `disable_existing_loggers: False`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you add `request_id` to every record?

- A) Pass it as a parameter everywhere
- B) A global variable
- C) You cannot
- D) A `logging.Filter` with a `ContextVar`

<details><summary>Answer</summary>

**D.** The field is used in the format.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What do `QueueHandler` + `QueueListener` give?

- A) Logging does not block the thread on slow I/O
- B) Encryption
- C) Rotation
- D) Compression

<details><summary>Answer</summary>

**A.** A separate thread does the slow work.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What will a program with no logging configuration see for `log.info(...)`?

- A) A record in a file
- B) Nothing: INFO is below the last-resort handler's level
- C) A record on stdout
- D) An error

<details><summary>Answer</summary>

**B.** WARNING and above go to stderr.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens with `log.info("%d", "x")`?

- A) Nothing
- B) The record is output as is
- C) A traceback on stderr, the program continues
- D) An exception in the caller

<details><summary>Answer</summary>

**C.** `logging.raiseExceptions`.
→ [Expert theory](expert.en.md)

</details>
