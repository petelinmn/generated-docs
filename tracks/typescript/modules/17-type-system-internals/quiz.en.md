---
title: "Quiz: Type system internals"
lang: en
track: typescript
kind: module
doc: quiz
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Type system internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Is an object of a class with fields `x, y, z` assignable to a variable of type `{ x: number; y: number }`?

- A) Only through `as`
- B) Yes: typing is structural
- C) No: the extra field `z`
- D) Only with `strict: false`

<details><summary>Answer</summary>

**B.** A variable gets no excess property check.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is the type of `let a = "x"`?

- A) `unknown`
- B) `never`
- C) `string`
- D) `"x"`

<details><summary>Answer</summary>

**C.** `let` widens the literal.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `satisfies` do?

- A) Casts the value to the type
- B) Widens the type
- C) Nothing
- D) Checks the value while keeping its exact type

<details><summary>Answer</summary>

**D.** An annotation, by contrast, widens the type.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Is `never` assignable to a variable of type `string`?

- A) Yes
- B) No
- C) Only with `any`
- D) Only through `!`

<details><summary>Answer</summary>

**A.** `never` is a subtype of every type.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens with `const bad: Handler<Animal> = onDog` (`Handler<T> = (x: T) => void`, `strictFunctionTypes`)?

- A) A run-time error
- B) An error: parameters are contravariant
- C) It compiles
- D) Only a warning

<details><summary>Answer</summary>

**B.** A `Dog` handler does not accept any `Animal`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How does a method `put(x: T): void` differ from a property `put: (x: T) => void`?

- A) A method is faster
- B) A property cannot be called
- C) Method parameters are compared bivariantly
- D) No difference

<details><summary>Answer</summary>

**C.** This is for compatibility with real APIs.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does the brand `string & { __brand: "UserId" }` solve?

- A) Encrypts the value
- B) Checks the format at run time
- C) Speeds up comparison
- D) Prevents substituting a plain string for `UserId`

<details><summary>Answer</summary>

**D.** A brand exists only in types.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does the annotation `interface P<out T>` give?

- A) Explicit covariance of `T`
- B) Explicit contravariance
- C) Privacy of `T`
- D) Nothing

<details><summary>Answer</summary>

**A.** The compiler checks it against the members.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `Dog[]` assignable to `Animal[]` although it is unsafe?

- A) Because of `any`
- B) Arrays are covariant for convenience
- C) It is a compiler bug
- D) Because of `strictFunctionTypes`

<details><summary>Answer</summary>

**B.** The remedy is `readonly Animal[]`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does the check `Equal<typeof t, readonly [1, "a"]>` give for `tuple(1, "a")` with `<const T extends readonly unknown[]>`?

- A) A compile error
- B) `never`
- C) `true`
- D) `false`

<details><summary>Answer</summary>

**C.** `const` on a type parameter infers literals.
→ [Expert theory](expert.en.md)

</details>
