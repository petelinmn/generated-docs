---
title: "Quiz: 17 · Dynamic components and advanced DI"
lang: en
track: angular
kind: module
doc: quiz
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 17 · Dynamic components and advanced DI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `inputBinding('text', this.message)` with a `message` signal:

- A) The link is two-way
- B) The input follows the signal
- C) The value is copied once
- D) An error

<details><summary>Answer</summary>

**B.** The binding is reactive.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which context property feeds `let-name`?

- A) `$value`
- B) `item`
- C) `$implicit`
- D) `name`

<details><summary>Answer</summary>

**C.** A bare `let-x`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A component made with `createComponent` does not update. Why:

- A) There is no `NgModule`
- B) zone.js is required
- C) The component is not standalone
- D) The view is not attached to `ApplicationRef`

<details><summary>Answer</summary>

**D.** Use `attachView`.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Two providers of one token without `multi`:

- A) The last one wins
- B) An array of two
- C) An error
- D) The first one wins

<details><summary>Answer</summary>

**A.** Replacement, not merging.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `ref.destroy()` on a component from a `ViewContainerRef`:

- A) Nothing without `detectChanges`
- B) Removes it from the DOM
- C) Only unsubscribes outputs
- D) Hides it with a style

<details><summary>Answer</summary>

**B.** Destroying removes the view.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A dashboard must not know concrete widgets. What to use?

- A) A global array mutated by widgets
- B) Inheritance
- C) A multi provider with a token
- D) A `@switch` over names

<details><summary>Answer</summary>

**C.** Extension without editing the dashboard.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Are `providers` of the `admin` route visible to `home`?

- A) Yes
- B) Only after visiting admin
- C) Only in development
- D) No

<details><summary>Answer</summary>

**D.** The subtree has its own injector.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `inject(Tabs)` in a `Tab` outside `appTabs` without options:

- A) An injection error
- B) `null`
- C) A new instance
- D) `undefined`

<details><summary>Answer</summary>

**A.** `optional` is needed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `child.destroy()` of an environment injector release?

- A) Nothing
- B) The services it created
- C) The whole root injector
- D) Tokens only

<details><summary>Answer</summary>

**B.** `DestroyRef` callbacks fire.
→ [Expert theory](expert.en.md)

</details>
