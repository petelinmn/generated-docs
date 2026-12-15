---
title: "Tokens and JWT: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
versions: ".NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14, RFC 7519, RFC 7515, RFC 8725, RFC 9068"
status: draft
updated: 2026-12-15
---

# Tokens and JWT: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [sessions and cookies](../03-sessions-and-cookies/basics.en.md), [hashes and MAC](../../../cryptography/modules/02-hashes-and-mac/basics.en.md) · **Time:** ~1.5 h

## What a JWT consists of

A JWT (RFC 7519) is a string of three parts separated by dots:

```text
BASE64URL(header) . BASE64URL(payload) . BASE64URL(signature)
```

- **The header** — metadata: the algorithm (`alg`), the type (`typ`), the key identifier (`kid`).
- **The payload** — claims: who (`sub`), who issued it (`iss`), for whom (`aud`), until when (`exp`), plus your own.
- **The signature** — the result of signing `header.payload`.

This is the JWS form (RFC 7515, signature) in compact notation. Important: Base64url is **encoding, not encryption**. Anyone can read the payload.

| Claim | Meaning (RFC 7519) |
|---|---|
| `iss` | who issued the token |
| `sub` | whom the token is about |
| `aud` | whom the token is intended for |
| `exp` | the moment after which the token is invalid |
| `nbf` | the moment before which the token is invalid |
| `iat` | the issue time |
| `jti` | a unique token identifier |

## Issuing and verifying

Verified by running (Python 3.14, standard library only; HS256 is HMAC-SHA256):

```python
def verify(token, key, *, iss, aud, now, leeway=0):
    h, p, s = token.split(".")
    header = json.loads(unb64(h))
    if header.get("alg") != "HS256":                      # allow-list, never trust the header's choice
        raise Invalid(f"alg {header.get('alg')!r} not allowed")
    expected = hmac.new(key, f"{h}.{p}".encode(), hashlib.sha256).digest()
    if not hmac.compare_digest(expected, unb64(s)):       # constant-time comparison
        raise Invalid("bad signature")
    c = json.loads(unb64(p))
    if c.get("iss") != iss: raise Invalid("bad iss")
    if aud not in ([c["aud"]] if isinstance(c.get("aud"), str) else c.get("aud", [])): raise Invalid("bad aud")
    if "exp" not in c or now > c["exp"] + leeway: raise Invalid("expired")
    if "nbf" in c and now < c["nbf"] - leeway: raise Invalid("not yet valid")
    return c
```

Result (`now=1500`, the token was issued with `exp=1900`):

```text
2 dots; 180 chars
{'alg': 'HS256', 'typ': 'JWT'} ada
ok: ada
expired      rejected: expired
expired+leeway ACCEPTED
wrong aud    rejected: bad aud
wrong iss    rejected: bad iss
tampered     rejected: bad signature
alg=none     rejected: alg 'none' not allowed
payload visible without key: {'iss': 'https://id.example', 'sub': 'ada', 'aud': 'api', 'iat': 1000, 'exp': 1900}
wrong key    rejected: bad signature
```

What matters here:

- `alg` is checked against an **allow-list**, not taken blindly from the header;
- signatures are compared in constant time (`hmac.compare_digest`);
- `iss`, `aud` and the lifetime are checked; `exp` is mandatory;
- the time tolerance (`leeway`) compensates for clock drift but makes a token "live" past its lifetime: `expired+leeway  ACCEPTED`.

Changing the payload without the key breaks the signature (`tampered`), but the payload itself is visible without the key: the signature does not hide data.

## Access and refresh tokens

- **An access token** is presented to the API; it lives for minutes (for example 5–15). A compromise is limited by the lifetime.
- **A refresh token** is for getting a new access token without signing in again; it is stored and checked on the server, lives longer and is **rotated**: each refresh issues a new refresh token and the old one becomes invalid.

How these tokens are issued by the protocol is covered in the OAuth 2.0 module.

## Verification in .NET

Verified by running (.NET 11, `Microsoft.IdentityModel.JsonWebTokens` 8.x):

```csharp
var handler = new JsonWebTokenHandler();

// "at" fixes the validation time so the output is reproducible
TokenValidationParameters Rules(DateTime at, TimeSpan skew) => new()
{
    ValidIssuer = "https://id.example",
    ValidAudience = "api",
    IssuerSigningKey = key,
    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],      // allow-list of algorithms
    LifetimeValidator = (nbf, exp, _, _) => at <= exp!.Value + skew && at >= nbf!.Value - skew,
};

var r = await handler.ValidateTokenAsync(token, Rules(issued.AddMinutes(16), TimeSpan.Zero));
```

```text
fresh        : valid, sub=ada
expired      : SecurityTokenInvalidLifetimeException
expired, skew: valid, sub=ada
wrong aud    : SecurityTokenInvalidAudienceException
swapped body : SecurityTokenSignatureKeyNotFoundException
default ClockSkew: 00:05:00
```

A trap: the default `ClockSkew` is 5 minutes, so an expired token is still accepted for another 5 minutes. Set it explicitly.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Cryptography · digital signatures](../../../cryptography/modules/06-digital-signatures/basics.en.md).

## Sources

- [RFC 7519: JSON Web Token (JWT)](https://www.rfc-editor.org/rfc/rfc7519)
- [RFC 7515: JSON Web Signature (JWS)](https://www.rfc-editor.org/rfc/rfc7515)
- [RFC 8725: JSON Web Token Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
