---
title: "Quiz: Validated configuration"
lang: en
track: typescript
kind: recipe
doc: quiz
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Validated configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the type of values in `process.env`?

- A) Booleans
- B) Strings or `undefined`
- C) Numbers
- D) Any type

<details><summary>Answer</summary>

**B.** That is why conversion and validation are needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you get a type from a zod schema?

- A) `Schema.type`
- B) `keyof Schema`
- C) `z.infer<typeof Schema>`
- D) `typeof Schema`

<details><summary>Answer</summary>

**C.** The schema is the single source of truth.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `.default(3000)` do?

- A) Forbids the field
- B) Makes the field required
- C) Checks the port
- D) Substitutes the value if the field is not set

<details><summary>Answer</summary>

**D.** It does not fire on an empty string with `coerce`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which Node.js flag reads `.env`?

- A) `--env-file`
- B) `--dotenv`
- C) `--load-env`
- D) There is none

<details><summary>Answer</summary>

**A.** The values end up in `process.env`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why does `loadConfig` take an environment object?

- A) For `any` type safety
- B) It is easy to test
- C) It is faster
- D) zod requires it

<details><summary>Answer</summary>

**B.** No need to change `process.env`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `z.coerce.number()` give for an empty string?

- A) The default value
- B) Always an error
- C) `0`
- D) `NaN`

<details><summary>Answer</summary>

**C.** That is why a bounds check is added.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you show all configuration problems at once?

- A) Only `parse`
- B) `console.log(env)`
- C) You cannot
- D) `safeParse` and walking `issues`

<details><summary>Answer</summary>

**D.** `issues` holds all errors.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What must not be logged?

- A) Secrets (keys, passwords)
- B) The port number
- C) The environment name
- D) The version

<details><summary>Answer</summary>

**A.** Mask them.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `z.coerce.boolean()` dangerous?

- A) It removes the field
- B) The non-empty string `"false"` gives `true`
- C) It is slow
- D) It does not exist

<details><summary>Answer</summary>

**B.** Write an explicit parse for flags.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is the check done once at start-up?

- A) Node.js requires it
- B) Variables cannot change
- C) The error shows at once and the rest of the code gets a checked object
- D) `tsc` is faster that way

<details><summary>Answer</summary>

**C.** Dynamic changes are a separate task.
→ [Expert theory](expert.en.md)

</details>
