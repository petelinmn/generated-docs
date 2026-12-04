---
title: "Quiz: Commander"
lang: en
track: javascript
kind: library
doc: quiz
slug: commander
part: 2
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: Commander

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you parse just an array of arguments, without `node` and the script?

- A) Impossible
- B) `parse(argv, { from: "user" })`
- C) `parse(argv)`
- D) `parseArgs(argv)`

<details><summary>Answer</summary>

**B.** By default a full `process.argv` is expected.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is `opts().color` for `.option("--no-color")` with no flag?

- A) `undefined`
- B) An error
- C) `true`
- D) `false`

<details><summary>Answer</summary>

**C.** The `--no-color` flag makes it `false`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How does `<x>` differ from `[x]` in `argument`?

- A) No difference
- B) `<x>` is a number
- C) `[x]` is an array
- D) `<x>` is required, `[x]` is not

<details><summary>Answer</summary>

**D.** For the rest — `<x...>` / `[x...]`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What exit code on an unknown option?

- A) `1`
- B) `0`
- C) `2`
- D) OS-dependent

<details><summary>Answer</summary>

**A.** The command reports `commander.unknownOption`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do you validate an option value with your own rule?

- A) `try` around `parse`
- B) A parser that throws `InvalidArgumentError`
- C) `validate()`
- D) `catch`

<details><summary>Answer</summary>

**B.** The error becomes a user message.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which wins: the `env()` variable or the flag?

- A) The default
- B) Whichever is declared later
- C) The flag
- D) The environment

<details><summary>Answer</summary>

**C.** The order: flag → environment → default.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is needed for an `async` action?

- A) `parse`
- B) `await` inside `parse`
- C) Nothing
- D) `parseAsync`

<details><summary>Answer</summary>

**D.** Otherwise the error stays unhandled.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you collect repeated `-c a -c b` into an array?

- A) A parser `(v, prev) => prev.concat(v)` and a value `[]`
- B) `.array()`
- C) Impossible
- D) `allowExcessArguments`

<details><summary>Answer</summary>

**A.** The initial value is an empty array.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `exitOverride()` do?

- A) Forbids `--help`
- B) Throws `CommanderError` instead of exiting
- C) Disables errors
- D) Changes the exit code to 0

<details><summary>Answer</summary>

**B.** Handy for tests.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does a subcommand not see the parent's option in `opts()`?

- A) `async` is needed
- B) Options are never inherited
- C) `opts()` is only its own; use `optsWithGlobals()`
- D) It is a bug

<details><summary>Answer</summary>

**C.** Parent options are available through `optsWithGlobals()`.
→ [Expert theory](expert.en.md)

</details>
