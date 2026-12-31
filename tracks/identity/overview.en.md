---
title: "Identity: authentication and authorization"
lang: en
track: identity
kind: track
doc: overview
slug: identity
tags: [identity, authentication, authorization, oauth2, openid-connect, jwt]
versions: "OAuth 2.0 (RFC 6749), OpenID Connect Core 1.0, RFC 9700"
default_level: 4
status: draft
updated: 2026-12-28
---

# Identity: authentication and authorization

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Identity answers two questions: who is this (authentication) and what may they do (authorization). The track gives the general theory — sessions, tokens, OAuth 2.0, OpenID Connect, SSO — and shows how it is implemented in C# and Python. Password hashing and TLS stay in [Cryptography](../cryptography/overview.en.md), concrete vulnerabilities in [Application security](../application-security/overview.en.md).

**Prerequisites:** [Application security](../application-security/overview.en.md) (modules 01–05), [Cryptography](../cryptography/overview.en.md) (hashes, signatures); examples in [C#](../csharp/overview.en.md) and [Python](../python/overview.en.md).

## Environment

| What | Tool |
|---|---|
| Example languages | C# (.NET 11), Python 3.14 |
| Identity provider | Keycloak in a container |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Authentication and authorization](modules/01-authn-vs-authz/overview.en.md) — concepts, factors, subjects and resources, session vs token
- [02 · Passwords and multi-factor authentication](modules/02-passwords-and-mfa/overview.en.md) — password policies, TOTP, WebAuthn and passkeys, account recovery
- [03 · Sessions and cookies](modules/03-sessions-and-cookies/overview.en.md) — server-side sessions, cookie attributes, session fixation, logout
- [04 · Tokens and JWT](modules/04-tokens-and-jwt/overview.en.md) — structure, signing, validation, common mistakes, revocation
- [05 · Authorization models](modules/05-authorization-models/overview.en.md) — ACL, RBAC, ABAC, ReBAC, policies

### Part 2. Advanced topics

- [06 · OAuth 2.0](modules/06-oauth2/overview.en.md) — roles, authorization code with PKCE, client credentials, scopes
- [07 · OpenID Connect](modules/07-openid-connect/overview.en.md) — ID token, userinfo, discovery, claims
- [08 · Identity providers](modules/08-identity-providers/overview.en.md) — Keycloak, Microsoft Entra ID, Auth0: choosing and deploying
- [09 · SSO and federation](modules/09-sso-and-federation/overview.en.md) — SAML, OIDC federation, SCIM
- [10 · API and service authentication](modules/10-service-authentication/overview.en.md) — API keys, mTLS, service accounts, token exchange, workload identity

### Part 3. Expert topics

- [11 · Implementation in .NET](modules/11-implementation-in-dotnet/overview.en.md) — ASP.NET Core Identity, JWT bearer, policies, an OIDC client
- [12 · Implementation in Python](modules/12-implementation-in-python/overview.en.md) — token validation, Authlib, dependencies in a web framework
- [13 · OAuth attacks and defences](modules/13-oauth-attacks-and-defences/overview.en.md) — `state`, `redirect_uri`, code interception, token leaks, RFC 9700 recommendations
- [14 · Zero Trust and authorization at scale](modules/14-zero-trust-and-authz-at-scale/overview.en.md) — policy engines (OPA, Cedar), Zanzibar-style systems, continuous verification
- [15 · Identity lifecycle](modules/15-identity-lifecycle/overview.en.md) — provisioning, privileged access, auditing, compliance

## Related tracks

- [Microservices](../microservices/modules/10-security/overview.en.md) — service security (tokens, zero trust, mTLS)
- [Application security](../application-security/overview.en.md) — access control, CSRF, APIs
- [Cryptography](../cryptography/overview.en.md) — password hashing, signatures, TLS
- [ASP.NET Core](../aspnet-core/overview.en.md) — authentication and authorization in a web application
- [Cloud](../cloud/overview.en.md) — access management in Azure
- [Infrastructure security](../infrastructure-security/overview.en.md) — secrets, mTLS, cluster access
- [Glossary](glossary.en.md) — short explanations of concepts used in the track
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [06 · Authentication and permissions (Django)](../django/modules/06-auth-and-permissions/overview.en.md)

## Sources

- [RFC 6749: The OAuth 2.0 Authorization Framework](https://datatracker.ietf.org/doc/html/rfc6749)
- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://datatracker.ietf.org/doc/html/rfc9700)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
