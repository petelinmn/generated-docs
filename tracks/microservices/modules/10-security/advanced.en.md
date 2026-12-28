---
title: "Microservices security: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Microservices security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): token, authorisation in a service, zero trust, secrets.

## OAuth 2.0 and OpenID Connect

**OAuth 2.0** is an access delegation protocol: an application obtains an access token from an authorisation server. **OpenID Connect** (OIDC) builds on it and adds authentication: an ID token with data about the user. In microservices the client gets tokens from an identity provider and the services verify them ([identity track](../../../identity/overview.en.md)).

## What to check in a JWT

| Claim | What to check |
|---|---|
| signature | the expected algorithm, a key from a trusted source |
| `exp` | the token is not expired |
| `iss` | the issuer is known |
| `aud` | the token was issued for this service |
| `sub`, roles | for authorisation |

The signing algorithm is not blindly taken from the token itself: an attacker can substitute `none`.

## Passing identity between services

| Method | Essence | Risk |
|---|---|---|
| forward the user token | the service gets the same rights | wide token scope |
| token exchange | the gateway swaps the token for a narrow one for the service | an extra call |
| the service's own token | the service acts in its own name | the user context is lost |

They are usually combined: the service identity (mTLS) plus the user context (a token).

## mTLS and service identity

Each service gets a certificate (often issued by the platform or a service mesh, [14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)) with a short life and automatic rotation. The receiver checks that the client is exactly the service allowed to call.

## Secrets and rotation

A vault issues short-lived secrets (for example dynamic database credentials). The application reads them at start or refreshes on a signal. Secrets are not written to images and logs.

## Token validation step by step

Each service checks the token itself. A signature alone is not enough; the order of checks is this.

```mermaid
flowchart TD
    T[Token] --> A{algorithm the one<br/>the service expects?}
    A -->|no| R1[reject: algorithm]
    A -->|yes| S{signature valid?}
    S -->|no| R2[reject: signature]
    S -->|yes| I{issuer iss correct?}
    I -->|no| R3[reject: issuer]
    I -->|yes| U{audience aud is this service?}
    U -->|no| R4[reject: audience]
    U -->|yes| E{exp not passed?}
    E -->|no| R5[reject: expired]
    E -->|yes| OK[accept]
```

An example for the order service (expects issuer `auth` and audience `orders`):

| Token | Signature valid | Decision |
|---|---|---|
| issued for `orders`, not expired | yes | accept |
| header says algorithm `none`, no signature | no | reject: algorithm |
| issued for `billing` | yes | reject: audience |
| expired | yes | reject: expired |
| `sub` replaced with `root` | no | reject: signature |

The reasons differ, and checking the signature alone would not catch all of them: the token "for another API" and the expired one are signed correctly. The service sets the algorithm, not the token header, otherwise `none` switches the check off. Signatures are compared in constant time.

In a real system the signature is asymmetric (RS256, ES256): services get only public keys and cannot issue tokens, and keys are picked by the `kid` identifier from the issuer's set. Validation is not written by hand — use a maintained library and tell it explicitly what to check.


## When to use

| Situation | Approach |
|---|---|
| a service needs the user's rights down the chain | exchange the token for a narrow one |
| a service identity is needed | mTLS with automatic certificate rotation |
| a token leaked | a short lifetime and key revocation |
| secrets in the environment | dynamic secrets from a vault |
| not suitable: taking the signing algorithm from the token | an algorithm substitution attack |

## Try it yourself

1. Which four claims are checked in a JWT besides the signature?
2. Why check `aud`?
3. How does service identity differ from user identity?

<details><summary>Answers</summary>

1. In practice: `exp`, `iss`, `aud` and permissions (`sub`/roles).
2. So that a token issued for one service is not used against another.
3. Service identity says which process is calling (mTLS), user identity says on whose behalf the operation runs (the token).

</details>

## Common mistakes

- ❌ A token without `aud` and `iss` checks.
- ❌ Trusting the algorithm from the token header.
- ❌ One secret for all services.

## Related materials

- [Previous module: observability](../09-observability/overview.en.md)
- Next module: [11 · Testing](../11-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Infrastructure security](../../../infrastructure-security/overview.en.md)

## Sources

- [OWASP. Microservices Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Microservices_Security_Cheat_Sheet.html)
- [RFC 7519. JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [NIST SP 800-207. Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Microsoft. Security considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/api-design#security)
