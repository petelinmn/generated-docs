---
title: "Quiz: 10 · Security"
lang: en
track: django
kind: module
doc: quiz
slug: 10-security
part: 2
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these opens an XSS?

- A) `{{ note }}`
- B) `{{ note|safe }}`
- C) `format_html("<b>{}</b>", note)`
- D) `{{ note|upper }}`

<details>
<summary>Answer</summary>


**B.** The other variants escape. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is an f-string in SQL dangerous?

<details>
<summary>Answer</summary>


A value becomes a part of the command. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does a form without a token get?

<details>
<summary>Answer</summary>


`403 Forbidden`. → [Basics](basics.en.md)


</details>

## 4. 🟢 Does escaping protect from `href="javascript:…"`?

<details>
<summary>Answer</summary>


No, the scheme of a link is checked separately. → [Basics](basics.en.md)


</details>

## 5. 🟢 May an order be deleted by `GET`?

<details>
<summary>Answer</summary>


No: CSRF is not checked for it. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does a nonce do in CSP?

<details>
<summary>Answer</summary>


Allows only inline scripts with this one-time value. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Is `next=//evil.example/` safe?

<details>
<summary>Answer</summary>


No, it is an address of a foreign site; `url_has_allowed_host_and_scheme` checks it. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why a `salt` in a signature?

<details>
<summary>Answer</summary>


So that a value for one purpose does not fit another. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 After switching on `SECURE_SSL_REDIRECT` behind a proxy a page redirects endlessly. Why?

<details>
<summary>Answer</summary>


Django sees HTTP from the proxy; `SECURE_PROXY_SSL_HEADER` is needed. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is dangerous about `order_by` with a parameter from the address?

<details>
<summary>Answer</summary>


The order of rows reveals hidden fields, even of related tables. → [Expert](expert.en.md)


</details>
