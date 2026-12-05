---
title: "Quiz: tsx"
lang: en
track: typescript
kind: library
doc: quiz
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: tsx

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `tsx file.ts` do?

- A) Publishes a package
- B) Runs the file without a separate compilation
- C) Checks types
- D) Creates `dist/`

<details><summary>Answer</summary>

**B.** Types are erased.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens to code with `const n: number = "x"`?

- A) It will hang
- B) It will fix the type
- C) tsx will run it
- D) tsx will report a type error

<details><summary>Answer</summary>

**C.** `tsc` does the checking.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which extension gives CommonJS?

- A) `.mts`
- B) `.d.ts`
- C) `.tsx`
- D) `.cts`

<details><summary>Answer</summary>

**D.** In it `typeof require` is `function`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where are the command-line arguments?

- A) `process.argv.slice(2)`
- B) `process.args`
- C) `import.meta.args`
- D) `env.ARGS`

<details><summary>Answer</summary>

**A.** As in Node.js.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What about `enum` in `node file.ts` and in tsx?

- A) Works only in node
- B) An error in node, works in tsx
- C) Works everywhere
- D) An error everywhere

<details><summary>Answer</summary>

**B.** Built-in type stripping does not generate code.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you write `paths` in TypeScript 7?

- A) With absolute disk paths
- B) You cannot
- C) Relative to `tsconfig.json`, without `baseUrl`
- D) Only with `baseUrl`

<details><summary>Answer</summary>

**C.** `baseUrl` is removed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you attach tsx to plain `node`?

- A) `node --tsx file.ts`
- B) `node -r ts`
- C) You cannot
- D) `node --import tsx file.ts`

<details><summary>Answer</summary>

**D.** A loader for module hooks.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What replaces `enum` without losing type safety?

- A) An `as const` object and a type from its values
- B) `any`
- C) `Symbol`
- D) Nothing

<details><summary>Answer</summary>

**A.** Works in any mode.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does tsx not replace a build for publishing?

- A) It is slower than `tsc` at checking
- B) Consumers get sources with no declarations and depend on a loader
- C) It does not support ESM
- D) It is forbidden

<details><summary>Answer</summary>

**B.** JavaScript and `.d.ts` are published.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What stays the job of `tsc --noEmit` when using tsx?

- A) Resolving `paths`
- B) Erasing types
- C) Type checking
- D) Running

<details><summary>Answer</summary>

**C.** tsx only erases types.
→ [Expert theory](expert.en.md)

</details>
