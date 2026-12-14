---
title: "Quiz: sign-in with Identity"
lang: en
track: blazor
kind: recipe
doc: quiz
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Quiz: sign-in with Identity

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What checks the password at sign-in? A. `UserManager.CreateAsync` B. `SignInManager.PasswordSignInAsync` C. `AuthorizeView`

<details><summary>Answer</summary>

B. → [Advanced](advanced.en.md)

</details>

## 2. 🟢 What does a guest see on a page with `[Authorize]`?

<details><summary>Answer</summary>

A redirect to the sign-in page with `ReturnUrl`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does a user without the needed role see?

<details><summary>Answer</summary>

A redirect to `AccessDeniedPath`. → [Basics](basics.en.md)

</details>

## 4. 🟢 Why can you not sign in from an interactive component?

<details><summary>Answer</summary>

There is no HTTP response to write the cookie into. → [Basics](basics.en.md)

</details>

## 5. 🟡 What password length does Identity require by default?

<details><summary>Answer</summary>

6 characters; 10 in the recipe. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `Safe("//evil.example")` return?

<details><summary>Answer</summary>

`/`: two slashes mean another site. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. An open circuit learns about a role change by itself. B. A periodic stamp check is needed. C. By default the cookie checks the stamp once per 30 minutes.

<details><summary>Answer</summary>

B and C. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Does `AddToRoleAsync` change the security stamp?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 9. 🔴 What happens without shared Data Protection keys on two instances?

<details><summary>Answer</summary>

One instance cannot read the other's cookie. → [Expert](expert.en.md)

</details>

## 10. 🔴 Does sign-out revoke a copy of the cookie?

<details><summary>Answer</summary>

No; a stamp change is needed. → [Expert](expert.en.md)

</details>
