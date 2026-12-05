---
title: "Quiz: Modules and tsconfig"
lang: en
track: typescript
kind: module
doc: quiz
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Modules and tsconfig

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which path must be written in a `.ts` file with `module: nodenext` to import `util.ts`?

- A) `util`
- B) `./util.js`
- C) `./util.ts`
- D) `./util`

<details><summary>Answer</summary>

**B.** The extension of the output file.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens to `import type { T } from "./a.js"` on compilation?

- A) It loads the module at runtime
- B) It causes an error
- C) It is erased from JavaScript
- D) It becomes a `require`

<details><summary>Answer</summary>

**C.** Type imports do not reach the output.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `strict` do by default in TypeScript 7?

- A) It is off
- B) It is on only in `--init`
- C) It works only for classes
- D) It is on without configuration

<details><summary>Answer</summary>

**D.** An implicit `any` is an error without a `tsconfig`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to see the resulting configuration with `extends` applied?

- A) `tsc --showConfig`
- B) `tsc --init`
- C) `tsc --version`
- D) `tsc --listFiles`

<details><summary>Answer</summary>

**A.** `--showConfig` prints the resulting configuration.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What decides the format of a `.ts` file with `nodenext`?

- A) The first line of the file
- B) The `type` field of the nearest `package.json`
- C) The `target` option
- D) The folder name

<details><summary>Answer</summary>

**B.** For `.mts`/`.cts` the format is given by the extension.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `verbatimModuleSyntax` give?

- A) It enables bundling
- B) It converts ESM to CommonJS
- C) It requires `import type` for types and keeps the other imports
- D) It removes all imports

<details><summary>Answer</summary>

**C.** That is how single-file transpilers know what to erase.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Does `tsc` rewrite `@lib/util.js` from `paths` into a relative path in the output file?

- A) Yes, always
- B) Yes, with `outDir`
- C) Yes, with `declaration`
- D) No

<details><summary>Answer</summary>

**D.** The bundler or loader must understand aliases.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `a[5]` return for `number[]` with `noUncheckedIndexedAccess`?

- A) `number | undefined`
- B) `number`
- C) `never`
- D) `unknown`

<details><summary>Answer</summary>

**A.** The option adds `undefined` to elements.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What happens with `import "./nothing.js"` for a missing file in TypeScript 7.0.2?

- A) The file is created automatically
- B) Error TS2882
- C) Nothing: side-effect imports are not checked
- D) A runtime warning

<details><summary>Answer</summary>

**B.** `noUncheckedSideEffectImports` is on by default.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens to `moduleResolution: "node10"` in TypeScript 7?

- A) It is replaced by `bundler`
- B) It is ignored
- C) An error: the value is removed
- D) It works as before

<details><summary>Answer</summary>

**C.** TS5108: Option has been removed.
→ [Expert theory](expert.en.md)

</details>
