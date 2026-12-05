---
title: "Quiz: Conditional types"
lang: en
track: typescript
kind: module
doc: quiz
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Conditional types

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `IsString<"abc">` for `T extends string ? "yes" : "no"`?

- A) `never`
- B) `"yes"`
- C) `"no"`
- D) `boolean`

<details><summary>Answer</summary>

**B.** A literal is assignable to `string`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is `ToArray<string | number>` for `T extends unknown ? T[] : never`?

- A) `never`
- B) `unknown[]`
- C) `string[] | number[]`
- D) `(string | number)[]`

<details><summary>Answer</summary>

**C.** A naked parameter distributes.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `T extends Promise<infer U> ? U : T` extract?

- A) The promise itself
- B) The promise's error
- C) Nothing
- D) The promise's value

<details><summary>Answer</summary>

**D.** `infer` infers `U`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `[T] extends [U]` give?

- A) A check without distribution
- B) An array of types
- C) An error
- D) Distribution

<details><summary>Answer</summary>

**A.** The wrapper turns distribution off.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why does `return x instanceof Error ? ... : ...` not compile for the result `Result<T>`?

- A) `Error` is not a type
- B) The conditional type is unresolved in the body and does not narrow
- C) `instanceof` is forbidden
- D) `async` is needed

<details><summary>Answer</summary>

**B.** `as` or overloads are needed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `Pair<{ a: string; b: number }>` return for `T extends { a: infer X; b: infer X } ? X : never`?

- A) `never`
- B) `unknown`
- C) `string | number`
- D) `string & number`

<details><summary>Answer</summary>

**C.** Covariant positions give a union.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `infer H extends number` do?

- A) Casts to `number`
- B) Forbids `infer`
- C) Nothing
- D) Constrains the inferred type

<details><summary>Answer</summary>

**D.** TS 4.7+.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to get, via a conditional type, the keys whose values are not functions?

- A) A mapping with `never` for functions and indexing `[keyof T]`
- B) `Exclude<T, Function>`
- C) `Omit<T, Function>`
- D) Impossible

<details><summary>Answer</summary>

**A.** `never` disappears on indexing.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What is `Y<any>` for `T extends string ? "s" : "n"`?

- A) `any`
- B) `"s" | "n"`
- C) `"s"`
- D) `"n"`

<details><summary>Answer</summary>

**B.** `any` gives both branches.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What results from `IsNever<never>` with `T extends never ? true : false`?

- A) `false`
- B) `boolean`
- C) `never`
- D) `true`

<details><summary>Answer</summary>

**C.** `[T] extends [never]` is needed.
→ [Expert theory](expert.en.md)

</details>
