---
title: "OpenID Connect: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Layers.** OIDC does not change OAuth but defines (1) the scope `openid`, (2) the ID token — a JWT with the mandatory `iss`, `sub`, `aud`, `exp`, `iat`, (3) the `userinfo` endpoint, (4) standard claims and scopes, (5) discovery and client registration.

**ID token validation rules (OIDC Core).** The signature is verified with the issuer's keys (the JWKS at `jwks_uri`) and the algorithm the client expects; `iss` matches the issuer; `aud` contains `client_id`; with several `aud` values `azp` with `client_id` is present; the token has not expired; `nonce` matches what was sent; when `max_age` is requested `auth_time` is checked. All these checks are reproduced on the model.

**`at_hash`.** The left half of the access token's hash, encoded in Base64url; the hash algorithm follows the token's `alg` (SHA-256 for `RS256`). Verified on the example from the specification: `77QmUPtjPfzWtF2AnpK9RQ`.

**Libraries and `nonce`.** The JWT handler in .NET verifies the signature, `iss`, `aud` and the lifetime, but not `nonce`; in ASP.NET Core the OpenID Connect handler additionally creates and compares `nonce` and `state` itself; with manual verification the application does it.

## Reference

| Parameter | Value |
|---|---|
| scope | `openid` (+ `profile`, `email`, `address`, `phone`) |
| flow | the authorization code (with PKCE) |
| document | `<issuer>/.well-known/openid-configuration` |
| keys | `jwks_uri` |
| identifier | (`iss`, `sub`) |
| verification | signature, `iss`, `aud`, `azp`, `exp`, `nonce`, `at_hash`, `auth_time` |

## Gotchas

### Gotcha 1. Reading instead of verifying

`new JsonWebToken(token).GetPayloadValue("sub")` returns a value even from a forgery: reading claims validates nothing.

### Gotcha 2. Email as an identifier

An address can change, be reassigned or be unverified; the identifier is (`iss`, `sub`).

### Gotcha 3. A token for another client

Without checking `aud` a token issued to another application of the same provider is accepted (verified: `wrong aud rejected: aud`).

### Gotcha 4. A forgotten `nonce`

If `nonce` is not checked, an intercepted ID token can be presented again (verified: `replayed nonce rejected: nonce`).

### Gotcha 5. An ID token instead of an access token

The ID token is not for an API: its `aud` is the client. An API must accept access tokens with its own `aud`.

### Gotcha 6. Trusting the discovery document without checking `issuer`

If the `issuer` from the document does not match the address it was fetched from, the document must not be accepted: keys could be substituted.

## Code review checklist

- [ ] The flow is the code + PKCE; `state` and `nonce` are created, stored and compared.
- [ ] The signature, `iss`, `aud` (+ `azp`), `exp` are verified; the algorithm is from an allow-list.
- [ ] The user is identified by (`iss`, `sub`), not by email.
- [ ] The ID token is not used as an access token for an API.
- [ ] After sign-in the application's own session is created; sign-out ends it too.
- [ ] Keys are taken from the provider's `jwks_uri` with caching and rotation.
- [ ] Data from `userinfo` is compared by `sub` with the ID token.

## Interview questions

**1. How does OIDC differ from OAuth 2.0?**

<details><summary>Answer</summary>

OAuth gives access to an API; OIDC adds the ID token and standard ways to learn who signed in (the scope `openid`, `userinfo`, discovery).

</details>

**2. (Trick) Can you tell who the user is from an access token?**

<details><summary>Answer</summary>

You must not rely on it: the format is not defined and its `aud` is the API. For sign-in the ID token is needed.

</details>

**3. What to verify in an ID token?**

<details><summary>Answer</summary>

The signature, `iss`, `aud` (and `azp`), `exp`, `nonce`, and where needed `at_hash` and `auth_time`.

</details>

**4. Why `nonce`?**

<details><summary>Answer</summary>

It binds the ID token to a specific sign-in attempt and does not let an intercepted token be reused.

</details>

**5. (Trick) How does `nonce` differ from `state`?**

<details><summary>Answer</summary>

`state` ties the response to the request (CSRF); `nonce` ties the ID token to the client's session (token replay).

</details>

**6. What is `sub` and how do you identify a user?**

<details><summary>Answer</summary>

A stable identifier at the issuer; the user identifier is the pair (`iss`, `sub`).

</details>

**7. What is in the discovery document?**

<details><summary>Answer</summary>

The endpoint addresses, `jwks_uri`, the supported algorithms and flows; available at `/.well-known/openid-configuration`.

</details>

**8. (Trick) The library verified the token. Is anything else needed?**

<details><summary>Answer</summary>

Yes, at least `nonce` (in .NET it is checked not by the JWT handler but by the application/OIDC handler layer).

</details>

**9. What is `at_hash` for?**

<details><summary>Answer</summary>

It ties the ID token to the access token issued with it; a swapped access token is detected (verified on a model).

</details>

**10. How do you end a session?**

<details><summary>Answer</summary>

Redirect to the provider's `end_session_endpoint` and end the application's own session.

</details>

## Cheat sheet

```text
OIDC = OAuth + scope openid + an ID token
ID token: iss, sub, aud, exp, nonce, (at_hash, auth_time, acr, amr)
user = (iss, sub)   verify: signature, iss, aud, exp, nonce
discovery: /.well-known/openid-configuration → jwks_uri
```

## Related materials

- [Advanced](advanced.en.md), [OAuth 2.0](../06-oauth2/expert.en.md).

## Sources

- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
- [RFC 8414: OAuth 2.0 Authorization Server Metadata](https://www.rfc-editor.org/rfc/rfc8414)
