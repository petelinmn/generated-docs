---
title: "Tokens and JWT: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
versions: ".NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14, RFC 7519, RFC 7515, RFC 8725, RFC 9068"
status: draft
updated: 2026-12-15
---

# Tokens and JWT: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Compact serialization.** A JWS in compact notation: `BASE64URL(UTF8(header)) . BASE64URL(payload) . BASE64URL(signature)`; the signature is computed over the ASCII string `header.payload` exactly as transmitted, not over "reformatted" JSON. Verified: a token with a payload of three claims takes 180 characters, two dots.

**Algorithms.** `HS256/384/512` — HMAC; `RS256` — RSASSA-PKCS1-v1_5 with SHA-256; `ES256` — ECDSA on P-256; `PS256` — RSASSA-PSS; `EdDSA`. The algorithm `none` means a token without a signature; RFC 8725 requires libraries not to accept it unless the application explicitly allows it, and signed tokens to be verified only with permitted algorithms.

**Critical implementation pitfalls.** (1) The verifier must bind a key to an algorithm. (2) Signatures are compared in constant time. (3) An `HS256` key is at least 256 bits of random data, not a password. (4) The headers `jku`, `x5u`, `jwk`, `kid` come from the attacker: key URLs come from configuration, not from the token, and `kid` is used only as a lookup key in a trusted set.

**State.** A self-contained token carries the state to the client; the price is the inability to revoke without extra state on the server.

## Reference

| Parameter | Recommendation |
|---|---|
| algorithm | an allow-list; `RS256`/`ES256`/`EdDSA` with several verifiers |
| access-token lifetime | minutes |
| `iss`, `aud`, `exp` | always verify |
| `typ` | tell kinds of tokens apart (for example `at+jwt`) |
| keys | JWKS, rotation by `kid`, caching with a limit |
| refresh token | rotation, reuse detection |
| `ClockSkew` (.NET) | 5 minutes by default; reduce and set explicitly |
| browser storage | not `localStorage`/`sessionStorage` |

## Gotchas

### Gotcha 1. The payload is not encrypted

Anyone sees the payload: verified — `payload visible without key` shows all the claims. There must be no secrets in a JWT (encryption is JWE, a different format).

### Gotcha 2. `alg=none`

A token without a signature is accepted if the library chooses the algorithm from the header. In the model the allow-list rejects it (`rejected: alg 'none' not allowed`).

### Gotcha 3. Algorithm substitution

An `HS256` token signed with the public key is accepted by a naive verifier (`forged, naive : root`) and rejected by a strict one (`forged, strict: rejected`).

### Gotcha 4. `ClockSkew` in .NET

5 minutes by default: an expired token stays accepted (verified: `expired, skew: valid, sub=ada`). If the lifetime is short, a 5-minute tolerance may exceed the lifetime itself.

### Gotcha 5. A key error instead of a forgery error

In .NET a signature from another token gives `SecurityTokenSignatureKeyNotFoundException` although the key was found: on a signature mismatch the library tries all keys and reports it that way (verified: `swapped body`). Do not rely on the exception type as the reason for the refusal.

### Gotcha 6. A "short" token that lives long

A token is checked only by the signature and the lifetime; until it expires it works even if the user has been blocked. Without revocation, blocking takes effect after the token's lifetime.

## Code review checklist

- [ ] The algorithm is set by an allow-list; `none` is forbidden; a key is bound to an algorithm.
- [ ] The signature, `iss`, `aud`, `exp`/`nbf` are verified; `ClockSkew` is set explicitly.
- [ ] Keys come from configuration or a trusted JWKS, not from the token's `jku`/`jwk`.
- [ ] The access-token lifetime is minutes; refresh tokens are rotated and stored on the server.
- [ ] There are no secrets in the payload; the token is not logged and not kept in `localStorage`.
- [ ] For `HS256` — a random key of ≥ 256 bits.
- [ ] Revocation is provided for (a short lifetime, a `jti` list or introspection).

## Interview questions

**1. What does a JWT consist of, and is it encrypted?**

<details><summary>Answer</summary>

A header, a payload and a signature in Base64url. It is encoding, not encryption: anyone reads the payload; encryption is JWE.

</details>

**2. (Trick) What does `alg=none` give?**

<details><summary>Answer</summary>

A token without a signature. If the verifier picks the algorithm from the header, an attacker issues any claims. The defence is an allow-list of algorithms.

</details>

**3. How does `HS256` differ from `RS256`, and when to choose which?**

<details><summary>Answer</summary>

`HS256` — a shared secret (a verifier can also issue); `RS256` — the private key at the issuer, the public key at verifiers. With several verifiers — asymmetric.

</details>

**4. What to check besides the signature?**

<details><summary>Answer</summary>

`iss`, `aud`, `exp`, `nbf`, the token type, the algorithm against an allow-list.

</details>

**5. (Trick) What is algorithm substitution?**

<details><summary>Answer</summary>

A token with `alg=HS256` signed with an HMAC using the public key as the secret; a naive verifier accepts it (in the model `forged, naive : root`).

</details>

**6. How do you revoke a JWT?**

<details><summary>Answer</summary>

Not without state: a short lifetime, a `jti` list, introspection or revoking the refresh token.

</details>

**7. What is refresh-token rotation?**

<details><summary>Answer</summary>

Each refresh issues a new refresh token and invalidates the previous one; presenting an invalidated one again leads to revoking the family (verified on a model).

</details>

**8. Why `kid` and JWKS?**

<details><summary>Answer</summary>

`kid` picks a key from the set; JWKS publishes public keys and allows rotating keys without downtime.

</details>

**9. (Trick) Why not trust `jku` and `jwk` from the header?**

<details><summary>Answer</summary>

The attacker sets them; they will point to their own key. Keys come from configuration.

</details>

**10. Why check `aud`?**

<details><summary>Answer</summary>

A token for service A must not work on service B (verified: `SecurityTokenInvalidAudienceException`).

</details>

**11. Why is the default `ClockSkew` in .NET dangerous?**

<details><summary>Answer</summary>

5 minutes of tolerance: an expired token is accepted for another 5 minutes. Set the value explicitly.

</details>

## Cheat sheet

```text
JWT = h.p.s (Base64url)   the payload is visible to all   signature = integrity
verify: alg (allow-list) → signature → iss → aud → exp/nbf
access: minutes   refresh: rotation + reuse detection
revocation: short lifetime | jti | introspection
```

## Related materials

- [Advanced](advanced.en.md), [Cryptography · digital signatures](../../../cryptography/modules/06-digital-signatures/expert.en.md).

## Sources

- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [RFC 7519: JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [RFC 7515: JSON Web Signature](https://www.rfc-editor.org/rfc/rfc7515)
- [Microsoft.IdentityModel.Tokens: TokenValidationParameters](https://learn.microsoft.com/en-us/dotnet/api/microsoft.identitymodel.tokens.tokenvalidationparameters)
