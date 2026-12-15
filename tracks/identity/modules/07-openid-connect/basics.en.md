---
title: "OpenID Connect: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OAuth 2.0](../06-oauth2/basics.en.md), [tokens and JWT](../04-tokens-and-jwt/basics.en.md) · **Time:** ~1.5 h

## How OIDC differs from OAuth

OAuth issues a token for API access and says nothing about the user. OIDC adds the **ID token** — a signed statement "such a user signed in in such a way at such a time for this application". The flow is the same — the authorization code with PKCE; the difference: the scope `openid` is added to the request, and the token endpoint, besides `access_token`, returns `id_token`.

## What is in the ID token

| Claim | Meaning |
|---|---|
| `iss` | the issuer (the provider) |
| `sub` | a stable user identifier at this issuer |
| `aud` | whom the token is for: the application's `client_id` |
| `exp`, `iat` | the lifetime and the issue time |
| `nonce` | the value from the sign-in request |
| `auth_time` | when the user authenticated |
| `acr`, `amr` | the level and methods of authentication |
| `azp` | the party the token was issued to (when there are several recipients) |
| `at_hash` | a hash of the access token issued with it |

The application gets the profile by requesting scopes: `profile`, `email`, `address`, `phone` — groups of standard claims. These data come back in the ID token or on the `userinfo` endpoint (a call with the access token).

## The discovery document

The provider publishes its settings at `<issuer>/.well-known/openid-configuration`: the addresses `authorization_endpoint`, `token_endpoint`, `userinfo_endpoint`, `jwks_uri` (the keys for verifying the signature), the supported algorithms and flows. The client only needs to know the `issuer`; the `issuer` value in the document must match the one the document was requested by and the `iss` of the tokens.

## Verifying the ID token

Verified by running (Python 3.14; for brevity the signature is HS256, real providers usually use `RS256` and keys from `jwks_uri`). Computing `at_hash` — the left half of the SHA-256 of the access token in Base64url — on the example from the specification:

```python
def half_hash(value: str) -> str:
    """at_hash / c_hash: left half of SHA-256, Base64url (alg RS256/HS256)."""
    d = hashlib.sha256(value.encode("ascii")).digest()
    return b64(d[: len(d) // 2])

# OpenID Connect Core 1.0 example access token
print("at_hash:", half_hash("jHkWEdUXMU1BwAsC4vtUsZwnNvTIxEl0z9K3vx5KF0Y"))
```

Verifying the token:

```python
def validate_id_token(token, *, nonce, now, access_token=None, max_age=None):
    h, p, s = token.split(".")
    if json.loads(unb64(h))["alg"] != "HS256": raise IdTokenError("alg")
    if not hmac.compare_digest(hmac.new(KEY, f"{h}.{p}".encode(), hashlib.sha256).digest(), unb64(s)):
        raise IdTokenError("signature")
    c = json.loads(unb64(p))
    if c.get("iss") != ISS: raise IdTokenError("iss")
    aud = [c["aud"]] if isinstance(c.get("aud"), str) else c.get("aud", [])
    if CLIENT not in aud: raise IdTokenError("aud")                    # the client's own ID must be in aud
    if len(aud) > 1 and c.get("azp") != CLIENT: raise IdTokenError("azp")
    if now >= c["exp"]: raise IdTokenError("expired")
    if c.get("nonce") != nonce: raise IdTokenError("nonce")            # binds the token to this login attempt
    if access_token and c.get("at_hash") != half_hash(access_token): raise IdTokenError("at_hash")
    if max_age is not None and now - c["auth_time"] > max_age: raise IdTokenError("auth_time too old")
    return c
```

Result:

```text
at_hash: 77QmUPtjPfzWtF2AnpK9RQ
valid          OK sub=u-42
replayed nonce rejected: nonce
expired        rejected: expired
wrong aud      rejected: aud
other issuer   rejected: iss
swapped AT     rejected: at_hash
max_age        rejected: auth_time too old
multi aud no azp rejected: azp
discovery URL: https://id.example/.well-known/openid-configuration | issuer matches: True
```

- `nonce` did not match — the token is from another sign-in attempt (interception and replay);
- `aud` without our `client_id` — the token was issued to another application;
- `at_hash` did not match — the access token was swapped;
- `auth_time` too old — a repeated sign-in is required if the application needs fresh authentication.

## Verification in .NET

Verified (.NET 11):

```csharp
// Reading claims does NOT validate the token
var jwt = new JsonWebToken(idToken);
Console.WriteLine($"read: sub={jwt.GetPayloadValue<string>("sub")} nonce={jwt.GetPayloadValue<string>("nonce")}");

var result = await handler.ValidateTokenAsync(idToken, new TokenValidationParameters
{
    ValidIssuer = "https://id.example", ValidAudience = "web-app", IssuerSigningKey = key,
    ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.FromSeconds(30),
});
Console.WriteLine($"valid={result.IsValid}, nonce matches: {(string)result.Claims["nonce"] == "n-1"}");
```

```text
read: sub=u-42 nonce=n-1
valid=True, nonce matches: True
```

A trap: the library verifies the signature, issuer, audience and lifetime, but **`nonce` is checked by the application**; reading claims (`JsonWebToken`) validates nothing.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [OAuth 2.0](../06-oauth2/basics.en.md).

## Sources

- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
