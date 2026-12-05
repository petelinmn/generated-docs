---
title: "Quiz: Environment and tools"
lang: en
track: typescript
kind: module
doc: quiz
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Environment and tools

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `tsc --noEmit` do?

- A) Deletes the output
- B) Checks types and writes no files
- C) Writes only `.d.ts`
- D) Runs the program

<details><summary>Answer</summary>

**B.** Running is a separate step (`node`, `tsx`).
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What remains of type annotations in `tsc` output?

- A) Runtime checks
- B) Metadata for `typeof`
- C) Nothing: they are erased
- D) Comments with types

<details><summary>Answer</summary>

**C.** Types exist only at compile time.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Does `node app.ts` check types?

- A) Yes, like `tsc`
- B) Only in strict mode
- C) Only for `interface`
- D) No, it only erases them

<details><summary>Answer</summary>

**D.** Node.js replaces annotations with whitespace without checking.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is the default of `strict` in TypeScript 7.0?

- A) `true`
- B) `false`
- C) Depends on `target`
- D) Enabled only by `--init`

<details><summary>Answer</summary>

**A.** The default used to be `false`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why does `node enum.ts` fail?

- A) The `.mts` extension is needed
- B) `enum` emits code, but Node.js can only erase
- C) The `enum` has a type error
- D) `tsconfig.json` is missing

<details><summary>Answer</summary>

**B.** Ways out: `--experimental-transform-types`, `tsx` or an `as const` object.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `erasableSyntaxOnly` do?

- A) Erases `.d.ts`
- B) Disables type checking
- C) Forbids syntax that needs code generation
- D) Removes unused types

<details><summary>Answer</summary>

**C.** Error TS1294 on `enum`, parameter properties and `namespace` with code.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happens with `import { User } from "./types.ts"` when `User` is an interface and you run `node main.ts`?

- A) It works: the import is erased
- B) A `tsc` compile error
- C) A warning
- D) A run error: the module has no export `User`

<details><summary>Answer</summary>

**D.** Use `import { type User }` or `import type`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `tsc a.ts` give in a folder with `tsconfig.json` in 7.0?

- A) Error TS5112: `--ignoreConfig` is needed
- B) Compilation with defaults
- C) Compilation per `tsconfig.json`
- D) Running the file

<details><summary>Answer</summary>

**A.** Previously `tsconfig.json` was silently ignored.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Does `tsc` write `.js` on a type error?

- A) Only without `outDir`
- B) Yes, unless `noEmitOnError` is on
- C) No, never
- D) Only with `strict`

<details><summary>Answer</summary>

**B.** The exit code is non-zero anyway.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is `node:fs` not found without `types`?

- A) `node:` is an unsupported prefix
- B) `moduleResolution: classic` is needed
- C) In 7.0 `types` defaults to `[]`
- D) `@types/node` is never installed

<details><summary>Answer</summary>

**C.** Fix: `"types": ["node"]`.
→ [Expert theory](expert.en.md)

</details>
