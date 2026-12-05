---
title: "Quiz: Classes"
lang: en
track: typescript
kind: module
doc: quiz
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Classes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What will the compiler report for a field `name: string` not initialized in the constructor (under `strict`)?

- A) The field becomes `undefined`
- B) An error: the property has no initializer
- C) Nothing
- D) A warning

<details><summary>Answer</summary>

**B.** `strictPropertyInitialization`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is a `protected` member accessible?

- A) Only in the class
- B) Only in the module
- C) In the class and subclasses
- D) Everywhere

<details><summary>Answer</summary>

**C.** `private` is only in the class itself.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does an `abstract` method give?

- A) A fast method
- B) A private method
- C) A static method
- D) A declaration without implementation: a subclass must implement it

<details><summary>Answer</summary>

**D.** An abstract class cannot be instantiated.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Can `this` be used in a subclass constructor before `super()`?

- A) No: an error
- B) Yes
- C) Only fields
- D) Only methods

<details><summary>Answer</summary>

**A.** The base part is initialized first.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Is TypeScript `private` visible at runtime?

- A) Only for methods
- B) Yes: it is erased, the field is accessible
- C) No: protected
- D) Only in Node.js

<details><summary>Answer</summary>

**B.** Protection needs `#field`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happens with `override missing()` when the base class has no such method?

- A) Nothing
- B) A runtime warning
- C) A compile error
- D) The method is added

<details><summary>Answer</summary>

**C.** That is how typos are caught.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Are `class A { x = 1 }` and `class B { x = 1 }` compatible?

- A) No: different classes
- B) Only via `implements`
- C) Only with `as`
- D) Yes: structural typing

<details><summary>Answer</summary>

**D.** With a `private` member — no.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does a method `add(p): this` return in a subclass?

- A) The subclass type
- B) The base class type
- C) `any`
- D) `void`

<details><summary>Answer</summary>

**A.** A polymorphic `this`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `new Child()` print if `hook`, called in the base constructor, reads the subclass field `value = 1`?

- A) `null`
- B) `undefined`: the field is not initialized yet
- C) `1`
- D) An error

<details><summary>Answer</summary>

**B.** Subclass fields are set after `super()`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does `erasableSyntaxOnly` forbid parameter properties?

- A) They are unsafe
- B) They slow things down
- C) They produce runtime code
- D) They are deprecated

<details><summary>Answer</summary>

**C.** Needed to run `.ts` by type erasure.
→ [Expert theory](expert.en.md)

</details>
