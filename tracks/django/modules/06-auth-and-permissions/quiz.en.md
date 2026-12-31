---
title: "Quiz: 06 · Authentication and permissions"
lang: en
track: django
kind: module
doc: quiz
slug: 06-auth-and-permissions
part: 1
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 06 · Authentication and permissions

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is stored in the `password` field?

- A) the password
- B) a hash with salt and parameters
- C) the password in base64
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `authenticate` with a wrong password returns:

<details>
<summary>Answer</summary>


`None`. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is in the `sessionid` cookie?

<details>
<summary>Answer</summary>


A random session key. → [Basics](basics.en.md)


</details>

## 4. 🟢 Is `login_required` enough to hide others' orders?

<details>
<summary>Answer</summary>


No: a filter by owner is needed. → [Basics](basics.en.md)


</details>

## 5. 🟡 How to give a permission to many users?

<details>
<summary>Answer</summary>


Through a group. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 The permission is added but `has_perm` gives `False`:

<details>
<summary>Answer</summary>


A cache on the object; read the user again. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 When to set `AUTH_USER_MODEL`?

<details>
<summary>Answer</summary>


Before the first migration. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Why does the session key change on login?

<details>
<summary>Answer</summary>


Against session fixation. → [Expert](expert.en.md)


</details>

## 9. 🔴 The default value of `SESSION_COOKIE_SECURE`:

<details>
<summary>Answer</summary>


`False`; enabled in production. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is an unchecked `next` dangerous?

<details>
<summary>Answer</summary>


An open redirect to another site. → [Expert](expert.en.md)


</details>
