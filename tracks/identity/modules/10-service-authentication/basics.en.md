---
title: "API and service authentication: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
versions: "RFC 8693, RFC 8705, RFC 6749, Kubernetes projected service account tokens, Python 3.14"
status: draft
updated: 2026-12-15
---

# API and service authentication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OAuth 2.0](../06-oauth2/basics.en.md), [tokens and JWT](../04-tokens-and-jwt/basics.en.md) · **Time:** ~1.5 h

## API keys

An API key is a random string a service presents on a call. The rules: sufficient length and randomness; the server stores **only the hash**; the key is shown once at creation; the comparison is in constant time; the key has an owner and an expiry.

Verified by running (Python 3.14):

```python
class ApiKeys:
    def __init__(self): self.db = {}
    def create(self, owner):
        key = "sk_" + secrets.token_urlsafe(32)
        self.db[hashlib.sha256(key.encode()).hexdigest()] = owner      # high-entropy key: a fast hash is enough
        return key
    def check(self, key):
        h = hashlib.sha256(key.encode()).hexdigest()
        for stored, owner in self.db.items():
            if hmac.compare_digest(stored, h): return owner
        return None
```

```text
key prefix: sk_ | len: 46 | check: billing-svc | wrong: None
stored value is a hash, not the key: True
```

For random high-entropy keys a fast SHA-256 is enough: brute force is infeasible; slow hashes ([password storage](../../../cryptography/modules/04-password-storage/overview.en.md)) are for low-entropy passwords.

## Client credentials

A service gets a token from the authorization server by its identifier and secret ([OAuth 2.0](../06-oauth2/basics.en.md)). The token is limited by lifetime, recipient (`aud`) and scope (`scope`) — better than a static key.

## mTLS and certificate-bound tokens

With mutual TLS the client also presents a certificate and proves possession of its private key. A token is bound to the certificate: it has the claim `cnf` with the member `x5t#S256` — the SHA-256 thumbprint of the certificate (RFC 8705). The resource server compares the thumbprint of the presented certificate with the one in the token.

```python
thumb = b64(hashlib.sha256(der).digest())
def accept(claims, presented_der):
    return claims["cnf"]["x5t#S256"] == b64(hashlib.sha256(presented_der).digest())
```

Verified (the certificate was created in a temporary key, `cryptography`):

```text
cnf: bd2jcqD09O... len 43
same cert accepted: True | stolen token with another cert: False
```

A stolen token without the certificate's private key is useless.

## Token exchange (RFC 8693)

A service that received a user's token swaps it for a token for the next service: a request to the token endpoint with `grant_type=urn:ietf:params:oauth:grant-type:token-exchange`, `subject_token` (the original token), `subject_token_type`, optionally `audience`, `requested_token_type`, `actor_token`. Verified: the built request body:

```text
grant_type=urn%3Aietf%3Aparams%3Aoauth%3Agrant-type%3Atoken-exchange&subject_token=%3Cuser-access-token%3E&subject_token_type=urn%3Aietf%3Aparams%3Aoauth%3Atoken-type%3Aaccess_token&audience=https%3A%2F%2Forders.example
```

The new token is meant only for the next recipient and is usually narrower in rights.

## Workload identity

The platform gives a service a short-lived token instead of a secret that must be stored. In Kubernetes a service account token is attached by a projected volume:

```yaml
volumes:
  - name: api-token
    projected:
      sources:
        - serviceAccountToken:
            audience: api
            expirationSeconds: 3600
            path: token
```

`audience` — whom the token is for (by default the API server identifier), `expirationSeconds` — the lifetime (one hour by default, at least 600 seconds). The recipient must check its own identifier in `aud`.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [OAuth 2.0](../06-oauth2/basics.en.md).

## Sources

- [RFC 8693: OAuth 2.0 Token Exchange](https://www.rfc-editor.org/rfc/rfc8693)
- [RFC 8705: OAuth 2.0 Mutual-TLS Client Authentication and Certificate-Bound Access Tokens](https://www.rfc-editor.org/rfc/rfc8705)
- [Kubernetes: Projected Volumes, serviceAccountToken](https://kubernetes.io/docs/concepts/storage/projected-volumes/#serviceaccounttoken)
- [OWASP: REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
- [RFC 6749, раздел 4.4 / section 4.4: Client Credentials Grant](https://www.rfc-editor.org/rfc/rfc6749#section-4.4)
