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

## 1. 🟢 Three known card variants. What is simplest?

- A) A custom injector
- B) `@switch`
- C) `createComponent`
- D) `NgComponentOutlet` with a registry

<details><summary>Answer</summary>

**B.** Nothing dynamic is needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `inputBinding('text', this.message)` with a `message` signal:

- A) An error
- B) The link is two-way
- C) The input follows the signal
- D) The value is copied once

<details><summary>Answer</summary>

**C.** The binding is reactive.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which context property feeds `let-name`?

- A) `name`
- B) `$value`
- C) `item`
- D) `$implicit`

<details><summary>Answer</summary>

**D.** A bare `let-x`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A component made with `createComponent` does not update. Why:

- A) The view is not attached to `ApplicationRef`
- B) There is no `NgModule`
- C) zone.js is required
- D) The component is not standalone

<details><summary>Answer</summary>

**A.** Use `attachView`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Two providers of one token without `multi`:

- A) The first one wins
- B) The last one wins
- C) An array of two
- D) An error

<details><summary>Answer</summary>

**B.** Replacement, not merging.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `ref.destroy()` on a component from a `ViewContainerRef`:

- A) Hides it with a style
- B) Nothing without `detectChanges`
- C) Removes it from the DOM
- D) Only unsubscribes outputs

<details><summary>Answer</summary>

**C.** Destroying removes the view.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A dashboard must not know concrete widgets. What to use?

- A) A `@switch` over names
- B) A global array mutated by widgets
- C) Inheritance
- D) A multi provider with a token

<details><summary>Answer</summary>

**D.** Extension without editing the dashboard.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Are `providers` of the `admin` route visible to `home`?

- A) No
- B) Yes
- C) Only after visiting admin
- D) Only in development

<details><summary>Answer</summary>

**A.** The subtree has its own injector.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `inject(Tabs)` in a `Tab` outside `appTabs` without options:

- A) `undefined`
- B) An injection error
- C) `null`
- D) A new instance

<details><summary>Answer</summary>

**B.** `optional` is needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `child.destroy()` of an environment injector release?

- A) Tokens only
- B) Nothing
- C) The services it created
- D) The whole root injector

<details><summary>Answer</summary>

**C.** `DestroyRef` callbacks fire.
→ [Expert theory](expert.en.md)

</details>
