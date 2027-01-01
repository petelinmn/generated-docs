---
title: "Quiz: 14 · SSR and Nuxt"
lang: en
track: vue
kind: module
doc: quiz
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# Quiz: 14 · SSR and Nuxt

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does hydration do?

- A) loads data
- B) connects handlers to ready elements
- C) creates HTML on the server
- D) compresses the page

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Where does `onMounted` run with SSR?

- A) on the server
- B) in the browser
- C) in both places
- D) nowhere

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Which way is better for documentation that changes once a week?

- A) SSR
- B) ready files
- C) an application in the browser
- D) any, equally

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is page data in Nuxt taken through `useFetch` and not `$fetch`?

- A) it is shorter
- B) the result of the server is passed to the browser, there is no second request
- C) `$fetch` is deprecated
- D) for types

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A page is visible, but a button does not respond for a couple of seconds. Why?

<details>
<summary>Answer</summary>


The HTML has come, and the JavaScript is still loading and bringing the page to life. → [Basics](basics.en.md)


</details>

## 6. 🟡 The template has `{{ new Date().toLocaleTimeString() }}`. What happens?

- A) nothing
- B) a hydration mismatch
- C) a server error
- D) the time is not shown

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `const user = ref(null)` at the level of a module in SSR. What is the danger?

- A) it is slow
- B) one visitor sees the data of another
- C) it does not compile
- D) none

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is `<` replaced in JSON inside a `<script>`?

- A) for compression
- B) the string `</script>` in the data would close the tag
- C) JSON requires it
- D) for old browsers

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to make an account area without SSR and an "About" page as a ready file?

<details>
<summary>Answer</summary>


`routeRules`: `'/account/**': { ssr: false }`, `'/about': { prerender: true }`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A timer is started in `setup` and stopped in `onUnmounted`. What about the server?

- A) everything is right
- B) a leak: `onUnmounted` is not called there
- C) the timer does not start
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 What is the price of streaming?

<details>
<summary>Answer</summary>


The answer code and the headers went before the page was finished: a failure in the middle cannot be turned into a 500. → [Expert](expert.en.md)


</details>

## 12. 🔴 How to reduce the work during the loading of a page with heavy reviews at the bottom?

<details>
<summary>Answer</summary>


Delayed hydration: `hydrateOnVisible` or `hydrate-on-visible` in Nuxt. → [Expert](expert.en.md)


</details>
