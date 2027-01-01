---
title: "Quiz: 07 · Routing"
lang: en
track: vue
kind: module
doc: quiz
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Routing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `RouterView` do?

- A) creates a link
- B) shows the component of the current route
- C) keeps the table of routes
- D) loads data

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The address is `/products/7?sort=price`. Where are `7` and `price`?

- A) both in `params`
- B) `7` is in `params`, `price` is in `query`
- C) `7` is in `query`, `price` is in `params`
- D) both in `hash`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is `route.params.id === 7` false for `/products/7`?

- A) parameters come as strings
- B) `.value` is needed
- C) the parameter is not loaded yet
- D) `props: true` is needed

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What is bad about `<a href="/cart">` inside an application?

- A) it does not work
- B) the page is loaded anew, the state is lost
- C) search engines do not see it
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 `/products/99` is open, there is no product. Does the "not found" route work?

<details>
<summary>Answer</summary>


No: the address matches `/products/:id`. The page itself shows that the product is absent. → [Basics](basics.en.md)


</details>

## 6. 🟡 The data is loaded in `onMounted`. Going from product 1 to product 2 shows the old product. Why?

- A) the browser cache
- B) the component was reused
- C) `await` was forgotten
- D) a route error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where to keep the page number of a list?

- A) in a `ref`
- B) in `localStorage`
- C) in `query`
- D) in `meta`

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `/products/2` opens by a link, but gives 404 after refreshing the page. What to fix?

- A) the table of routes
- B) the server: return `index.html` for unknown paths
- C) add a `key`
- D) turn on lazy loading

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is dangerous in `router.push(route.query.next)` and similar navigation after signing in?

<details>
<summary>Answer</summary>


The value came from someone else's link: without a check it can lead to a foreign site or page. Only an internal path is accepted. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The route `/products/:id` is written before `/products/new`. What opens for `/products/new`?

- A) the first in order
- B) `new`: it is more precise
- C) an error
- D) both

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 "Saved" is shown after `await router.push('/list')`. Why may the message be wrong?

<details>
<summary>Answer</summary>


A guard could cancel the navigation: `push` does not throw but returns a failure. → [Expert](expert.en.md)


</details>

## 12. 🔴 Only `?tab=2` changed. Is `beforeEnter` called?

<details>
<summary>Answer</summary>


No, but `beforeEach`, `beforeResolve` and `afterEach` are. → [Expert](expert.en.md)


</details>
