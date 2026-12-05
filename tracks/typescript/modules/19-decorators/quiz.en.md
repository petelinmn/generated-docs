---
title: "Quiz: Decorators"
lang: en
track: typescript
kind: module
doc: quiz
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Decorators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Is a compiler flag needed for standard TypeScript 5+ decorators?

- A) Yes, `emitDecoratorMetadata`
- B) No
- C) Yes, `experimentalDecorators`
- D) Yes, `strictDecorators`

<details><summary>Answer</summary>

**B.** The flag is needed only for the old mechanism.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does a method decorator return to replace the method?

- A) A string with the name
- B) A class
- C) A new function
- D) `void`

<details><summary>Answer</summary>

**C.** The returned function replaces the method.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Can a method parameter be decorated with a standard decorator?

- A) Yes
- B) Only in `strict`
- C) Only in a constructor
- D) No, error TS1206

<details><summary>Answer</summary>

**D.** Only the old mechanism supports parameters.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does the context object describe?

- A) The kind of element, the name and flags (`static`, `private`)
- B) Only the value type
- C) The file with the class
- D) The TypeScript version

<details><summary>Answer</summary>

**A.** Also `addInitializer` and `metadata`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 In what order will `@factory("A") @factory("B") m() {}` run?

- A) Randomly
- B) factory calls: A, B; application: B, A
- C) All: B, A
- D) All: A, B

<details><summary>Answer</summary>

**B.** Expressions top to bottom, application bottom to top.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does a field decorator receive as the first argument?

- A) The class
- B) The instance
- C) `undefined`
- D) The field value

<details><summary>Answer</summary>

**C.** The value appears when an instance is created.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `accessor` before a field do?

- A) Makes the field public
- B) Makes the field `static`
- C) Nothing
- D) Creates an auto-accessor with private storage

<details><summary>Answer</summary>

**D.** A decorator can intercept `get` and `set`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `context.addInitializer` for?

- A) To run code when an instance is created
- B) To add a method to the class
- C) To set a default value
- D) To forbid inheritance

<details><summary>Answer</summary>

**A.** For example binding `this`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `Api[Symbol.metadata]` return for two methods with `context.metadata[name] = method`?

- A) An error
- B) An object with the entries of both methods
- C) `undefined`
- D) Only the last method

<details><summary>Answer</summary>

**B.** Metadata is shared by all decorators of the class.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How is `emitDecoratorMetadata` related to standard decorators?

- A) Enables them
- B) Does not exist
- C) It is an option of experimental decorators; standard ones use `context.metadata`
- D) Mandatory

<details><summary>Answer</summary>

**C.** The mechanisms are incompatible.
→ [Expert theory](expert.en.md)

</details>
