---
title: "Quiz: Unions and narrowing"
lang: en
track: typescript
kind: module
doc: quiz
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Unions and narrowing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is available on a `string | number` value without narrowing?

- A) Only `string` methods
- B) Only the common part, for example `toString`
- C) All methods of both types
- D) Nothing

<details><summary>Answer</summary>

**B.** The rest requires narrowing.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `typeof x === "string"` narrow?

- A) All the code after it
- B) Only `const` variables
- C) `x` to `string` in the `if` branch
- D) Nothing

<details><summary>Answer</summary>

**C.** Narrowing applies in the branch.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is a union with a common `kind` field called?

- A) Conditional
- B) Indexed
- C) Mapped
- D) Discriminated

<details><summary>Answer</summary>

**D.** The field is the discriminant.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `string & number`?

- A) `never`
- B) `string | number`
- C) `unknown`
- D) `any`

<details><summary>Answer</summary>

**A.** There are no common values.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens in `default: return assertNever(s)` with a new unhandled variant?

- A) A linter warning
- B) A compile error
- C) A runtime error without warnings
- D) Nothing

<details><summary>Answer</summary>

**B.** `s` keeps the unhandled variant.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does the predicate `p is Cat` do?

- A) Casts the value to `Cat`
- B) Changes the class
- C) Narrows `p` to `Cat` in the calling code
- D) Checks the type automatically

<details><summary>Answer</summary>

**C.** Correctness is on the function author.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What will `parse(null)` return for an `unknown` parse with `typeof` and `"id" in x` branches?

- A) A runtime error
- B) `undefined`
- C) `null`
- D) The fallback value: `x !== null` protects `in`

<details><summary>Answer</summary>

**D.** `typeof null` is `"object"`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `ToArray<string | number>` for `T extends unknown ? T[] : never`?

- A) `string[] | number[]`
- B) `(string | number)[]`
- C) `never`
- D) `unknown[]`

<details><summary>Answer</summary>

**A.** Conditional types distribute.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `typeof u.v === "number"` not narrow `u` to the variant with `v: number`?

- A) `as` is needed
- B) `v` is not a literal discriminant
- C) `typeof` does not work with properties
- D) A compiler bug

<details><summary>Answer</summary>

**B.** A literal field serves as the discriminant.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to call a value of type `((x: string) => void) | ((x: number) => void)`?

- A) In any way
- B) It cannot be called
- C) With an argument fitting both parameters (`string & number`)
- D) With a string or a number

<details><summary>Answer</summary>

**C.** The parameters are intersected.
→ [Expert theory](expert.en.md)

</details>
