---
title: "Quiz: Build and monorepos"
lang: en
track: typescript
kind: module
doc: quiz
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Quiz: Build and monorepos

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Does esbuild check TypeScript types?

- A) Only `interface`
- B) No, it only strips types
- C) Yes, like `tsc`
- D) Yes, with `--bundle`

<details><summary>Answer</summary>

**B.** In the example esbuild bundled code with a type error.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which command checks types without creating files?

- A) `tsc -b`
- B) `tsc --showConfig`
- C) `tsc --noEmit`
- D) `tsc --init`

<details><summary>Answer</summary>

**C.** A typical CI check.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why set `rootDir` in TypeScript 7 when sources are in `src/`?

- A) For speed
- B) To enable `strict`
- C) It is not needed
- D) Otherwise error TS5011

<details><summary>Answer</summary>

**D.** The compiler does not guess the root.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does the `workspaces` field in `package.json` enable?

- A) Linking the repository's packages
- B) Parallel tests
- C) TypeScript builds
- D) Publishing

<details><summary>Answer</summary>

**A.** `npm install` creates links in `node_modules`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What must a project pointed to by `references` have?

- A) A `dist` folder in Git
- B) `"composite": true`
- C) `"strict": false`
- D) `"noEmit": true`

<details><summary>Answer</summary>

**B.** Otherwise error TS6306.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `tsc -b` do if `core` has an error and `app` depends on it?

- A) Ignores the error
- B) Deletes `core`
- C) Reports the error and does not build `app`
- D) Builds `app` anyway

<details><summary>Answer</summary>

**C.** The build goes in dependency order.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where does `app` take the types of `@demo/core` from?

- A) From the sources `core/src`
- B) From `@types/core`
- C) From `package-lock.json`
- D) From the `.d.ts` in the `dist` of `core`

<details><summary>Answer</summary>

**D.** The `types` condition in `exports`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `emitDeclarationOnly`?

- A) `tsc` writes only `.d.ts`
- B) `tsc` writes only `.js`
- C) A ban on declarations
- D) Watch mode

<details><summary>Answer</summary>

**A.** In that case a bundler builds the code.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is a bundler faster than `tsc` but does not find type errors?

- A) There is no difference
- B) Parses files one by one and strips types without analysis
- C) Uses a type cache
- D) It is limited to `interface`

<details><summary>Answer</summary>

**B.** There is no cross-file type analysis.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `"files": []` do in a root `tsconfig.json` with `references`?

- A) Enables `strict`
- B) Forbids `-b`
- C) The root only lists projects and compiles nothing itself
- D) Disables all projects

<details><summary>Answer</summary>

**C.** It is a "solution" file.
→ [Expert theory](expert.en.md)

</details>
