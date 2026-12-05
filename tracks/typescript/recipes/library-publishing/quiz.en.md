---
title: "Quiz: Library publishing"
lang: en
track: typescript
kind: recipe
doc: quiz
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Quiz: Library publishing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the `exports` field define?

- A) The scripts
- B) The package's public entry points
- C) The list of dependencies
- D) The version

<details><summary>Answer</summary>

**B.** Everything else is closed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which command shows the package contents without publishing?

- A) `npm ls`
- B) `npm audit`
- C) `npm pack --dry-run`
- D) `npm publish`

<details><summary>Answer</summary>

**C.** The archive files without uploading.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does the `files` field do?

- A) Sets the entry point
- B) Points to tests
- C) Turns on `.d.ts`
- D) Limits the package contents

<details><summary>Answer</summary>

**D.** `package.json` is always included.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which `tsc` option creates `.d.ts`?

- A) `declaration`
- B) `sourceMap`
- C) `noEmit`
- D) `allowJs`

<details><summary>Answer</summary>

**A.** Next to the JavaScript.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does importing `mylib/dist/internal.js` give if it is not in `exports`?

- A) A warning
- B) `ERR_PACKAGE_PATH_NOT_EXPORTED`
- C) A successful import
- D) `undefined`

<details><summary>Answer</summary>

**B.** An intentional protection.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is `types` put before `default`?

- A) npm requires it
- B) It makes no difference
- C) Conditions are checked in order
- D) It is faster

<details><summary>Answer</summary>

**C.** `default` matches everything.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you check the package types from the consumer's side?

- A) Run the tests
- B) Eyeball `package.json`
- C) You cannot
- D) A separate file that imports the package by name

<details><summary>Answer</summary>

**D.** A type error is visible thanks to `.d.ts`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What always goes into the package?

- A) `package.json`
- B) `src/`
- C) `tsconfig.json`
- D) Tests

<details><summary>Answer</summary>

**A.** The rest follows `files`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What is `.d.cts` for?

- A) For source maps
- B) Declarations for CommonJS consumers
- C) For Deno
- D) For tests

<details><summary>Answer</summary>

**B.** It corresponds to `.cjs`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is the risk of dual delivery?

- A) Loss of types
- B) Publishing becomes impossible
- C) Two copies of a module with different state
- D) A longer build

<details><summary>Answer</summary>

**C.** ESM and CommonJS load separate instances.
→ [Expert theory](expert.en.md)

</details>
