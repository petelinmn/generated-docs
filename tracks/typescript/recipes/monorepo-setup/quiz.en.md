---
title: "Quiz: Monorepo setup"
lang: en
track: typescript
kind: recipe
doc: quiz
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Quiz: Monorepo setup

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which `package.json` field declares npm monorepo packages?

- A) `modules`
- B) `workspaces`
- C) `packages`
- D) `projects`

<details><summary>Answer</summary>

**B.** For example `["packages/*"]`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the root `tsconfig.json` of a monorepo contain?

- A) Scripts
- B) Dependencies
- C) Only references to projects
- D) All sources

<details><summary>Answer</summary>

**C.** `"files": []` and `references`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you inherit shared settings?

- A) `import` in `tsconfig`
- B) By copying
- C) You cannot
- D) `extends` in `tsconfig.json`

<details><summary>Answer</summary>

**D.** `tsconfig.base.json`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which command builds the project graph?

- A) `tsc -b`
- B) `tsc -p`
- C) `tsc --watch`
- D) `tsc --noEmit`

<details><summary>Answer</summary>

**A.** Build mode.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens on a repeated `tsc -b` if nothing changed?

- A) A cleanup
- B) Nothing is rebuilt
- C) Everything is rebuilt
- D) An error

<details><summary>Answer</summary>

**B.** The projects are up to date.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `tsc -b --clean` remove?

- A) `node_modules`
- B) `package.json`
- C) The build output of the graph's projects
- D) Sources

<details><summary>Answer</summary>

**C.** `dist` and `.tsbuildinfo`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a dependent project read from the built one?

- A) `.ts` sources
- B) Tests
- C) Source maps
- D) `.d.ts` files

<details><summary>Answer</summary>

**D.** That is why `declaration` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is needed after adding a new package to `workspaces`?

- A) `npm install`
- B) Nothing
- C) `npm publish`
- D) A reboot

<details><summary>Answer</summary>

**A.** It creates the links.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Are circular references between projects allowed?

- A) Only in `composite`
- B) No
- C) Yes
- D) Only in two projects

<details><summary>Answer</summary>

**B.** The graph must be acyclic.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 When are Nx or Turborepo needed?

- A) To install npm
- B) For types
- C) For caching and parallelism in large repositories
- D) Always

<details><summary>Answer</summary>

**C.** Small ones get by with `tsc -b`.
→ [Expert theory](expert.en.md)

</details>
