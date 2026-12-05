---
title: "Quiz: Functions"
lang: en
track: typescript
kind: module
doc: quiz
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Functions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What will the compiler report for `add(1)` with `add(a: number, b: number)`?

- A) `b` gets `0`
- B) An error: 2 arguments expected
- C) Nothing: `b` will be `undefined`
- D) A warning

<details><summary>Answer</summary>

**B.** The number of arguments is checked.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is the type of `n` in `[1, 2].map((n) => n * 2)`?

- A) `unknown`
- B) An error: an annotation is needed
- C) `number` (from the context)
- D) `any`

<details><summary>Answer</summary>

**C.** Contextual typing.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Can `() => 42` be assigned to the type `() => void`?

- A) No: the types differ
- B) Only with a cast
- C) Only with `strict: false`
- D) Yes: the result is ignored

<details><summary>Answer</summary>

**D.** That is the rule for void callbacks.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to declare a parameter that may be omitted?

- A) `name?: string` or a default value
- B) `name: string?`
- C) `name = undefined: string`
- D) `optional name: string`

<details><summary>Answer</summary>

**A.** `?` goes after the name.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Which signature does outside code see for an overloaded function?

- A) None
- B) Only the declared overloads
- C) Only the implementation
- D) Both

<details><summary>Answer</summary>

**B.** The implementation is hidden.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `this: Counter` in parameters do?

- A) Binds `this` at runtime
- B) Nothing
- C) Sets the type of `this`, erased at compile time
- D) Adds a parameter

<details><summary>Answer</summary>

**C.** Type checking only.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `const f = () => { ok: true }` return?

- A) `{ ok: true }`
- B) A compile error
- C) `true`
- D) `undefined`: it is a block with a label

<details><summary>Answer</summary>

**D.** Parentheses `({ ok: true })` are needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How does `asserts x is string` differ from `x is string`?

- A) `asserts` throws and narrows the type after the call
- B) No difference
- C) `asserts` returns `boolean`
- D) `x is string` cannot be used in `if`

<details><summary>Answer</summary>

**A.** The first is an assertion, the second a predicate.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why can `(e: { type: "click" }) => void` not be assigned to `(e: { type: string }) => void` under `strictFunctionTypes`?

- A) Because of `this`
- B) Parameters are compared contravariantly
- C) Literals are forbidden
- D) A `void` error

<details><summary>Answer</summary>

**B.** A narrow handler would get a wider value than expected.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why are interface methods compared bivariantly?

- A) They are always `any`
- B) Because they are erased
- C) `strictFunctionTypes` does not affect them — a historical compromise
- D) It is a compiler bug

<details><summary>Answer</summary>

**C.** Compatibility of hierarchies such as `Array` is kept.
→ [Expert theory](expert.en.md)

</details>
