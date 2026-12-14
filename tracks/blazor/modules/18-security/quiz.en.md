---
title: "Quiz: Blazor security"
lang: en
track: blazor
kind: module
doc: quiz
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Blazor security

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What does `@text` print if `text` is `<b>hi</b>`?

<details><summary>Answer</summary>

The characters `<b>hi</b>` themselves, not bold text. → [Basics](basics.en.md)

</details>

## 2. 🟢 And `@((MarkupString)text)`?

<details><summary>Answer</summary>

A bold `hi`: the string becomes markup. → [Basics](basics.en.md)

</details>

## 3. 🟢 Which of these is trusted? A. A URL parameter B. Server memory C. An argument of a call from JavaScript

<details><summary>Answer</summary>

B. The rest comes from the client. → [Basics](basics.en.md)

</details>

## 4. 🟢 Where do you keep a connection string?

<details><summary>Answer</summary>

On the server: environment variables or a secret store. → [Basics](basics.en.md)

</details>

## 5. 🟡 Find the mistake: `<a href="@profile.Website">`.

<details><summary>Answer</summary>

The scheme is not checked: `javascript:` is possible. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why not bind `EditForm` to a database entity?

<details><summary>Answer</summary>

Extra fields can be filled (overposting). → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which return addresses are safe? (several) A. `/orders` B. `//evil.example` C. `/\evil.example`

<details><summary>Answer</summary>

Only A: a browser may read the others as another host. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does `ImportMap` need under a strict CSP?

<details><summary>Answer</summary>

A nonce or a hash. → [Expert](expert.en.md)

</details>

## 9. 🔴 Which header does a Blazor Web App with the server mode send by itself?

<details><summary>Answer</summary>

`Content-Security-Policy: frame-ancestors 'self'`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Where do you start introducing a CSP?

<details><summary>Answer</summary>

With `Content-Security-Policy-Report-Only`. → [Expert](expert.en.md)

</details>
