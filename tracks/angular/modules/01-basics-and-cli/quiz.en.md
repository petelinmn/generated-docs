---
title: "Quiz: 01 · Basics and the CLI"
lang: en
track: angular
kind: module
doc: quiz
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 01 · Basics and the CLI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `Card`'s template needs `Badge`. What to do?

- A) Nothing
- B) Add `Badge` to `Card`'s `imports`
- C) Just import the file
- D) Add it to `providers`

<details><summary>Answer</summary>

**B.** Standalone dependencies.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `{{ name() }}`: why the parentheses?

- A) Every expression needs them
- B) For escaping
- C) It reads a signal
- D) It calls a pipe

<details><summary>Answer</summary>

**C.** A signal is a function.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where do copied static files live?

- A) `src/app/`
- B) `dist/`
- C) `node_modules/`
- D) `public/`

<details><summary>Answer</summary>

**D.** Set in `assets`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `ng generate pipe money` on version 22 creates:

- A) `money-pipe.ts`
- B) `money.pipe.ts`
- C) `pipes/money.ts`
- D) `money.component.ts`

<details><summary>Answer</summary>

**A.** The 2025 style.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does `--dry-run` do?

- A) Rolls back
- B) Lists changes without writing
- C) Runs tests
- D) Creates without tests

<details><summary>Answer</summary>

**B.** A preview.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An unknown component tag in a template:

- A) An error in production only
- B) It is auto-imported
- C) A compile error
- D) A silent empty element

<details><summary>Answer</summary>

**C.** Strict checking.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Which configuration does `serve` use by default?

- A) `production`
- B) `test`
- C) None
- D) `development`

<details><summary>Answer</summary>

**D.** As set in `angular.json`.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 The initial bundle error budget in a new project:

- A) 1 MB
- B) 500 kB
- C) 5 MB
- D) 100 kB

<details><summary>Answer</summary>

**A.** 500 kB is the warning.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Where did older projects declare components?

- A) In `index.html`
- B) In an `NgModule`
- C) In `main.ts`
- D) In `angular.json`

<details><summary>Answer</summary>

**B.** Before standalone.
→ [Expert theory](expert.en.md)

</details>
