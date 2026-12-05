---
title: "Quiz: Generics"
lang: en
track: typescript
kind: module
doc: quiz
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Generics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the type of `identity(5)` for `function identity<T>(x: T): T`?

- A) `T`
- B) `number`
- C) `any`
- D) `unknown`

<details><summary>Answer</summary>

**B.** `T` is inferred from the argument.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the constraint `<T extends { length: number }>` give?

- A) A ban on strings
- B) Speed-up
- C) Access to `x.length` inside the function
- D) Nothing

<details><summary>Answer</summary>

**C.** A constraint gives known properties.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens on `s.push("a")` for `Stack<number>`?

- A) The string is added
- B) A runtime error
- C) Conversion to a number
- D) A compile error

<details><summary>Answer</summary>

**D.** `T` is substituted as `number`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `<T = unknown>` mean?

- A) A default for the type parameter
- B) An assignment
- C) A constraint
- D) An error

<details><summary>Answer</summary>

**A.** Used when the argument is not given.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `first([])` return for `first<T>(xs: readonly T[]): T | undefined`?

- A) `unknown`
- B) `undefined`: `T` inferred as `never`
- C) `any`
- D) An error

<details><summary>Answer</summary>

**B.** No candidates for `T`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does the `const` modifier in `<const T>` do?

- A) Forbids inference
- B) Requires `readonly` input
- C) Keeps literals in inference
- D) Makes the function a constant

<details><summary>Answer</summary>

**C.** Like `as const` at the call.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `out T` in `interface Producer<out T>` mean?

- A) `T` is used only as input
- B) `T` is excluded
- C) `T` is optional
- D) `T` is covariant: used only as a result

<details><summary>Answer</summary>

**D.** `in` is contravariant.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to pass a constructor to a generic function?

- A) `ctor: new () => T`
- B) `ctor: T`
- C) `new T()`
- D) Impossible

<details><summary>Answer</summary>

**A.** `T` does not exist as a value.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `create<number>()` with `return {} as T` compile?

- A) `{}` is a `number`
- B) `as` does not check the value
- C) It is a compiler bug
- D) Generics are checked at runtime

<details><summary>Answer</summary>

**B.** Types are erased.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens on `pick(1, "x")` for `pick<T>(a: T, b: T)`?

- A) `T` = `unknown`
- B) `T` = `any`
- C) An error: `T` is inferred from the first argument and `"x"` does not fit it
- D) `T` = `number | string`

<details><summary>Answer</summary>

**C.** The union must be given explicitly: `pick<number | string>`.
→ [Expert theory](expert.en.md)

</details>
