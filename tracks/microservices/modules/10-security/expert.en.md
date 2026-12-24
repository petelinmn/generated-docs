---
title: "Microservices security: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Microservices security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

A signed token is a self-contained statement: a service verifies the signature with the public key and does not call the issuing server. The price is the impossibility of instant revocation: the token is valid until `exp`. So tokens are short-lived, and revocation uses revocation lists or a short lifetime together with a refresh token.

**mTLS**: during the handshake the server and the client exchange certificates and verify them against a trusted certificate authority. The service identity comes from a certificate field (for example a SPIFFE ID), not from a request header.

## Reference

| Concept | Meaning |
|---|---|
| access token | a short-lived access token |
| refresh token | a token for obtaining a new access token |
| ID token | an OIDC token with data about the user |
| claims | statements in a token |
| JWKS | a set of the issuer's public keys |
| SPIFFE ID | a standard service identifier |
| RBAC / ABAC | permissions by role / by attributes |
| least privilege | the minimum necessary rights |

## Gotchas

### The `none` algorithm and algorithm substitution

If a library accepts the algorithm from the header, an attacker may claim `none` or replace an asymmetric algorithm with a symmetric one, using the public key as the secret. The algorithm is fixed in configuration.

### Trusting headers

Headers such as `X-User-Id` added by the gateway can be forged when the gateway is bypassed. A service accepts identity only from a verifiable token or from an mTLS channel.

### A wide token

A user token forwarded along the chain gives every service all the user's rights. Narrow the scope and the audience.

### Secrets in logs and images

A secret that has once landed in an image layer or a log is considered compromised even after deletion: replace it.

### Certificate lifetime

An expired certificate stops communication between services. Automatic rotation and monitoring of expiry dates are needed.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| perimeter protection | simple | one breach opens everything |
| zero trust and mTLS | limits movement | more complex, needs certificate infrastructure |
| JWT | no calls to the server | no instant revocation |
| opaque tokens with introspection | instant revocation | a request to the issuing server |

The trade-off: **security versus complexity and latency**. The foundation: verification at the entry, authorisation in services, mTLS and a secret vault.

## Interview questions

## Microservices security checklist

1. Tokens are validated at the entry: signature, expiry, issuer, audience.
2. Every service checks permissions itself, not just the gateway.
3. Traffic between services is encrypted, services authenticate each other (mTLS).
4. Rules of "who may call whom" are minimal and explicit.
5. Secrets are not in code and images; rotation exists.
6. Tokens are short-lived; revocation is thought through.
7. Tokens and personal data do not reach the logs.

## Interview questions

<details><summary>1. How does authentication differ from authorisation?</summary>

Authentication establishes who is calling; authorisation decides what they may do. In microservices identity is verified at the entry and permissions in the services.

</details>

<details><summary>2. Why does a token signature detect forgery?</summary>

The signature is computed with a key over the content; changing the content changes the expected signature, and a valid one cannot be forged without the key.

</details>

<details><summary>3. Why is checking permissions only at the gateway not enough?</summary>

The gateway does not know the data owner, and on a call bypassing the gateway (from a compromised service) the check does not run; the service must check itself.

</details>

<details><summary>4. What is zero trust?</summary>

A model in which a position inside the internal network gives no trust: every call is authenticated and authorised, permissions are minimal.

</details>

<details><summary>5. What is mTLS and what does it give?</summary>

TLS with certificates on both sides: traffic encryption and mutual authentication of services; the identity comes from the certificate.

</details>

<details><summary>6. What is checked in a JWT?</summary>

The signature (the expected algorithm and key), the expiry `exp`, the issuer `iss`, the audience `aud` and permissions.

</details>

<details><summary>7. How to pass the user identity down a chain of services?</summary>

Forward the token, or exchange it for a narrow one for the service (token exchange); the service identity is confirmed by mTLS.

</details>

<details><summary>8. How to store secrets?</summary>

In a secret vault with access control and rotation, not in code, images and the repository; short-lived dynamic secrets are preferable.

</details>

<details><summary>9. Gotcha: can a JWT be revoked instantly?</summary>

No: it is valid until `exp`. So tokens are short-lived and revocation is handled by revocation lists or introspection.

</details>

<details><summary>10. Gotcha: can the X-User-Id header added by the gateway be trusted?</summary>

Not if bypassing the gateway is possible: the header can be forged. Accept identity only from a verifiable token or an mTLS channel.

</details>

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
