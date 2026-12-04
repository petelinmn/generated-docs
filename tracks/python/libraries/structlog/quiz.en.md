---
title: "Quiz: structlog"
lang: en
track: python
kind: library
doc: quiz
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: structlog

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `log.bind(a=1)` return?

- A) `None`
- B) A new logger with context; the old one is unchanged
- C) The same logger, modified
- D) A dict

<details><summary>Answer</summary>

**B.** So the result must be assigned.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is `event` in `log.info("user_login", user="ann")`?

- A) The context
- B) The logger name
- C) The first argument — the event name
- D) The level

<details><summary>Answer</summary>

**C.** The fields are keyword arguments.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where in the pipeline must `JSONRenderer` be?

- A) First
- B) Anywhere
- C) It is not needed
- D) Last

<details><summary>Answer</summary>

**D.** It turns the dict into a string.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `make_filtering_bound_logger(logging.INFO)` do?

- A) Drops records below INFO
- B) Turns on JSON
- C) Writes to a file
- D) Adds time

<details><summary>Answer</summary>

**A.** `debug` is not printed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do request fields get into all logs without passing the logger?

- A) You cannot
- B) `bind_contextvars` + `merge_contextvars`
- C) A global variable
- D) `log.new()`

<details><summary>Answer</summary>

**B.** `contextvars` also work in async.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you drop a record in a processor?

- A) `return {}`
- B) `del event_dict`
- C) `raise structlog.DropEvent`
- D) `return None`

<details><summary>Answer</summary>

**C.** The other variants break the pipeline.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you test that a function logged an event?

- A) Read stdout
- B) `mock.patch("print")`
- C) You cannot
- D) `with capture_logs() as logs:`

<details><summary>Answer</summary>

**D.** The level is in the `log_level` field.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `ProcessorFormatter` give?

- A) One format for structlog and plain `logging`
- B) Speed
- C) File rotation
- D) Compression

<details><summary>Answer</summary>

**A.** `foreign_pre_chain` is for foreign records.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What happens if `merge_contextvars` is not first?

- A) The context is cleared
- B) The context fields may not reach the output (the renderer already ran)
- C) Nothing
- D) An error at startup

<details><summary>Answer</summary>

**B.** The order of processors matters.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why can the previous request's fields appear in the next one's logs?

- A) Because of JSON
- B) Because of `bind`
- C) `clear_contextvars()` was not called at the request entry
- D) A Python bug

<details><summary>Answer</summary>

**C.** In threads and pools the context outlives the request.
→ [Expert theory](expert.en.md)

</details>
