---
title: "Quiz: Types for asynchronous code"
lang: en
track: typescript
kind: module
doc: quiz
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Types for asynchronous code

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the type of `async function f() { return 1; }`?

- A) `() => Promise<unknown>`
- B) `() => Promise<number>`
- C) `() => number`
- D) `() => Promise<Promise<number>>`

<details><summary>Answer</summary>

**B.** A plain value is wrapped in a `Promise`; nested promises do not exist.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What will the compiler report for `async function count(): number { return 1; }`?

- A) A performance warning
- B) An error that `async` cannot be used without `await`
- C) Error `TS1064`: the return type must be `Promise<T>`
- D) Nothing, it is valid

<details><summary>Answer</summary>

**C.** The annotation must be the global `Promise<T>`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why is `if (isAdmin(1))` an error when `isAdmin(): Promise<boolean>`?

- A) Conditions cannot use functions
- B) A `boolean` cannot be returned from a promise
- C) The caller must be `async`
- D) A promise is always truthy, so the condition is meaningless (`TS2801`)

<details><summary>Answer</summary>

**D.** The compiler hints at a forgotten `await`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is the type of `e` in `catch (e)` under `strict`?

- A) `unknown`
- B) `any`
- C) `Error`
- D) `never`

<details><summary>Answer</summary>

**A.** `useUnknownInCatchVariables` is part of `strict`; narrowing is required.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What are the types of `n` and `s` in `const [n, s] = await Promise.all([Promise.resolve(1), Promise.resolve("two")])`?

- A) `Promise<number>` and `Promise<string>`
- B) `number` and `string`
- C) Both `string | number`
- D) Both `unknown`

<details><summary>Answer</summary>

**B.** Tuple positions are kept thanks to the `| []` hint in the signature.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you narrow an element of an `allSettled` result to get `value`?

- A) Check `r instanceof Promise`
- B) Call `await r`
- C) Check `r.status === "fulfilled"`
- D) Only a cast works

<details><summary>Answer</summary>

**C.** `PromiseSettledResult<T>` is a discriminated union with a `status` field.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `for (const x of asyncGen())` give for an `async function*`?

- A) Promise elements
- B) Works like `for await`
- C) An infinite loop
- D) Error `TS2488`: `for await` is needed

<details><summary>Answer</summary>

**D.** An async iterator has no `[Symbol.iterator]`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you get the type of the value `async function load()` returns?

- A) `Awaited<ReturnType<typeof load>>`
- B) `ReturnType<typeof load>`
- C) `typeof load`
- D) `Promise<typeof load>`

<details><summary>Answer</summary>

**A.** `ReturnType` gives `Promise<...>`, `Awaited` unwraps it.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `[1, 2].forEach(async (n) => { ... })` compile without errors?

- A) The result of `forEach` is a `Promise`
- B) A function returning `Promise<void>` is assignable to a callback with a `void` result
- C) `forEach` can wait for promises
- D) The compiler does not check `async` callbacks

<details><summary>Answer</summary>

**B.** The return value of a void callback is ignored, so nobody waits for it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is `Awaited<Promise<Promise<number>>>`?

- A) `unknown`
- B) `never`
- C) `number`
- D) `Promise<number>`

<details><summary>Answer</summary>

**C.** `Awaited` unwraps thenables recursively.
→ [Expert theory](expert.en.md)

</details>
