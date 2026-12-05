---
title: "Quiz: Type-level programming"
lang: en
track: typescript
kind: module
doc: quiz
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Type-level programming

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What plays the role of a loop in types?

- A) `typeof`
- B) Recursion
- C) `for`
- D) `keyof`

<details><summary>Answer</summary>

**B.** Recursive conditional types.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you get the length of a tuple `T` at the type level?

- A) `keyof T`
- B) `T.length`
- C) `T["length"]`
- D) `length<T>`

<details><summary>Answer</summary>

**C.** It is a numeric literal for a tuple.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `Head<[1, 2, 3]>` give for `T extends readonly [infer H, ...unknown[]] ? H : never`?

- A) `[2, 3]`
- B) `never`
- C) `number`
- D) `1`

<details><summary>Answer</summary>

**D.** `infer H` captures the first element.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `CamelCase<"user_first_name">` from the example give?

- A) `"userFirstName"`
- B) `"user_first_name"`
- C) `string`
- D) `never`

<details><summary>Answer</summary>

**A.** Recursion over `_` and `Capitalize`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `get(cfg, "db.nope")` give if `P extends Paths<T>`?

- A) `any`
- B) A compile error
- C) `undefined`
- D) `never`

<details><summary>Answer</summary>

**B.** The path is not in the union of allowed ones.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `...p: E[K] extends undefined ? [] : [E[K]]` do in `emit`?

- A) Forbids the call
- B) Nothing
- C) Removes the argument for events without data
- D) Makes all arguments optional

<details><summary>Answer</summary>

**C.** For `undefined` the argument tuple is empty.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `Count<1000>` (tail recursion) give in TypeScript 7.0.2?

- A) The type `1000`
- B) `never`
- C) `any`
- D) Error TS2589

<details><summary>Answer</summary>

**D.** 900 still passes.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What marks a brand type with a `unique symbol` in the key?

- A) The marker cannot be faked with an ordinary property
- B) It is faster
- C) It is checked at run time
- D) It encrypts the value

<details><summary>Answer</summary>

**A.** The key is a unique symbol.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why are `IsUnion` and `UnionToIntersection` risky in public APIs?

- A) They do not work with `string`
- B) The result depends on distribution, contravariance and order
- C) They are too slow
- D) They are forbidden

<details><summary>Answer</summary>

**B.** Type tests are needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What causes TS2589?

- A) A missing `strict`
- B) A wrong `module`
- C) A too deep or infinite expansion of a type
- D) A syntax error

<details><summary>Answer</summary>

**C.** "Type instantiation is excessively deep".
→ [Expert theory](expert.en.md)

</details>
