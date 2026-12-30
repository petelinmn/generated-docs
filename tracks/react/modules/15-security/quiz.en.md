---
title: "Quiz: Security of a React application"
lang: en
track: react
kind: module
doc: quiz
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Quiz: Security of a React application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `renderToStaticMarkup(<p>{'<b>x</b>'}</p>)` print?

<details><summary>Answer</summary>

```text
<p>&lt;b&gt;x&lt;/b&gt;</p>
```

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What turns escaping off?

- A) `className`
- B) `dangerouslySetInnerHTML`
- C) `key`
- D) `title`

<details><summary>Answer</summary>

**B.**

</details>

## 3. 🟢 How do you safely show a link from a profile?

<details><summary>Answer</summary>

Parse it with `new URL` and allow only `http:` and `https:`.

</details>

## 4. 🟢 Find the bug: `const KEY = import.meta.env.VITE_PAYMENT_SECRET`

<details><summary>Answer</summary>

The secret ends up in the bundle.

</details>

## 5. 🟡 What does `<div {...JSON.parse('{"dangerouslySetInnerHTML":{"__html":"<i>x</i>"}}')} />` produce?

<details><summary>Answer</summary>

```text
<div><i>x</i></div>
```

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) An `HttpOnly` cookie is unavailable to scripts.
- [ ] B) `localStorage` is protected against XSS.
- [ ] C) `'use server'` makes a function a public entry point.
- [ ] D) `JSON.stringify` is safe inside `<script>`.

<details><summary>Answer</summary>

**A, C.**

</details>

## 7. 🟡 Why does cleaning by replacing `<script>` not work?

<details><summary>Answer</summary>

Handler attributes and links execute code too.

</details>

## 8. 🟡 What must a Server Function check?

<details><summary>Key points of a good answer</summary>

- who is calling;
- argument types;
- the right to the particular object.

</details>

## 9. 🔴 Where does `new URL('//evil.example', 'https://shop.example')` lead?

<details><summary>Answer</summary>

To `https://evil.example/`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can a JSON object not become a React element?

<details><summary>Answer</summary>

An element has `$$typeof` with a symbol value, which JSON cannot express.

</details>
