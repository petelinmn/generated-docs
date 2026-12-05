---
title: "Quiz: Basic types"
lang: en
track: typescript
kind: module
doc: quiz
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Basic types

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What will the compiler report for `let count: number = 1; count = "two";`?

- A) The variable becomes `any`
- B) An error: `string` is not assignable to `number`
- C) Nothing: `let` allows any type
- D) A warning at runtime

<details><summary>Answer</summary>

**B.** The annotation fixes the variable type.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which type is right for a string?

- A) `Str`
- B) `text`
- C) `string`
- D) `String`

<details><summary>Answer</summary>

**C.** `String` is the wrapper object type.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `point[2]` give for `[number, number]`?

- A) `undefined`
- B) `any`
- C) `number`
- D) A compile error: there is no element at index 2

<details><summary>Answer</summary>

**D.** The tuple length is part of the type.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What can be done with a value of type `unknown` without narrowing?

- A) Almost nothing: assign to `unknown`/`any`, compare
- B) Call any method
- C) Read any property
- D) Assign to `number`

<details><summary>Answer</summary>

**A.** That is why `unknown` is safer than `any`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is the type of `l` in `let l = "up"`?

- A) `unknown`
- B) `string`
- C) `"up"`
- D) `any`

<details><summary>Answer</summary>

**B.** For `let` the literal widens.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `as const` do to `[1, 2, 3]`?

- A) Gives `number[]`
- B) Nothing
- C) Gives `readonly [1, 2, 3]`
- D) Freezes the array at runtime

<details><summary>Answer</summary>

**C.** Only the type, not `Object.freeze`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happens on `const n: number = 42; const c: Color = n;` for a numeric `enum Color`?

- A) A compile error
- B) A runtime error
- C) `c` becomes `Color.Red`
- D) It compiles

<details><summary>Answer</summary>

**D.** Numeric enums accept any value of type `number`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why assign the value in the `default` branch to a `never` variable?

- A) To get an error if a new variant is added
- B) To speed up the code
- C) To free memory
- D) It is a syntactic necessity

<details><summary>Answer</summary>

**A.** An exhaustive check.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 How does `{}` differ from `object`?

- A) `{}` is only an empty object
- B) `{}` accepts primitives, `object` does not
- C) No difference
- D) `object` accepts `null`

<details><summary>Answer</summary>

**B.** `{}` means "not `null` and not `undefined`".
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does `erasableSyntaxOnly` forbid `enum`?

- A) `enum` is slow
- B) Because of `strict`
- C) `enum` produces runtime code and the flag allows only type erasure
- D) `enum` is deprecated

<details><summary>Answer</summary>

**C.** Needed to run `.ts` in Node.js without a build.
→ [Expert theory](expert.en.md)

</details>
