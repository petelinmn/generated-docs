---
title: "Exercises: implementation in .NET"
lang: en
track: identity
kind: module
doc: exercises
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
status: draft
updated: 2026-12-15
---

# Exercises: implementation in .NET

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. 401 or 403

Determine the code: (a) no header; (b) a token with `aud=other`; (c) a valid token without `scope=orders:write` on `POST /orders`.

<details><summary>Hint</summary>

Authentication or authorization?

</details>

<details><summary>Solution</summary>

(a) 401, (b) 401, (c) 403 — as in the run.

</details>

## 2. Close by default

How to make sure a forgotten endpoint is not public?

<details><summary>Hint</summary>

`FallbackPolicy`.

</details>

<details><summary>Solution</summary>

Set a `FallbackPolicy` with `RequireAuthenticatedUser`; mark open endpoints `AllowAnonymous`.

</details>

## 3. The role does not work

`/admin` answers 403 for a token with `role: admin`. Name the causes and how to check.

<details><summary>Hint</summary>

Claim names.

</details>

<details><summary>Solution</summary>

The claims were renamed (`MapInboundClaims`) or `RoleClaimType` is wrong. Check: print `User.Claims` and compare the types; set `MapInboundClaims = false`, `RoleClaimType = "role"`.

</details>

## 4. Ownership

Describe how to protect `GET /orders/{id}` from reading other people's orders.

<details><summary>Hint</summary>

A filter by owner.

</details>

<details><summary>Solution</summary>

The query `WHERE id = @id AND customer_id = @me`; with no row — 404. A role policy does not replace this.

</details>
