---
title: "Quiz: Utility types"
lang: en
track: typescript
kind: module
doc: quiz
slug: 09-utility-types
part: 2
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Utility types

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `Partial<User>` do?

- A) Makes properties `null`
- B) Makes all properties optional
- C) Removes properties
- D) Makes properties `readonly`

<details><summary>Answer</summary>

**B.** For patches and partial updates.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which type selects the keys `"id" | "name"` from `User`?

- A) `Partial<User>`
- B) `Record<User, string>`
- C) `Pick<User, "id" | "name">`
- D) `Omit<User, "id" | "name">`

<details><summary>Answer</summary>

**C.** `Omit` does the opposite.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `Record<"a" | "b", number>` give?

- A) An array of two numbers
- B) An object with any keys
- C) An error
- D) An object with required `a` and `b` of type `number`

<details><summary>Answer</summary>

**D.** The key set is fixed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to get the type of a function's parameters?

- A) `Parameters<typeof f>`
- B) `ReturnType<typeof f>`
- C) `Args<f>`
- D) `typeof f[0]`

<details><summary>Answer</summary>

**A.** The result is a tuple.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens with `Omit<User, "idd">` if there is no such key?

- A) The result is `never`
- B) Nothing is excluded, no error
- C) A compile error
- D) `id` is excluded

<details><summary>Answer</summary>

**B.** `Omit` accepts any key.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Is `Readonly<T>` deep?

- A) Only for arrays
- B) Only for classes
- C) No, top level only
- D) Yes

<details><summary>Answer</summary>

**C.** Nested objects are mutable.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is `NoInfer<T>` for?

- A) To disable types
- B) To make the type `any`
- C) To forbid generics
- D) So that a position does not affect the inference of `T`

<details><summary>Answer</summary>

**D.** TS 5.4+.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to get the value that an async `load` returns?

- A) `Awaited<ReturnType<typeof load>>`
- B) `ReturnType<typeof load>`
- C) `Promise<typeof load>`
- D) `typeof load`

<details><summary>Answer</summary>

**A.** `ReturnType` gives `Promise<…>`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `Omit<A | B, "k">` lose the distinction between variants?

- A) `Omit` erases types
- B) It does not distribute: `keyof (A | B)` is the common keys
- C) It is a compiler bug
- D) `Omit` works only with classes

<details><summary>Answer</summary>

**B.** A distributive version is needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How is `Uppercase<S>` implemented?

- A) By a mapped type
- B) By the `toUpperCase` function
- C) Built into the compiler (intrinsic)
- D) By a recursive conditional type

<details><summary>Answer</summary>

**C.** It cannot be expressed in the type language.
→ [Expert theory](expert.en.md)

</details>
