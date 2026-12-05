---
title: "Quiz: TypeScript in production"
lang: en
track: typescript
kind: module
doc: quiz
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: TypeScript in production

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `allowJs: true` do when `checkJs: false`?

- A) Renames files
- B) Includes `.js` in the project without checking
- C) Checks all `.js`
- D) Forbids `.js`

<details><summary>Answer</summary>

**B.** Checking is turned on by `checkJs` or `@ts-check`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you turn on checking for just one `.js` file?

- A) `allowJs`
- B) `noEmit`
- C) `// @ts-check` at the top of the file
- D) `// @ts-nocheck`

<details><summary>Answer</summary>

**C.** Works when `checkJs: false`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you give a parameter type in `.js`?

- A) A colon after the name
- B) `as`
- C) You cannot
- D) JSDoc `@param`

<details><summary>Answer</summary>

**D.** `.ts` syntax is not valid in `.js`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which flag forbids parameters without a type?

- A) `noImplicitAny`
- B) `strictNullChecks`
- C) `skipLibCheck`
- D) `allowJs`

<details><summary>Answer</summary>

**A.** Gives TS7006.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens to `@ts-expect-error` if the next line has no error?

- A) The line is skipped
- B) It becomes an error itself
- C) Nothing
- D) A warning in the console

<details><summary>Answer</summary>

**B.** `Unused '@ts-expect-error' directive`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is `unknown` safer than `any`?

- A) It disables `strict`
- B) It is the same
- C) It requires a check before use
- D) It is faster

<details><summary>Answer</summary>

**C.** `any` switches checking off.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a branded type do?

- A) Encrypts the value
- B) Checks the value at run time
- C) Adds a property to the object
- D) Makes structurally identical types incompatible

<details><summary>Answer</summary>

**D.** A brand exists only at the type level.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `satisfies` do?

- A) Checks the type without widening the inferred one
- B) Casts the value to the type
- C) Switches checks off
- D) Creates an interface

<details><summary>Answer</summary>

**A.** Unlike an annotation it keeps the precise type.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does turning on `checkJs` not change in emit?

- A) Comments are removed
- B) The files stay JavaScript
- C) Types are added to the output
- D) `.ts` files are created

<details><summary>Answer</summary>

**B.** The option affects checking.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does `as UserId` not replace a check?

- A) It is slow
- B) It changes the value
- C) It is an assertion to the compiler; the data is not checked
- D) It is forbidden

<details><summary>Answer</summary>

**C.** The check is done when the value is created.
→ [Expert theory](expert.en.md)

</details>
