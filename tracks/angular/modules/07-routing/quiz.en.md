---
title: "Quiz: 07 · Routing"
lang: en
track: angular
kind: module
doc: quiz
slug: 07-routing
part: 1
tags: [angular, routing, lazy-loading, route-guards]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 07 · Routing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is the route component shown?

- A) `<ng-template>`
- B) `<router-outlet>`
- C) `<ng-content>`
- D) Directly in `<body>`

<details><summary>Answer</summary>

**B.** The outlet.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The type of an `:id` input:

- A) Whatever `input<number>` declares
- B) An object
- C) A string
- D) A number

<details><summary>Answer</summary>

**C.** A URL is text; convert with `numberAttribute`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 An in-app link without reload:

- A) `href`
- B) `window.location`
- C) `src`
- D) `routerLink`

<details><summary>Answer</summary>

**D.** Handled by the router.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `canMatch` returned `false` and a second route has the same path:

- A) The second one opens
- B) Navigation is cancelled
- C) An error
- D) The first one opens

<details><summary>Answer</summary>

**A.** The route is skipped.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Does `canActivate` protect data?

- A) Only with lazy loading
- B) No, it is UI only
- C) Yes
- D) Only in production

<details><summary>Answer</summary>

**B.** The client can be modified.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A resolver throws without handling:

- A) It is retried
- B) `**` opens
- C) Navigation fails
- D) The component gets `undefined`

<details><summary>Answer</summary>

**C.** `NavigationError`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Going `/users/1` → `/users/2`, the component is:

- A) Recreated
- B) Duplicated
- C) Destroyed
- D) Reused

<details><summary>Answer</summary>

**D.** The same route.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What does `loadChildren` do?

- A) Lazily loads a set of routes
- B) Loads data
- C) Creates child components
- D) Checks permissions

<details><summary>Answer</summary>

**A.** A separate chunk.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Route `providers` are visible to:

- A) Guards only
- B) This route and its children
- C) The whole application
- D) Sibling routes

<details><summary>Answer</summary>

**B.** Its own environment injector.
→ [Expert theory](expert.en.md)

</details>
