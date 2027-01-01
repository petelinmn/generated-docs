---
title: "Quiz: 15 · Architecture and security"
lang: en
track: vue
kind: module
doc: quiz
slug: 15-architecture-and-security
part: 3
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# Quiz: 15 · Architecture and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these inserts foreign markup?

- A) `{{ text }}`
- B) `:title="text"`
- C) `v-html="text"`
- D) `v-text="text"`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Where is a discount rule easiest to check?

- A) in a template
- B) in an ordinary function
- C) in a guard
- D) in `main.ts`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 A key lies in `VITE_KEY`. Who sees it?

- A) only the developers
- B) any visitor
- C) only the server
- D) nobody

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 The cart needs a product from the catalog. How to link them?

- A) the cart imports the files of the catalog
- B) a page passes the product from one area to the other
- C) copy the code
- D) through `window`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 The delete button is hidden from ordinary users. Is this enough?

<details>
<summary>Answer</summary>


No: a request can be sent directly. The server checks the rights. → [Basics](basics.en.md)


</details>

## 6. 🟡 How to check a link from a user?

- A) search for `javascript:` in it
- B) parse the address and compare the protocol with the allowed ones
- C) wrap it in `encodeURIComponent`
- D) Vue does it itself

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `index.html` is given with a cache of a year. What happens after a deployment?

- A) nothing
- B) visitors keep the old version
- C) a speed-up
- D) a build error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The reviews block failed during rendering. How to keep the page?

- A) `try/catch` in the template
- B) a boundary with `onErrorCaptured`
- C) `v-if`
- D) in no way

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why one layer for all requests?

<details>
<summary>Answer</summary>


Common rules in one place: a waiting limit, errors, an expired sign-in, a check of the answer. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What is dangerous in `createApp({ template: '<p>' + userText + '</p>' })`?

- A) it is slow
- B) an expression from the text runs as code
- C) it does not work
- D) nothing: Vue escapes

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Why is an `HttpOnly` cookie better than `localStorage` for a session?

<details>
<summary>Answer</summary>


A script of the page does not read it, so XSS cannot carry the session away (but can act while the page is open). → [Expert](expert.en.md)


</details>

## 12. 🔴 After a deployment a lazy page does not open for some people. Why?

<details>
<summary>Answer</summary>


Their tab refers to the former files, which no longer exist. Handle `vite:preloadError` and keep the former files. → [Expert](expert.en.md)


</details>
