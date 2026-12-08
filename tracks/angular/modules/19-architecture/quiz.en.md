---
title: "Quiz: 19 · Application architecture"
lang: en
track: angular
kind: module
doc: quiz
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 19 · Application architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A presentational component:

- A) Reads the route
- B) Takes inputs and emits outputs
- C) Makes HTTP requests itself
- D) Changes the global store

<details><summary>Answer</summary>

**B.** That makes it reusable.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is the test for `cart-store.ts`?

- A) Inside the file
- B) In `e2e/`
- C) Next to it, `cart-store.spec.ts`
- D) In a shared `tests` folder

<details><summary>Answer</summary>

**C.** As the style guide advises.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 What can an abstract class serve as in DI?

- A) Type only
- B) Token only
- C) Nothing
- D) Token and type

<details><summary>Answer</summary>

**D.** An interface disappears at compile time.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 A `provideRouter(...)`-like function in component `providers`:

- A) A compile error
- B) Works
- C) Is ignored
- D) Works in development only

<details><summary>Answer</summary>

**A.** `EnvironmentProviders`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `provideAppInitializer` runs its function:

- A) Only in tests
- B) At application startup
- C) On every navigation
- D) On destroy

<details><summary>Answer</summary>

**B.** Initialization.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does a custom `ErrorHandler` do with an error in a click handler?

- A) Stops the app
- B) Repeats the click
- C) Receives it
- D) Never sees it

<details><summary>Answer</summary>

**C.** A single point.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Section `orders` imports from `cart`. What is better?

- A) Copy the code
- B) Import both ways
- C) Merge everything into one section
- D) Move the common part to `shared`

<details><summary>Answer</summary>

**D.** One-way dependencies.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Why is `@angular/core` a peer dependency of a library?

- A) To avoid a second copy
- B) To speed up the build
- C) To hide the version
- D) It is optional and affects nothing

<details><summary>Answer</summary>

**A.** Two copies break the app.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 When is a library justified?

- A) For tests
- B) Several apps need the code
- C) In every new project
- D) When there are more than three components

<details><summary>Answer</summary>

**B.** Otherwise only cost.
→ [Expert theory](expert.en.md)

</details>
