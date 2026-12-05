---
title: "Quiz: Declaration files"
lang: en
track: typescript
kind: module
doc: quiz
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Declaration files

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a `.d.ts` file contain?

- A) Compiler configuration
- B) Only types, no implementation
- C) Compiled JavaScript
- D) Tests

<details><summary>Answer</summary>

**B.** It describes the shape of the code.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which error occurs when importing a JavaScript module without declarations?

- A) TS2345
- B) TS1484
- C) TS7016
- D) TS2322

<details><summary>Answer</summary>

**C.** "Could not find a declaration file for module".
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where are types published for packages without their own declarations?

- A) `types-name`
- B) In `package-lock.json`
- C) In `node_modules/.bin`
- D) `@types/name`

<details><summary>Answer</summary>

**D.** The DefinitelyTyped project.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which declaration creates a global name also available as `globalThis.NAME`?

- A) `declare var NAME`
- B) `declare const NAME`
- C) `declare let NAME`
- D) `declare type NAME`

<details><summary>Answer</summary>

**A.** `const` and `let` do not land on `globalThis`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `declare module "*.svg"` do?

- A) Nothing
- B) Describes all imports matching the pattern
- C) Includes SVG in the build
- D) Creates a file

<details><summary>Answer</summary>

**B.** Types for bundler assets.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to add a field to an interface from another module?

- A) Edit `node_modules`
- B) Impossible
- C) `declare module "path" { interface X { … } }` in a module file
- D) Redefine `type X`

<details><summary>Answer</summary>

**C.** Interfaces merge.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happens with two `interface Box` with different fields in the same scope?

- A) A duplicate error
- B) The second is ignored
- C) The first is ignored
- D) They merge into one

<details><summary>Answer</summary>

**D.** That is declaration merging.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `skipLibCheck: true` do?

- A) Skips checking `.d.ts` files
- B) Skips the build
- C) Disables `strict`
- D) Removes declarations

<details><summary>Answer</summary>

**A.** Speeds up checking, hiding declaration errors.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is a name from `globals.d.ts` unavailable if the file has `import type …`?

- A) `skipLibCheck` is needed
- B) The file became a module, not a script
- C) The import erases declarations
- D) It is a compiler bug

<details><summary>Answer</summary>

**B.** Globals are then declared in `declare global`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Does the compiler check that a `.d.ts` matches the real JavaScript?

- A) Yes, with `declaration`
- B) Yes, with `skipLibCheck: false`
- C) No
- D) Yes, under `strict`

<details><summary>Answer</summary>

**C.** A mismatch shows only at run time.
→ [Expert theory](expert.en.md)

</details>
