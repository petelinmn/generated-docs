---
title: "Quiz: Configuration from the environment"
lang: en
track: javascript
kind: recipe
doc: quiz
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Quiz: Configuration from the environment

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What type is `process.env.PORT`?

- A) An object
- B) A string (or `undefined`)
- C) A number
- D) A boolean

<details><summary>Answer</summary>

**B.** You must convert the type explicitly.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is `Boolean("false")`?

- A) `undefined`
- B) An error
- C) `true`
- D) `false`

<details><summary>Answer</summary>

**C.** Any non-empty string is truthy.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `Number("abc")` give?

- A) `0`
- B) An error
- C) `undefined`
- D) `NaN`

<details><summary>Answer</summary>

**D.** That is why a schema check is needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which is better for a default: `??` or `||`?

- A) `??`
- B) `||`
- C) The same
- D) `&&`

<details><summary>Answer</summary>

**A.** `??` substitutes only for `undefined`/`null`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does fail fast mean for configuration?

- A) Read lazily
- B) Check everything at startup and report errors at once
- C) Ignore errors
- D) Restart until it works

<details><summary>Answer</summary>

**B.** Better to fail at startup than mid-operation.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which value wins: `PORT=9000` in the environment or `PORT=8080` in `.env` (`--env-file`)?

- A) An error
- B) The first declared in code
- C) `9000`
- D) `8080`

<details><summary>Answer</summary>

**C.** The file does not overwrite existing variables.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How does `--env-file-if-exists` differ from `--env-file`?

- A) Overwrites variables
- B) Encrypts the file
- C) No difference
- D) Does not fail if the file is missing

<details><summary>Answer</summary>

**D.** Suitable for optional files.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you test `loadConfig`?

- A) Pass the environment as a parameter
- B) Change the global `process.env`
- C) Run in production
- D) Do not test

<details><summary>Answer</summary>

**A.** That keeps tests isolated.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `process.env.X = undefined` store?

- A) `null`
- B) The string `"undefined"`
- C) `undefined`
- D) Nothing: the key is deleted

<details><summary>Answer</summary>

**B.** Deleting is done with `delete`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why are secrets in command-line arguments worse than in the environment?

- A) Node.js does not read arguments
- B) They are always in logs
- C) Arguments are visible in the process list to all users
- D) They are shorter

<details><summary>Answer</summary>

**C.** A process environment is more restricted (but still not secret).
→ [Expert theory](expert.en.md)

</details>
