---
title: "OAuth 2.0: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
versions: "RFC 6749, RFC 6750, RFC 7636, RFC 9700, .NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth 2.0: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Endpoints.** The authorization server provides: the authorization endpoint (`/authorize`, through the browser), the token endpoint (`/token`, a "client → server" call), as well as revocation (RFC 7009), introspection (RFC 7662) and a metadata document (RFC 8414). The token endpoint returns `access_token`, `token_type`, `expires_in`, and when needed `refresh_token` and `scope`.

**The authorization code.** Short-lived (60 s in the model), one-time, bound to `client_id`, `redirect_uri` and `code_challenge`. In the model the very first exchange attempt deletes the record (`pop`), so a repeat gives `invalid_grant`: this limits the damage from an intercepted code.

**PKCE.** The client keeps `code_verifier` to itself; only its hash goes to the server before the exchange. Whoever intercepted `code` does not know the verifier. The method is `S256` (`plain` is acceptable only when `S256` is impossible). The RFC 7636 test vector was reproduced in both Python and C#.

**`redirect_uri`.** The server compares it with the registered one by **exact match**; in the model the path `/cb/evil`, a look-alike domain and an extra parameter are all refused. On an error in `redirect_uri` the server does not redirect the user to an unverified address but shows the error itself.

**Tokens.** OAuth does not define the format of an access token: it may be an opaque string (checked by introspection) or a JWT (RFC 9068).

## Reference

| Parameter | Value |
|---|---|
| `response_type` | `code` |
| `grant_type` | `authorization_code`, `refresh_token`, `client_credentials`, `urn:ietf:params:oauth:grant-type:device_code` |
| `code_challenge_method` | `S256` |
| `code_verifier` | 43–128 characters |
| `token_type` | `Bearer` |
| header | `Authorization: Bearer <token>` |
| `redirect_uri` | an exact match with the registered one |

## Gotchas

### Gotcha 1. Matching `redirect_uri` by prefix

If the beginning of the string or a pattern is compared, the token goes to the attacker's address. In the model `https://app.example/cb/evil` and `https://app.example.evil.com/cb` are refused.

### Gotcha 2. A code without PKCE

An intercepted code (a proxy log, the URL scheme of a mobile application) is exchanged for a token. With PKCE a thief without the verifier gets `invalid_grant: PKCE mismatch`.

### Gotcha 3. Code replay

A second exchange of the same code must be refused; in the model `second use: invalid_grant`. Many servers also revoke the tokens already issued on a replay.

### Gotcha 4. A secret in a public client

A secret baked into an SPA or an application is not a secret.

### Gotcha 5. An access token ≠ proof of identity

OAuth says that the application is allowed something, not who the user is. For sign-in — OpenID Connect.

### Gotcha 6. A broad scope

Requesting `scope` "just in case" violates least privilege; if the token leaks the damage is larger.

## Code review checklist

- [ ] The flow is the authorization code + PKCE (`S256`); implicit and ROPC are not used.
- [ ] `redirect_uri` is an exact match; no patterns or open redirects.
- [ ] `state` is created, bound to the session and compared.
- [ ] The client secret is not in a public client; it is kept in protected storage.
- [ ] The resource server checks `iss`, `aud`, `exp`, `scope`.
- [ ] Refresh tokens are rotated; for public clients — reuse detection.
- [ ] The minimum `scope` is requested.

## Interview questions

**1. How does OAuth 2.0 differ from authentication?**

<details><summary>Answer</summary>

OAuth delegates access to resources, it does not prove identity. For sign-in OpenID Connect on top of OAuth is used.

</details>

**2. Why PKCE?**

<details><summary>Answer</summary>

It binds the code exchange to the initiator of the flow: a stolen code without the `code_verifier` is useless (verified on a model).

</details>

**3. (Trick) What happens if `redirect_uri` is compared by prefix?**

<details><summary>Answer</summary>

The attacker registers/uses an address with the same beginning and gets the code or token. An exact match is needed.

</details>

**4. What is `state` for?**

<details><summary>Answer</summary>

Protection against CSRF on `redirect_uri`: the client compares the value returned by the server with the one it created.

</details>

**5. When to use client credentials?**

<details><summary>Answer</summary>

When the application itself needs a token, with no user (service-to-service calls).

</details>

**6. (Trick) Why not use implicit?**

<details><summary>Answer</summary>

The token is returned in the address bar, ends up in history and logs; there is no PKCE. RFC 9700: do not use.

</details>

**7. How does a public client differ from a confidential one?**

<details><summary>Answer</summary>

A public one cannot keep a secret (an SPA, a mobile application) and relies on PKCE; a confidential one authenticates with a secret.

</details>

**8. What does the resource server check?**

<details><summary>Answer</summary>

The issuer and signature (or introspection), `aud`, `exp` and the needed `scope`.

</details>

**9. (Trick) Does having an access token prove that the user has signed in?**

<details><summary>Answer</summary>

No: the token may have been obtained for another application or without the user's participation. For sign-in — the OpenID Connect ID token.

</details>

**10. Why is the authorization code one-time and short-lived?**

<details><summary>Answer</summary>

To limit the damage on interception (verified: `second use: invalid_grant`).

</details>

## Cheat sheet

```text
code + PKCE(S256)   redirect_uri: exact match   state: compare
client credentials: a token without a user
implicit, ROPC: do not use (RFC 9700)
resource server: iss, aud, exp, scope
```

## Related materials

- [Advanced](advanced.en.md), [Tokens and JWT](../04-tokens-and-jwt/expert.en.md).

## Sources

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6749: The OAuth 2.0 Authorization Framework](https://www.rfc-editor.org/rfc/rfc6749)
- [RFC 9068: JWT Profile for OAuth 2.0 Access Tokens](https://www.rfc-editor.org/rfc/rfc9068)
