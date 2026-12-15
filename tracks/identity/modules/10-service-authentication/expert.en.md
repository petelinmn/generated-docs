---
title: "API and service authentication: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
versions: "RFC 8693, RFC 8705, RFC 6749, Kubernetes projected service account tokens, Python 3.14"
status: draft
updated: 2026-12-15
---

# API and service authentication: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The task.** A service calls a service with no user involved. We need to prove *which* service it is (authentication) and limit *what* it may do (authorization). The ways differ in what exactly is the secret and how it is limited.

**An API key.** A long random value; the server stores only its hash. For random high-entropy keys a fast hash (`SHA-256`) is enough; slow password hashes are needed for low-entropy passwords. The comparison is in constant time. The key is shown once at creation; it has an owner, a scope and an expiry.

**mTLS.** The client presents a certificate during the TLS handshake; the server verifies the chain. A token can be **bound** to the certificate: the token has the claim `cnf` with the member `x5t#S256` (the SHA-256 thumbprint of the certificate, RFC 8705); the resource server compares the thumbprint of the presented certificate. A stolen token without the certificate's private key is useless.

**Client credentials.** A token is issued to the application itself by its credentials ([OAuth 2.0](../06-oauth2/overview.en.md)); client authentication is a secret, a JWT assertion or a TLS certificate.

**Token exchange (RFC 8693).** A service swaps a received token for another — for a different recipient or with different rights: `grant_type=urn:ietf:params:oauth:grant-type:token-exchange`, the parameters `subject_token`, `subject_token_type`, and also `requested_token_type`, `audience`, `actor_token`. This keeps the user's context when calling a chain of services, and the token is narrowed for the next recipient.

**Workload identity.** Instead of a long-lived secret the platform issues the workload a short-lived token. In Kubernetes a service account token is attached by a projected volume: `audience` is the token's recipient (by default the API server identifier), `expirationSeconds` is the lifetime (one hour by default, at least 600 seconds).

## Reference

| Way | What is the secret | Strengths | Weaknesses |
|---|---|---|---|
| An API key | the key itself | simple | a leak = access, no binding |
| client credentials + a secret | the client secret | standard, scope limiting | the secret must be stored and rotated |
| mTLS | the certificate's private key | the key never leaves the service, token binding | certificate management |
| workload identity | no long-lived secret | a short lifetime, the platform rotates | depends on the platform |
| token exchange | the original token | keeps context, narrows scope | more complex; a policy is needed |

## Gotchas

### Gotcha 1. A key in the repository

Keys and secrets are not stored in code and images; use a secrets store and rotation.

### Gotcha 2. A key stored in clear

Store the hash (verified: the stored value is not the key); show the key once.

### Gotcha 3. A token without binding

A stolen bearer token works for anyone; with `cnf` another certificate is rejected (verified: `stolen token with another cert: False`).

### Gotcha 4. Too broad a scope

One "shared" key for all services; give each its own and minimal rights.

### Gotcha 5. Unrestricted token exchange

Exchange must narrow rather than widen rights and be allowed only to specific clients.

### Gotcha 6. A long workload token lifetime

A short lifetime and `audience` limit the damage; use platform defaults only deliberately.

## Code review checklist

- [ ] Each service has its own identity, minimal rights and a lifetime.
- [ ] Keys: a hash on the server, constant-time comparison, shown once, rotation.
- [ ] Secrets are not in the repository or images.
- [ ] Where possible tokens are bound (mTLS/`cnf`) and limited by `aud`.
- [ ] Workload identity is preferred to long-lived secrets.
- [ ] Token exchange narrows rights and is allowed to a list of clients.
- [ ] The use of keys and tokens is logged.

## Interview questions

**1. How does an API key differ from an OAuth token?**

<details><summary>Answer</summary>

A key is a static secret without a standard lifetime, scope and binding; a token is issued by a protocol and limited by lifetime, `aud`, `scope`.

</details>

**2. How to store API keys on the server?**

<details><summary>Answer</summary>

Only a hash (SHA-256 is enough for random keys), a constant-time comparison; the key is shown once.

</details>

**3. (Trick) (Trick) Is a slow hash (bcrypt/Argon2) needed for API keys?**

<details><summary>Answer</summary>

No, if the key is random and long: brute force is infeasible; slow hashes are for passwords.

</details>

**4. What does mTLS give?**

<details><summary>Answer</summary>

Mutual authentication at the TLS level: the client proves possession of the certificate's private key.

</details>

**5. What is a certificate-bound token?**

<details><summary>Answer</summary>

A token with `cnf`/`x5t#S256` — the certificate thumbprint; the server compares with the presented one.

</details>

**6. What is token exchange (RFC 8693) for?**

<details><summary>Answer</summary>

To get a token for another recipient or with other rights while keeping the user's context.

</details>

**7. (Trick) (Trick) Can token exchange widen rights?**

<details><summary>Answer</summary>

It must not: the policy limits exchange to narrowing and a list of allowed clients.

</details>

**8. What is workload identity?**

<details><summary>Answer</summary>

The platform gives the service a short-lived token instead of a long-lived secret (for example a Kubernetes service account token).

</details>

**9. What are `audience` and the lifetime of a Kubernetes projected token?**

<details><summary>Answer</summary>

By default `audience` is the API server identifier, the lifetime is an hour, at least 600 s.

</details>

**10. (Trick) (Trick) Why is "one shared key" bad?**

<details><summary>Answer</summary>

It cannot be revoked for one service, no audit and no least privilege.

</details>

## Cheat sheet

```text
an API key: a hash on the server, shown once, rotation
mTLS: cnf / x5t#S256 binds the token to the certificate
token exchange: grant_type=...token-exchange, narrowing rights
workload: a short platform token, audience, lifetime
```

## Related materials

- [Advanced](advanced.en.md), [OAuth 2.0](../06-oauth2/expert.en.md)

## Sources

- [RFC 8693: OAuth 2.0 Token Exchange](https://www.rfc-editor.org/rfc/rfc8693)
- [RFC 8705: OAuth 2.0 Mutual-TLS Client Authentication and Certificate-Bound Access Tokens](https://www.rfc-editor.org/rfc/rfc8705)
- [Kubernetes: Projected Volumes, serviceAccountToken](https://kubernetes.io/docs/concepts/storage/projected-volumes/#serviceaccounttoken)
- [OWASP: REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
- [RFC 6749, раздел 4.4 / section 4.4: Client Credentials Grant](https://www.rfc-editor.org/rfc/rfc6749#section-4.4)
