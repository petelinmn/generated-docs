---
title: "Exercises: identity providers"
lang: en
track: identity
kind: module
doc: exercises
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
status: draft
updated: 2026-12-15
---

# Exercises: identity providers

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Discovery address

Build the discovery document address for `https://id.example/realms/learn/`.

<details><summary>Hint</summary>

Strip the trailing `/`.

</details>

<details><summary>Solution</summary>

`https://id.example/realms/learn/.well-known/openid-configuration` (the function `discovery_url`).

</details>

## 2. Mix-up

An application works with two providers. What data to keep separately for each?

<details><summary>Hint</summary>

Issuer, keys, client.

</details>

<details><summary>Solution</summary>

`issuer`, `jwks_uri`/keys, `client_id` and secret; the token's `iss` is compared with the issuer it was requested from.

</details>

## 3. Choosing

The team is small, the company is in Microsoft 365, employees need to sign in. What do you choose and why?

<details><summary>Hint</summary>

Operations and integrations.

</details>

<details><summary>Solution</summary>

Entra ID: the directory already exists, no server to operate; if other users are needed — a separate provider for customers.

</details>

## 4. Safe launch

What must change in the `docker run ... start-dev` command before it gets to production?

<details><summary>Hint</summary>

The mode, the password, the port.

</details>

<details><summary>Solution</summary>

Do not use `start-dev`, set a strong secret from protected storage, enable HTTPS and do not publish the port to an open network.

</details>
