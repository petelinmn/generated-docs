---
title: "Quiz: Mapped and template types"
lang: en
track: typescript
kind: module
doc: quiz
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Mapped and template types

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `keyof { id: number; name: string }`?

- A) `["id", "name"]`
- B) `"id" | "name"`
- C) `string`
- D) `number | string`

<details><summary>Answer</summary>

**B.** A union of key literals.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to get a union of values from `const roles = ["a", "b"] as const`?

- A) `typeof roles`
- B) `roles[]`
- C) `(typeof roles)[number]`
- D) `keyof roles`

<details><summary>Answer</summary>

**C.** Indexing by `number`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `{ [K in keyof T]-?: T[K] }` do?

- A) Makes properties optional
- B) Removes properties
- C) Makes `readonly`
- D) Makes all properties required

<details><summary>Answer</summary>

**D.** `-?` removes optionality.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `` `${"a" | "b"}-${1 | 2}` ``?

- A) `"a-1" | "a-2" | "b-1" | "b-2"`
- B) `"a-1"`
- C) `string`
- D) `never`

<details><summary>Answer</summary>

**A.** The Cartesian product.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens to a key if `as` in a mapping returns `never`?

- A) The key stays
- B) The key is excluded
- C) An error
- D) The key becomes `unknown`

<details><summary>Answer</summary>

**B.** That is how keys are filtered.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is `Capitalize<string & K>` for?

- A) To remove `readonly`
- B) To convert to a number
- C) To keep only string keys
- D) To speed up compilation

<details><summary>Answer</summary>

**C.** `K` may be a `symbol`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does the mapping `{ [K in keyof T]: T[K] }` give for `T = [number, string]`?

- A) An object with keys `"0"`, `"1"`
- B) `never`
- C) The array `(number | string)[]`
- D) The tuple `[number, string]`

<details><summary>Answer</summary>

**D.** Homomorphic mappings keep tuples.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does the type `` `${number}px` `` describe?

- A) Strings of the form number + `px`
- B) Only `"0px"`
- C) Any string
- D) A number

<details><summary>Answer</summary>

**A.** `"12.5px"` fits, `"abcpx"` does not.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `Object.keys(user)` not return `(keyof User)[]`?

- A) Because of `strict`
- B) At runtime the object may have extra keys
- C) It is a bug
- D) `Object.keys` is deprecated

<details><summary>Answer</summary>

**B.** Structural typing allows extra properties.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens with a template type with the product of two unions of 1000 members?

- A) The type becomes `string`
- B) The type becomes `never`
- C) An error: the union is too large
- D) Compiles instantly

<details><summary>Answer</summary>

**C.** The product of 1,000,000 exceeds the limit.
→ [Expert theory](expert.en.md)

</details>
