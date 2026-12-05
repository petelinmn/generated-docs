---
title: "Quiz: A console tool"
lang: en
track: javascript
kind: recipe
doc: quiz
slug: cli-app
part: 2
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: A console tool

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to write error messages?

- A) Nowhere
- B) To stderr
- C) To stdout
- D) To a file nearby

<details><summary>Answer</summary>

**B.** stdout stays clean for data.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which exit code means success?

- A) 2
- B) -1
- C) 0
- D) 1

<details><summary>Answer</summary>

**C.** A non-zero code signals an error.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What type does `--times 3` have from `parseArgs`?

- A) A number
- B) A boolean
- C) An array
- D) A string

<details><summary>Answer</summary>

**D.** Numbers are converted and checked by you.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `allowPositionals: true` do?

- A) Allows unnamed arguments
- B) Enables colour
- C) Disables checks
- D) Reads stdin

<details><summary>Answer</summary>

**A.** Without it an extra argument is an error.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why put the launch under `import.meta.main`?

- A) To read stdin
- B) So that importing from a test does not start the tool
- C) For speed
- D) For colour

<details><summary>Answer</summary>

**B.** `main()` stays testable.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `process.stdin.isTTY === undefined` mean?

- A) stdin is closed
- B) An error
- C) stdin is redirected (a pipeline or a file)
- D) A terminal

<details><summary>Answer</summary>

**C.** In a terminal it is `true`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is needed to install a file as a command?

- A) An `.exe` extension
- B) The `main` field
- C) Only `chmod`
- D) The `bin` field and a shebang

<details><summary>Answer</summary>

**D.** `npm link` creates the command link.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to tell a user error from a failure?

- A) A custom error class and code 2 versus 1
- B) By message length
- C) You cannot
- D) By time

<details><summary>Answer</summary>

**A.** That makes the tool predictable in scripts.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why can `process.exit()` lose output?

- A) It does not
- B) It ends the process without waiting for deferred work
- C) It does not write to stdout
- D) It changes the code

<details><summary>Answer</summary>

**B.** `exitCode` lets it finish normally.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which code is conventional on `Ctrl+C`?

- A) 2
- B) 255
- C) 130
- D) 0

<details><summary>Answer</summary>

**C.** 128 + the `SIGINT` number (2).
→ [Expert theory](expert.en.md)

</details>
