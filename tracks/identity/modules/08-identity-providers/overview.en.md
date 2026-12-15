---
title: "Identity providers"
lang: en
track: identity
kind: module
doc: overview
slug: 08-identity-providers
part: 2
levels: [1, 2, 3, 4]
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Identity providers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An identity provider (IdP) is a service that stores accounts, authenticates users and issues tokens under OAuth 2.0 / OpenID Connect. Writing one yourself is unnecessary and dangerous: you take a ready one — Keycloak (open source, self-hosted), Microsoft Entra ID (the Microsoft cloud), Auth0 (a cloud service) and others. To an application they all look the same: an issuer address, a discovery document, keys and tokens. They differ in terminology, tenant model and administration.

## Key ideas

- The application does not store passwords: sign-in is delegated to the IdP over standard protocols.
- The application knows only the issuer address (`issuer`); the rest it takes from the discovery document.
- Keycloak: the isolation unit is a realm; Entra ID — a tenant; Auth0 — a tenant with its own domain.
- Client setup: the type (public/confidential), exact `redirect_uri`, scopes, roles and claims.
- Claims in a token are configurable (in Keycloak — protocol mappers); roles and groups arrive as claims.
- The choice of "self-host or buy" is a trade-off of operations, cost and control.
- Do not trust an arbitrary issuer: compare the document's `issuer` with the expected one (mix-up defence).

## Minimal example

```python
issuer = "https://id.example/realms/learn"
print(issuer.rstrip("/") + "/.well-known/openid-configuration")
```

```text
https://id.example/realms/learn/.well-known/openid-configuration
```

## When to use and when not to

- ✅ You need sign-in, SSO, MFA, user management without your own implementation.
- ✅ Keycloak: control and self-hosting; Entra ID: the company lives in Microsoft 365/Azure; Auth0: a quick start for a product.
- ❌ Storing passwords and writing protocols yourself without a reason.
- ❌ Tying application code to the specifics of one provider (use standard claims).

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | what an IdP does, the terms of Keycloak/Entra/Auth0 |
| [2. Advanced](advanced.en.md) | client setup, addresses, choosing a provider |
| [3. Expert](expert.en.md) | verifying the discovery document, mix-up, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [OpenID Connect](../07-openid-connect/overview.en.md)
- - Protocol: [OAuth 2.0](../06-oauth2/overview.en.md)
- - Cloud: [Cloud](../../../cloud/overview.en.md)
- - In ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md)
- - [Track glossary](../../glossary.en.md)
