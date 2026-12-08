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
updated: 2026-12-08
---

# Quiz: 01 · Basics and the CLI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What starts the application?

- A) `TestBed`
- B) `bootstrapApplication`
- C) `new App()`
- D) `ng generate`

<details><summary>Answer</summary>

**B.** It is called in `main.ts`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `Card`'s template needs `Badge`. What to do?

- A) Add it to `providers`
- B) Nothing
- C) Add `Badge` to `Card`'s `imports`
- D) Just import the file

<details><summary>Answer</summary>

**C.** Standalone dependencies.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `{{ name() }}`: why the parentheses?

- A) It calls a pipe
- B) Every expression needs them
- C) For escaping
- D) It reads a signal

<details><summary>Answer</summary>

**D.** A signal is a function.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where do copied static files live?

- A) `public/`
- B) `src/app/`
- C) `dist/`
- D) `node_modules/`

<details><summary>Answer</summary>

**A.** Set in `assets`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `ng generate pipe money` on version 22 creates:

- A) `money.component.ts`
- B) `money-pipe.ts`
- C) `money.pipe.ts`
- D) `pipes/money.ts`

<details><summary>Answer</summary>

**B.** The 2025 style.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `--dry-run` do?

- A) Creates without tests
- B) Rolls back
- C) Lists changes without writing
- D) Runs tests

<details><summary>Answer</summary>

**C.** A preview.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 An unknown component tag in a template:

- A) A silent empty element
- B) An error in production only
- C) It is auto-imported
- D) A compile error

<details><summary>Answer</summary>

**D.** Strict checking.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Which configuration does `serve` use by default?

- A) `development`
- B) `production`
- C) `test`
- D) None

<details><summary>Answer</summary>

**A.** As set in `angular.json`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The initial bundle error budget in a new project:

- A) 100 kB
- B) 1 MB
- C) 500 kB
- D) 5 MB

<details><summary>Answer</summary>

**B.** 500 kB is the warning.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Where did older projects declare components?

- A) In `angular.json`
- B) In `index.html`
- C) In an `NgModule`
- D) In `main.ts`

<details><summary>Answer</summary>

**C.** Before standalone.
→ [Expert theory](expert.en.md)

</details>
