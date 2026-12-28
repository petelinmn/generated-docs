---
title: "Exercises: Microservices security"
lang: en
track: microservices
kind: module
doc: exercises
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Microservices security

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Deny by default

**Task:** Define role rules: `admin` may do everything, `customer` only read. Everything not in the rule table is denied. Decide `admin delete`, `customer read`, `customer delete`, `guest read`.

**Expected result:** allowed, allowed, denied, denied.

<details><summary>Hint</summary>

Think about which set of actions a role absent from the table gets.

</details>

<details><summary>Solution</summary>

| Role | Allowed actions |
|---|---|
| `admin` | read, write, delete |
| `customer` | read |
| any other | empty set |

| Request | Decision |
|---|---|
| `admin delete` | allowed |
| `customer read` | allowed |
| `customer delete` | denied |
| `guest read` | denied |

An unknown role gets an empty set of rights: this is deny by default.

</details>


## 2. 🟡 Checking expiry and audience

**Task:** The order service (audience `orders`) has already verified the signature. The current time is 1000. Decide what to do with three tokens: `exp=2000, aud=orders`; `exp=500, aud=orders`; `exp=2000, aud=payment`. Name the rejection reason and how to make the expiry check testable.

**Expected result:** accept; reject as expired; reject as wrong audience.

<details><summary>Hint</summary>

`exp` is compared with the current time, `aud` with the name of the service itself.

</details>

<details><summary>Solution</summary>

| Token | `exp` > 1000 | `aud` = `orders` | Decision |
|---|---|---|---|
| `exp=2000, aud=orders` | yes | yes | accept |
| `exp=500, aud=orders` | no | yes | reject: expired |
| `exp=2000, aud=payment` | yes | no | reject: wrong audience |

To keep the expiry check testable, the current time is passed to it as a parameter (or through a replaceable clock) instead of being read inside: then the same test always gives the same result. In practice a small clock skew between servers (tens of seconds) is tolerated.

</details>


## 3. 🔴 What to put in a token

**Task:** A team wants to put the full user profile and all permissions into a JWT for two years. Name the problems and propose a solution.

<details><summary>Hint</summary>

Think about revocation, token size and leakage.

</details>

<details><summary>Solution</summary>

Problems: the token cannot be revoked before expiry, so after a leak access stays open for two years; the profile in the token gets stale and bloats every request; a full set of permissions gives each service in the chain too much. Solution: a short-lived access token (minutes) with a refresh token, only an identifier and a narrow scope in the token, the rest obtained by services via the identifier, and permissions checked on their own side.

</details>
