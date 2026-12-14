---
title: "Quiz: Authentication"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 09-authentication
part: 2
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Authentication

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does successful authentication create?

<details><summary>Answer</summary>

A `ClaimsPrincipal` in `HttpContext.User`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Can a client change the claims in an ASP.NET Core cookie?

<details><summary>Answer</summary>

No: the content is encrypted and protected from changes. → [Basics](basics.en.md)

</details>

## 3. 🟢 What is wrong with `new ClaimsIdentity(claims)`?

<details><summary>Answer</summary>

There is no authentication type, `IsAuthenticated` is `false`. → [Basics](basics.en.md)

</details>

## 4. 🟡 What does the API return for a token with another `audience`?

<details><summary>Answer</summary>

`401`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What do you return from `HandleAuthenticateAsync` if there is no key in the request?

- A) `Success`
- B) `NoResult`
- C) an exception

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
new TokenValidationParameters { ValidateIssuer = false, ValidateAudience = false, ValidateLifetime = false };
```

<details><summary>Answer</summary>

Any never-expiring token with a suitable signature is accepted, including one issued for another service. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where do you keep the signing secret?

<details><summary>Answer</summary>

In a secret store or environment variables, not in the repository. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Can you put a password into a JWT?

<details><summary>Answer</summary>

No: the content is readable. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which claim type does `sub` get by default?

<details><summary>Answer</summary>

`ClaimTypes.NameIdentifier`. → [Expert](expert.en.md)

</details>

## 10. 🔴 A token expired a minute ago. What happens by default?

<details><summary>Answer</summary>

It is accepted because of `ClockSkew`. → [Expert](expert.en.md)

</details>

## 11. 🔴 How does Challenge differ from Forbid?

<details><summary>Answer</summary>

Challenge is for an anonymous user, Forbid for an identified one without rights. → [Expert](expert.en.md)

</details>
