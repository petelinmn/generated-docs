---
title: "Quiz: authentication and authorization"
lang: en
track: blazor
kind: module
doc: quiz
slug: 12-authentication
part: 2
tags: [blazor, authentication, authorization, claims, cookie-auth]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: authentication and authorization

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 How do you show markup only to an administrator?

<details><summary>Answer</summary>

`<AuthorizeView Roles="admin">`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What is `context` inside `Authorized`?

<details><summary>Answer</summary>

`AuthenticationState`. → [Basics](basics.en.md)

</details>

## 3. 🟢 The user name is not updated after sign-in. Why?

<details><summary>Answer</summary>

It is read in `OnInitializedAsync`. → [Basics](basics.en.md)

</details>

## 4. 🟡 What does the server answer an anonymous user on an `[Authorize]` page with cookie authentication?

<details><summary>Answer</summary>

302 to the sign-in page. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What does a provider call after sign-in?

<details><summary>Answer</summary>

`NotifyAuthenticationStateChanged`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why does a user stay anonymous although there is a name claim?

<details><summary>Answer</summary>

`authenticationType` is not set. → [Advanced](advanced.en.md)

</details>

## 7. 🔴 Is hiding a delete button enough?

<details><summary>Answer</summary>

No: rights are checked at action time and on the server. → [Expert](expert.en.md)

</details>

## 8. 🔴 A role is revoked, the tab is open. What happens?

<details><summary>Answer</summary>

Without revalidation the circuit treats the role as valid. → [Expert](expert.en.md)

</details>

## 9. 🔴 How do you check the right to a particular document?

<details><summary>Answer</summary>

`AuthorizeAsync(user, document, "Owner")`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: where do you keep the access token of a third-party API?

<details><summary>Key points of a good answer</summary>

- On the server (BFF), not in `localStorage`.
- The browser holds only a protected cookie.

</details>
