---
title: "Exercises: tokens and JWT"
lang: en
track: identity
kind: module
doc: exercises
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
status: draft
updated: 2026-12-15
---

# Exercises: tokens and JWT

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Read the payload

Take the string `eyJzdWIiOiJhZGEiLCJleHAiOjE5MDB9` and get the claims without a key.

<details><summary>Hint</summary>

Base64url, add the `=` padding.

</details>

<details><summary>Solution</summary>

```python
import base64, json
p = "eyJzdWIiOiJhZGEiLCJleHAiOjE5MDB9"
print(json.loads(base64.urlsafe_b64decode(p + "=" * (-len(p) % 4))))
```

```text
{'sub': 'ada', 'exp': 1900}
```

The payload is readable without a key: there must be no secrets in a JWT.

</details>

## 2. Holes in verification

A verifier does `jwt.decode(token, key)` taking the algorithm from the header and not checking `aud`. Name three attacks.

<details><summary>Hint</summary>

The algorithm, the key, the recipient.

</details>

<details><summary>Solution</summary>

1) `alg=none` — a token without a signature. 2) Algorithm substitution: `HS256` with the public key as the secret. 3) A token issued for another service is accepted (no `aud` check). The fix: an allow-list of algorithms, a key bound to an algorithm, verifying `iss`, `aud`, `exp`.

</details>

## 3. Time tolerance

A token is issued for 15 minutes. With what delay after `exp` is it still accepted with the default `ClockSkew`?

<details><summary>Hint</summary>

The tolerance is added to `exp`.

</details>

<details><summary>Solution</summary>

Up to 5 minutes after `exp` (so the token effectively lives 20 minutes). Verified: `expired, skew: valid, sub=ada`. For short tokens set `ClockSkew` explicitly.

</details>

## 4. Rotation

The client got `r1`, refreshed it into `r2`, and a thief presented `r1`. What happens to `r2`?

<details><summary>Hint</summary>

The token family.

</details>

<details><summary>Solution</summary>

Presenting `r1` again is treated as theft, the family is revoked; `r2` also stops working (`legit after replay: unknown or revoked`), the client signs in again.

</details>
