---
title: "Quiz: Application architecture"
lang: en
track: react
kind: module
doc: quiz
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Quiz: Application architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where does the cart hook live when grouping by feature?

- A) `hooks/useCart.ts`
- B) `features/cart/useCart.ts`
- C) `utils/useCart.ts`
- D) `app/useCart.ts`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `cartTotal([{ price: 750, quantity: 2 }, { price: 690, quantity: 1 }])` print?

<details><summary>Answer</summary>

```text
2190
```

</details>

## 3. 🟢 May `shared` import from `features/cart`?

<details><summary>Answer</summary>

No: imports point downwards.

</details>

## 4. 🟢 Should the cart total be stored in state?

<details><summary>Answer</summary>

No, it is computed from the lines.

</details>

## 5. 🟡 Select all correct statements

- [ ] A) A catalog page number is conveniently kept in the URL.
- [ ] B) An error boundary catches an error in `onClick`.
- [ ] C) Context lets a test replace the API.
- [ ] D) `lazy` is declared inside a component.

<details><summary>Answer</summary>

**A, C.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does server state differ from local state?

<details><summary>Key points of a good answer</summary>

- the source of truth is on the server;
- it goes stale;
- it needs caching, retries, cancellation.

</details>

## 7. 🟡 What happens without a provider in `useApi` from the example?

<details><summary>Answer</summary>

An `ApiContext is missing` error.

</details>

## 8. 🟡 Where do you put an error boundary?

<details><summary>Key points of a good answer</summary>

- around independent blocks and routes;
- not just one for the whole application.

</details>

## 9. 🔴 Find the bug: `<ApiContext value={{ api }}>` in a frequently updating component without the compiler.

<details><summary>Answer</summary>

A new object on every render re-renders all consumers.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is dangerous about an `index.ts` that re-exports the whole feature?

<details><summary>Answer</summary>

Cyclic dependencies and extra code in chunks.

</details>
