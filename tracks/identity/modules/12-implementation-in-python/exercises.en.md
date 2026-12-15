---
title: "Exercises: implementation in Python"
lang: en
track: identity
kind: module
doc: exercises
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
status: draft
updated: 2026-12-15
---

# Exercises: implementation in Python

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Verifying a token

Extend `jwt.decode` so that a token without `sub` is rejected.

<details><summary>Hint</summary>

`options={"require"...}`.

</details>

<details><summary>Solution</summary>

Add `"sub"` to the `require` list; a missing claim gives `MissingRequiredClaimError` → 401.

</details>

## 2. 401 or 403

Give the codes: no header; a token expired by 120 s; a valid token without `orders:write`.

<details><summary>Hint</summary>

Authentication or rights?

</details>

<details><summary>Solution</summary>

401, 401, 403 — as in the results table.

</details>

## 3. Walking the routes

Describe a test that finds unprotected routes.

<details><summary>Hint</summary>

`app.routes`.

</details>

<details><summary>Solution</summary>

Walk `app.routes`, for each route outside the open list make a request without a token and check that the response is 401.

</details>

## 4. A safe error

Change `current_claims` so that the client gets one response and the reason goes to the log.

<details><summary>Hint</summary>

`logging`.

</details>

<details><summary>Solution</summary>

In `except jwt.PyJWTError as e` call `logger.warning(type(e).__name__)` and raise `HTTPException(401, "invalid token")`.

</details>
