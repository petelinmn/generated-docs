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

## 1. 🟢 Which structure follows the style guide?

- A) `utils/`, `helpers/`
- B) `cart/`, `orders/`, `shared/`
- C) `components/`, `services/`, `pipes/`
- D) Everything in `app/`

<details><summary>Answer</summary>

**B.** By feature.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A presentational component:

- A) Changes the global store
- B) Reads the route
- C) Takes inputs and emits outputs
- D) Makes HTTP requests itself

<details><summary>Answer</summary>

**C.** That makes it reusable.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where is the test for `cart-store.ts`?

- A) In a shared `tests` folder
- B) Inside the file
- C) In `e2e/`
- D) Next to it, `cart-store.spec.ts`

<details><summary>Answer</summary>

**D.** As the style guide advises.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What can an abstract class serve as in DI?

- A) Token and type
- B) Type only
- C) Token only
- D) Nothing

<details><summary>Answer</summary>

**A.** An interface disappears at compile time.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A `provideRouter(...)`-like function in component `providers`:

- A) Works in development only
- B) A compile error
- C) Works
- D) Is ignored

<details><summary>Answer</summary>

**B.** `EnvironmentProviders`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `provideAppInitializer` runs its function:

- A) On destroy
- B) Only in tests
- C) At application startup
- D) On every navigation

<details><summary>Answer</summary>

**C.** Initialization.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a custom `ErrorHandler` do with an error in a click handler?

- A) Never sees it
- B) Stops the app
- C) Repeats the click
- D) Receives it

<details><summary>Answer</summary>

**D.** A single point.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Section `orders` imports from `cart`. What is better?

- A) Move the common part to `shared`
- B) Copy the code
- C) Import both ways
- D) Merge everything into one section

<details><summary>Answer</summary>

**A.** One-way dependencies.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why is `@angular/core` a peer dependency of a library?

- A) It is optional and affects nothing
- B) To avoid a second copy
- C) To speed up the build
- D) To hide the version

<details><summary>Answer</summary>

**B.** Two copies break the app.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 When is a library justified?

- A) When there are more than three components
- B) For tests
- C) Several apps need the code
- D) In every new project

<details><summary>Answer</summary>

**C.** Otherwise only cost.
→ [Expert theory](expert.en.md)

</details>
