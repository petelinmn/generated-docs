---
title: "Quiz: Errors and validation"
lang: en
track: typescript
kind: module
doc: quiz
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Quiz: Errors and validation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the type of `e` in `catch (e)` under `strict`?

- A) `never`
- B) `unknown`
- C) `Error`
- D) `any`

<details><summary>Answer</summary>

**B.** Anything can be thrown.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `JSON.parse` return?

- A) `object`
- B) `string`
- C) `any`
- D) `unknown`

<details><summary>Answer</summary>

**C.** So it is better to assign the result to `unknown`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which annotation does `catch (e: ...)` allow?

- A) `Error`
- B) `string`
- C) Any
- D) `unknown` or `any`

<details><summary>Answer</summary>

**D.** Others are error TS1196.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `new Error(msg, { cause })` for?

- A) To keep the original cause
- B) To add an error code
- C) To disable the stack
- D) To make the error async

<details><summary>Answer</summary>

**A.** The cause chain is available as `error.cause`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does the function `asserts v is T` narrow?

- A) Nothing, it is a comment
- B) The type of `v` after it is called
- C) The type only inside `if`
- D) The type of the call result

<details><summary>Answer</summary>

**B.** On failure the function throws.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `assertNever(s)` do in the `default` branch of a `switch`?

- A) Enables strict mode
- B) Replaces `break`
- C) A compile error for an unhandled variant
- D) Nothing

<details><summary>Answer</summary>

**C.** `s` must be of type `never`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `Promise.allSettled` return for a rejected promise?

- A) It throws
- B) `undefined`
- C) `null`
- D) `{ status: "rejected", reason }`

<details><summary>Answer</summary>

**D.** `allSettled` itself does not reject.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When does `[Symbol.dispose]()` run for `using c = ...`?

- A) When the block is left, including by an exception
- B) Right after the declaration
- C) Only on error
- D) Never without a manual call

<details><summary>Answer</summary>

**A.** In meaning it is `try/finally`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Will `function isUser(v: unknown): v is User { return true; }` compile?

- A) Only without `strict`
- B) Yes, the compiler trusts the guard
- C) No, it does not return a boolean
- D) No, there is no structure check

<details><summary>Answer</summary>

**B.** The guard's body is not checked.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `f()` return if `try` has `return 1` and `finally` has `return 2`?

- A) `undefined`
- B) An exception
- C) `2`
- D) `1`

<details><summary>Answer</summary>

**C.** `finally` overrides the returned value.
→ [Expert theory](expert.en.md)

</details>
