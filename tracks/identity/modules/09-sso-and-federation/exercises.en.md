---
title: "Exercises: sSO and federation"
lang: en
track: identity
kind: module
doc: exercises
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
status: draft
updated: 2026-12-15
---

# Exercises: sSO and federation

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Assertion checks

List the checks the SP makes on an assertion and say which cannot be skipped first.

<details><summary>Hint</summary>

The signature.

</details>

<details><summary>Solution</summary>

The IdP signature (before parsing), issuer, `Audience`, window, replay, correspondence to the request. The signature first: without it the other data cannot be trusted.

</details>

## 2. Window

An assertion is valid from 12:00:00 to 12:05:00. Which of the moments 12:01, 12:09 are accepted?

<details><summary>Hint</summary>

`NotOnOrAfter` — the boundary is not included.

</details>

<details><summary>Solution</summary>

12:01 — yes (if no replay is detected); 12:09 — no (`outside validity window`).

</details>

## 3. Termination

An employee is terminated and disabled in the directory. What else is needed so that they lose access in applications?

<details><summary>Hint</summary>

The channel, sessions, tokens.

</details>

<details><summary>Solution</summary>

Send a SCIM PATCH `active=false`, end active sessions, revoke refresh tokens; account for the access tokens' lifetime.

</details>

## 4. Choosing a protocol

You buy corporate software that supports only SAML and write your own SPA. What do you choose for each?

<details><summary>Hint</summary>

What does the consumer support?

</details>

<details><summary>Solution</summary>

SAML for the corporate software; OIDC (code + PKCE) for the SPA; one IdP serves both.

</details>
