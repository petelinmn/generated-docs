---
title: "Quiz: Security in the browser"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Security in the browser

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Do `http://a.test` and `https://a.test` have one origin?

- A) yes
- B) no, the schemes differ

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Who enforces CORS?

<details><summary>Answer</summary>

The browser, from the server's headers.

</details>

## 3. 🟢 How to output foreign text?

<details><summary>Answer</summary>

`textContent`.

</details>

## 4. 🟢 What does `HttpOnly` hide?

<details><summary>Answer</summary>

The cookie from `document.cookie`.

</details>

## 5. 🟡 Did `GET /closed` reach the server?

<details><summary>Answer</summary>

Yes.

</details>

## 6. 🟡 What happens before a `PUT` to another origin?

<details><summary>Answer</summary>

An `OPTIONS` request.

</details>

## 7. 🟡 Does `onerror` run under `script-src 'nonce-abc'`?

<details><summary>Answer</summary>

No: a `script-src-attr` violation.

</details>

## 8. 🟡 Find the mistake: `addEventListener('message', e => eval(e.data))`

<details><summary>Answer</summary>

`origin` is not checked, and data runs as code.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does CORS not protect from CSRF?

<details><summary>Answer</summary>

Simple requests are sent without permission.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Where to keep a session token?

<details><summary>Key points of a good answer</summary>

- an `HttpOnly` cookie with CSRF protection, or on the server (BFF);
- XSS still allows acting on the user's behalf.

</details>
