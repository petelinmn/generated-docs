---
title: "Quiz: 09 · Server data"
lang: en
track: vue
kind: module
doc: quiz
slug: 09-data-and-async
part: 2
tags: [vue, data-fetching, async, abort-controller, tanstack-query, suspense]
versions: "Vue 3.5; TanStack Query 5"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Server data

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The server answered 500. What does `await fetch(url)` do?

- A) throws an exception
- B) returns an answer with `ok === false`
- C) returns `undefined`
- D) repeats the request

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The server returned `[]`. What to show?

- A) "Loading"
- B) "Error"
- C) "No products yet"
- D) nothing

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is a `status` of three values better than two flags?

- A) it is shorter
- B) contradictory combinations are impossible
- C) it is faster
- D) it is needed for `fetch`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Does `Promise<Product[]>` guarantee that the server sent products?

<details>
<summary>Answer</summary>


No, a type is not checked at run time. A schema is needed for a check. → [Basics](basics.en.md)


</details>

## 5. 🟢 What to offer the user when loading fails?

- A) the text of the exception
- B) a clear message and a "Try again" button
- C) an empty page
- D) going to the home page

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 A search shows the results of the former word. What is the reason?

- A) the browser cache
- B) an earlier request answered later
- C) there is no `key`
- D) a server error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Three components called `useQuery` with one key. How many requests are there?

- A) three
- B) one
- C) zero
- D) it depends on the order

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `queryKey: ['product']`, and `queryFn` uses `props.id`. What happens?

- A) nothing bad
- B) for another product the data of the former one is shown
- C) a type error
- D) the request is not sent

<details>
<summary>Answer</summary>


**B.** The key does not depend on `id`. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to refresh a list after adding a review?

<details>
<summary>Answer</summary>


Call `invalidateQueries` with the key of the list in `onSuccess`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 In `watchEffect` a parameter is read after an `await`. What is wrong?

- A) a compilation error
- B) a change of the parameter does not start the effect
- C) the effect loops
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A request creating an order was interrupted by a timeout. May it be repeated?

<details>
<summary>Answer</summary>


Only with an idempotency key: the server could have created the order already. → [Expert](expert.en.md)


</details>

## 12. 🔴 The `id` of a component with an `await` in `setup` changed. Is the new data loaded?

<details>
<summary>Answer</summary>


No: `setup` runs once. A `key` or a watcher is needed. → [Expert](expert.en.md)


</details>
