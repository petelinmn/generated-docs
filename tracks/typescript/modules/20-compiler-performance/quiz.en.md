---
title: "Quiz: Compiler performance"
lang: en
track: typescript
kind: module
doc: quiz
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: Compiler performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which flag prints the number of files, lines, types and instantiations?

- A) `--init`
- B) `--extendedDiagnostics`
- C) `--listFiles`
- D) `--showConfig`

<details><summary>Answer</summary>

**B.** It also prints time and memory.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why does a one-line project have tens of thousands of declaration lines?

- A) Because of `strict`
- B) Because of `target`
- C) The built-in `lib` files (including the DOM) are included
- D) It is a compiler bug

<details><summary>Answer</summary>

**C.** `lib: ["es2023"]` cuts them.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is stored in the `.tsbuildinfo` file?

- A) Compiled JavaScript
- B) Logs
- C) Keys
- D) Information for incremental checking

<details><summary>Answer</summary>

**D.** The next run checks only what changed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `skipLibCheck: true` do?

- A) Skips checking `.d.ts`
- B) Disables `strict`
- C) Removes `lib`
- D) Skips `.ts`

<details><summary>Answer</summary>

**A.** Errors in declarations become invisible.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does a growing Instantiations counter show?

- A) More tests
- B) More substitutions of parameters into generic types
- C) More files
- D) More disk memory

<details><summary>Answer</summary>

**B.** A typical sign of heavy recursive types.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How many members are in `` `${L}${L}${L}${L}` `` with 10 variants of `L`?

- A) 100
- B) 1,000
- C) 10,000
- D) 40

<details><summary>Answer</summary>

**C.** 10⁴ — a Cartesian product.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `isolatedDeclarations` require?

- A) No exports
- B) Only `any`
- C) A single file
- D) Explicit types on exports

<details><summary>Answer</summary>

**D.** Then `.d.ts` is built from one file.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What speed problem do project references solve?

- A) Only the affected projects are rebuilt
- B) Speed up `npm install`
- C) Enable the browser cache
- D) Disable checking

<details><summary>Answer</summary>

**A.** `tsc -b` skips up-to-date projects.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why are complex types in a public API especially expensive?

- A) Because of `skipLibCheck`
- B) Every user of the library repeats their checking
- C) They are forbidden in `.d.ts`
- D) They violate `strict`

<details><summary>Answer</summary>

**B.** The price is multiplied.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why are counters better than time when comparing speed?

- A) Time is not measured
- B) Counters are more precise in seconds
- C) Time changes from run to run
- D) Counters print faster

<details><summary>Answer</summary>

**C.** Types and Instantiations are reproducible.
→ [Expert theory](expert.en.md)

</details>
