---
title: "Quiz: 08 · Shared state"
lang: en
track: vue
kind: module
doc: quiz
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Shared state

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to keep the flag "the hint is open"?

- A) in Pinia
- B) in a `ref` of the component
- C) in the address
- D) in `provide`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Three components called `useCartStore()`. How many instances are there?

- A) three
- B) one
- C) it depends on the props
- D) none

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `const { count } = useCartStore()`: the number on the page does not change. Why?

- A) `await` is needed
- B) the value was copied, the link is lost
- C) `count` is private
- D) `deep` is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What represents the total of the cart in a store?

- A) a `ref` updated in every action
- B) `computed`
- C) `watch`
- D) a parameter

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A theme is needed by a button five levels below. How to pass it without props?

<details>
<summary>Answer</summary>


`provide` in an ancestor and `inject` in the button. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why check what was read from `localStorage`?

- A) it is slow
- B) the data may be old or damaged
- C) it is encrypted
- D) for `watch` to work

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What to do when an optimistic update fails?

- A) nothing
- B) undo its own change and report it
- C) clear the store
- D) repeat endlessly

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `const user = useUserStore()` at the top level of `router.ts` fails. Why?

- A) the router is incompatible
- B) Pinia is not connected yet at the moment of the import
- C) `async` is needed
- D) a naming error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why are prices not kept in a saved cart?

<details>
<summary>Answer</summary>


They could have changed; the current ones are taken from the server by `id`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 One `ref` was not returned in the form with a function. What is the consequence?

- A) none
- B) it is absent from `$state`, the tools and the server state
- C) a compilation error
- D) the store is not created

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 What is dangerous in `export const cart = ref([])` with server rendering?

<details>
<summary>Answer</summary>


It is one for all requests: visitors see someone else's cart. → [Expert](expert.en.md)


</details>

## 12. 🔴 `$reset()` in a store written as a function throws an error. What to do?

<details>
<summary>Answer</summary>


Write your own reset action or a plugin that remembers the initial state. → [Expert](expert.en.md)


</details>
