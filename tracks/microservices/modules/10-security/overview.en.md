---
title: "Microservices security"
lang: en
track: microservices
kind: module
doc: overview
slug: 10-security
part: 2
levels: [1, 2, 3, 4]
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Microservices security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Microservices have many boundaries: between the client and the gateway, between services, between a service and its database. The user is authenticated once at the entry and the identity is passed on in a signed token. Each service checks permissions itself, and trust between services is built on their own identities (mTLS), not on a position inside the internal network. Secrets are stored and rotated separately from code.

## Key ideas

- Authentication (who is it) happens at the entry; authorisation (what is allowed) in each service.
- A token is signed: signature verification detects forgery or modified content.
- The user identity is passed along with the request (identity propagation).
- Zero trust: the internal network is not considered safe, every call is verified.
- mTLS gives services their own identities and encrypts traffic between them.
- Secrets are not kept in code and images: a vault issues and rotates them.
- Least privilege: a service may call only those it needs.

## Minimal example

The gateway verifies the token signature once and passes the identity on; a modified token does not get through.

```mermaid
sequenceDiagram
    participant I as Token issuer
    participant C as Client
    participant G as Gateway
    participant O as Orders
    C->>I: sign in
    I-->>C: token: sub=ada, role=customer + signature
    C->>G: request with the token
    G->>G: verify the signature
    G->>O: request from ada (customer)
    O-->>G: ada's orders
    G-->>C: 200
    C->>G: token with the role changed to admin
    G-->>C: 401, signature mismatch
```

| What reached the gateway | Signature matches the content | Response |
|---|---|---|
| the issued token | yes | 200, ada's orders |
| same content, signature replaced | no | 401 |
| role `customer` replaced with `admin`, old signature | no | 401 |


## When to use and when not

- ✅ Several services must know who the user is: a signed token.
- ✅ A service holds sensitive data: permission checks inside it.
- ❌ Do not rely on the perimeter: "everyone inside the network is ours" is a mistake.
- ❌ Do not store secrets in the repository and image variables.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | token, signature check, authorisation, zero trust on diagrams |
| [2. Advanced](advanced.en.md) | OAuth2/OIDC, JWT, service-to-service, mTLS, secrets |
| [3. Expert](expert.en.md) | threats, rotation, JWT gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: observability](../09-observability/overview.en.md)
- Next module: [11 · Testing](../11-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Infrastructure security](../../../infrastructure-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [09 · Security (Go microservices)](../../../go-microservices/modules/09-security/overview.en.md)
