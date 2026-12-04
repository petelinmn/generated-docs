---
title: "Quiz: Rich"
lang: en
track: python
kind: library
doc: quiz
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Rich

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `console.print("[bogus]text")` print?

- A) An empty line
- B) `text`
- C) `[bogus]text`
- D) `MarkupError`

<details><summary>Answer</summary>

**B.** An unknown tag is silently removed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you safely print a string from a user?

- A) `Text.from_markup(value)`
- B) Nothing is needed
- C) `escape(value)` or `markup=False`
- D) `repr(value)`

<details><summary>Answer</summary>

**C.** `from_markup` is exactly what parses markup.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `RichHandler` give?

- A) Structured JSON logs
- B) File rotation
- C) Sending to Sentry
- D) Formatted output of `logging` records

<details><summary>Answer</summary>

**D.** It is a logging handler.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Is there color when output is redirected to a file?

- A) No, unless `force_terminal`/`FORCE_COLOR` is set
- B) Yes, always
- C) Only on Linux
- D) Only for tables

<details><summary>Answer</summary>

**A.** `isatty()` is false.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do you test a function that prints through Rich?

- A) Through `rich.test`
- B) Pass `Console(file=io.StringIO(), width=N)` and compare the text
- C) Only with a screenshot
- D) `capsys` is impossible

<details><summary>Answer</summary>

**B.** Also `console.capture()`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What do you return from `__rich__`?

- A) An ANSI string
- B) `None`
- C) A markup string or a renderable
- D) Only a `Segment`

<details><summary>Answer</summary>

**C.** `__rich_console__` yields `Segment`s.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you combine several renderables in one `Panel`?

- A) Add strings with `+`
- B) `Columns`, necessarily
- C) You cannot
- D) `Group(...)`

<details><summary>Answer</summary>

**D.** `Group` is one renderable out of many.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `record=True` for?

- A) Exporting output to text/HTML/SVG
- B) Writing to a log file
- C) Recording keystrokes
- D) Faster output

<details><summary>Answer</summary>

**A.** `export_text` and others.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `console.print("[/b] x")` do?

- A) Nothing
- B) Raises `MarkupError`
- C) Prints `x`
- D) Prints `[/b] x`

<details><summary>Answer</summary>

**B.** An extra closing tag is an error.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which variable is checked first when detecting a terminal?

- A) `TERM`
- B) `COLUMNS`
- C) `TTY_COMPATIBLE`
- D) `NO_COLOR`

<details><summary>Answer</summary>

**C.** Then `FORCE_COLOR`, then `isatty()`.
→ [Expert theory](expert.en.md)

</details>
