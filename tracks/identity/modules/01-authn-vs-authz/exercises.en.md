---
title: "Exercises: authentication and authorization"
lang: en
track: identity
kind: module
doc: exercises
slug: 01-authn-vs-authz
part: 1
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
status: draft
updated: 2026-12-15
---

# Exercises: authentication and authorization

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Response codes

Run the Python demonstration from the basics and explain how the codes differ for `/me` without a token and `/admin` with Ada's token.

<details><summary>Hint</summary>

In the first case the identity is unknown, in the second it is known.

</details>

<details><summary>Solution</summary>

`/me` without a token — `401` (needs `WWW-Authenticate`), `/admin` with Ada's token — `403`: Ada is authenticated but not an administrator.

</details>

## 2. Add a role

In the Python server add a user `eve` with the role `auditor` and allow `/audit` for them but not `/admin`. Which codes do you expect?

<details><summary>Hint</summary>

The 403 condition depends on the path and the role.

</details>

<details><summary>Solution</summary>

```python
if self.path == "/audit" and user[1] not in ("auditor", "admin"):
    return self.reply(403, "not allowed")
```

`/audit` for `eve` — `200`, `/admin` for `eve` — `403`, without a token both — `401`.

</details>

## 3. MFA or not

One system asks for a password and an SMS code. Another asks for a password and an answer to a secret question. Which is MFA and why?

<details><summary>Hint</summary>

Determine the category of each factor.

</details>

<details><summary>Solution</summary>

The first: a password is knowledge, an SMS code is possession of a phone — two different factors. The second: both are knowledge, one factor. (SMS is restricted in NIST SP 800-63B-4: the use of the telephone network for out-of-band verification is restricted.)

</details>

## 4. The anonymous principal

Why does a check `if (User != null)` in ASP.NET Core let anonymous callers in, and how do you fix it?

<details><summary>Hint</summary>

Look at the `/public` output in the advanced level.

</details>

<details><summary>Solution</summary>

An anonymous caller has an empty `ClaimsPrincipal`, `IsAuthenticated` is false (`authenticated=False`). Check `User.Identity?.IsAuthenticated == true` or use `RequireAuthorization()`.

</details>
