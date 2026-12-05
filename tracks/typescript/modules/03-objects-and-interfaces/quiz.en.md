---
title: "Quiz: Objects and interfaces"
lang: en
track: typescript
kind: module
doc: quiz
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Objects and interfaces

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What will the compiler report for `const u: User = { id: 1, name: "Ann", admin: true }` if `User` has no `admin`?

- A) The property will be removed
- B) An excess property error
- C) Nothing
- D) A warning

<details><summary>Answer</summary>

**B.** A fresh literal is checked strictly.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Does a class instance with a field `id: number` fit `interface HasId { id: number }`?

- A) No: a class is not an object
- B) Only if the class inherits the interface
- C) Yes: typing is structural
- D) No: `implements` is needed

<details><summary>Answer</summary>

**C.** `implements` is only a check.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `email?: string` mean?

- A) A read-only property
- B) The property may be `null`
- C) The property is removed
- D) The property is optional: `string | undefined`

<details><summary>Answer</summary>

**D.** The question mark means optional.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to describe a "string → number" dictionary?

- A) `{ [key: string]: number }` or `Record<string, number>`
- B) `{ string: number }`
- C) `Map<number>`
- D) `number[string]`

<details><summary>Answer</summary>

**A.** That is an index signature.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens with two `type Config = ...` with the same name?

- A) A warning
- B) A duplicate error
- C) A merge
- D) The last wins

<details><summary>Answer</summary>

**B.** Only interfaces merge.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `readonly items: string[]` do?

- A) Forbids reading
- B) Makes the array a tuple
- C) Forbids assigning `items` but `items.push` is allowed
- D) Freezes the array

<details><summary>Answer</summary>

**C.** `readonly` is shallow.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `noUncheckedIndexedAccess` give?

- A) Speeds up compilation
- B) Forbids index signatures
- C) Enables `strict`
- D) Adds `undefined` to the index access result

<details><summary>Answer</summary>

**D.** A value at the key may be missing.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `keyof { id: number; name: string }`?

- A) `"id" | "name"`
- B) `string`
- C) `number | string`
- D) `("id", "name")`

<details><summary>Answer</summary>

**A.** It is a union of names.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What is the type of property `a` in `{ a: string } & { a: number }`?

- A) A compile error on declaration
- B) `never`
- C) `string | number`
- D) `unknown`

<details><summary>Answer</summary>

**B.** The intersection `string & number` is empty.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is `interface extends` usually faster than `&`?

- A) It is erased earlier
- B) No difference
- C) Interfaces are named types: cached and compared by reference
- D) It is not checked

<details><summary>Answer</summary>

**C.** Intersections are recomputed.
→ [Expert theory](expert.en.md)

</details>
