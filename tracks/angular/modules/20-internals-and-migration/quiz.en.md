---
title: "Quiz: 20 · Internals and migration"
lang: en
track: angular
kind: module
doc: quiz
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# Quiz: 20 · Internals and migration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 An app is two majors behind. How to update?

- A) Rewrite the app
- B) One version at a time, checking after each
- C) Straight to the latest
- D) Edit `package.json` by hand

<details><summary>Answer</summary>

**B.** Migrations are tied to versions.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `ng update` run besides changing versions?

- A) `npm publish`
- B) A linter
- C) Package migrations
- D) The project's tests

<details><summary>Answer</summary>

**C.** Code is rewritten automatically.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The control flow migration turns `*ngFor` into:

- A) `@repeat`
- B) `[for]`
- C) `ng-for`
- D) `@for … track`

<details><summary>Answer</summary>

**D.** Block syntax.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A `computed` reads `a() ? b() : c()` with `a` true. Changing `c`:

- A) Causes no recomputation
- B) Recomputes
- C) Raises an error
- D) Recomputes twice

<details><summary>Answer</summary>

**A.** `c` was not read.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A `computed` nobody read runs:

- A) Once a second
- B) Not at all
- C) At creation
- D) On every change

<details><summary>Answer</summary>

**B.** Laziness.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `n.set(2); n.set(10)` before the effect runs:

- A) It sees only 2
- B) It does not run
- C) The effect sees only 10
- D) It runs twice

<details><summary>Answer</summary>

**C.** Changes are coalesced.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 In a compiled template, updating `{{ name() }}` changes:

- A) The whole component
- B) A virtual tree
- C) The host's `innerHTML`
- D) Only the text node

<details><summary>Answer</summary>

**D.** A targeted instruction.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Why does the v22 migration write `strictTemplates: false`?

- A) So an old project gets no new errors
- B) Strict mode was removed
- C) To speed up the build
- D) SSR requires it

<details><summary>Answer</summary>

**A.** Strictness became the default.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An input is used in `@if (title)`. The signal input migration:

- A) Fails
- B) Skips it
- C) Removes the condition
- D) Turns it into `model`

<details><summary>Answer</summary>

**B.** Narrowing would break.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A function name with the `ɵɵ` prefix:

- A) A deprecated function
- B) A test utility
- C) An internal instruction
- D) Public API

<details><summary>Answer</summary>

**C.** Do not call it from code.
→ [Expert theory](expert.en.md)

</details>
