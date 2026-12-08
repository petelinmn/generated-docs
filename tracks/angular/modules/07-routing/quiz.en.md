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
updated: 2026-12-08
---

# Quiz: 07 · Routing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Routes `:id` then `new`. `/products/new` shows:

- A) Both
- B) The `:id` page
- C) The `new` page
- D) An error

<details><summary>Answer</summary>

**B.** First match wins.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is the route component shown?

- A) Directly in `<body>`
- B) `<ng-template>`
- C) `<router-outlet>`
- D) `<ng-content>`

<details><summary>Answer</summary>

**C.** The outlet.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The type of an `:id` input:

- A) A number
- B) Whatever `input<number>` declares
- C) An object
- D) A string

<details><summary>Answer</summary>

**D.** A URL is text; convert with `numberAttribute`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 An in-app link without reload:

- A) `routerLink`
- B) `href`
- C) `window.location`
- D) `src`

<details><summary>Answer</summary>

**A.** Handled by the router.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `canMatch` returned `false` and a second route has the same path:

- A) The first one opens
- B) The second one opens
- C) Navigation is cancelled
- D) An error

<details><summary>Answer</summary>

**B.** The route is skipped.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Does `canActivate` protect data?

- A) Only in production
- B) Only with lazy loading
- C) No, it is UI only
- D) Yes

<details><summary>Answer</summary>

**C.** The client can be modified.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A resolver throws without handling:

- A) The component gets `undefined`
- B) It is retried
- C) `**` opens
- D) Navigation fails

<details><summary>Answer</summary>

**D.** `NavigationError`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Going `/users/1` → `/users/2`, the component is:

- A) Reused
- B) Recreated
- C) Duplicated
- D) Destroyed

<details><summary>Answer</summary>

**A.** The same route.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `loadChildren` do?

- A) Checks permissions
- B) Lazily loads a set of routes
- C) Loads data
- D) Creates child components

<details><summary>Answer</summary>

**B.** A separate chunk.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Route `providers` are visible to:

- A) Sibling routes
- B) Guards only
- C) This route and its children
- D) The whole application

<details><summary>Answer</summary>

**C.** Its own environment injector.
→ [Expert theory](expert.en.md)

</details>
