---
title: "OAuth 2.0: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
versions: "RFC 6749, RFC 6750, RFC 7636, RFC 9700, .NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth 2.0: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tokens and JWT](../04-tokens-and-jwt/basics.en.md), [sessions and cookies](../03-sessions-and-cookies/basics.en.md) · **Time:** ~2 h

## Roles

| Role | Who |
|---|---|
| resource owner | the user whose data is needed |
| client | the application asking for access |
| authorization server | issues tokens after consent |
| resource server | the API accepting the token |

The token is presented in the header `Authorization: Bearer <token>` (RFC 6750); whoever presents it gets access, so the token is stored and transmitted only over a secure channel.

## The authorization code with PKCE

1. The client creates a random `code_verifier` and computes `code_challenge = BASE64URL(SHA256(verifier))`.
2. The browser goes to the authorization server with `client_id`, `redirect_uri`, `scope`, `state`, `code_challenge`, `code_challenge_method=S256`.
3. The user signs in and consents; the server returns the browser to `redirect_uri` with `code` and `state`.
4. The client checks `state` and sends `code` and `code_verifier` to the token endpoint.
5. The server compares `SHA256(verifier)` with the stored `challenge` and issues a token.

Verified by running (Python 3.14): computing the challenge on the test vector of RFC 7636 (appendix B):

```python
def b64(b): return base64.urlsafe_b64encode(b).rstrip(b"=").decode()
def s256(verifier): return b64(hashlib.sha256(verifier.encode("ascii")).digest())
```

```text
S256 challenge: E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
```

The result matched the vector from the RFC. The same computation in C# (.NET 11):

```csharp
static string Challenge(string verifier) =>
    Base64Url.EncodeToString(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
```

```text
E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
verifier: 43 chars
```

`code_verifier` is 43–128 characters from a safe alphabet (RFC 7636); 32 random bytes give 43 characters.

## A model of the authorization server

A minimal in-memory server: issues a one-time code and checks PKCE.

```python
class AuthServer:
    """Authorization code flow with PKCE, in memory."""
    def __init__(self):
        self.clients = {"web": {"redirect_uris": {"https://app.example/cb"}, "secret": None}}
        self.codes = {}

    def authorize(self, client_id, redirect_uri, state, challenge, method, user, scope):
        c = self.clients.get(client_id)
        if c is None or redirect_uri not in c["redirect_uris"]:        # exact match, never a prefix or pattern
            raise PermissionError("invalid redirect_uri")              # do NOT redirect to an unregistered URI
        if method != "S256": raise PermissionError("S256 required")
        code = secrets.token_urlsafe(24)
        self.codes[code] = dict(client_id=client_id, redirect_uri=redirect_uri, challenge=challenge,
                                user=user, scope=scope, exp=time.time() + 60)
        return redirect_uri + "?" + urlencode({"code": code, "state": state})

    def token(self, grant_type, code, client_id, redirect_uri, code_verifier):
        rec = self.codes.pop(code, None)                              # single use: removed on first try
        if rec is None or rec["exp"] < time.time(): raise PermissionError("invalid_grant")
        if rec["client_id"] != client_id or rec["redirect_uri"] != redirect_uri: raise PermissionError("invalid_grant")
        if s256(code_verifier) != rec["challenge"]: raise PermissionError("invalid_grant: PKCE mismatch")
        return {"access_token": secrets.token_urlsafe(16), "token_type": "Bearer", "expires_in": 900, "scope": rec["scope"]}
```

Run:

```text
S256 challenge: E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
state echoed: True | verifier length: 43
token: Bearer 900 read
thief without verifier: invalid_grant: PKCE mismatch
second use: invalid_grant
redirect https://app.example/cb/evil -> invalid redirect_uri
redirect https://app.example.evil.com/cb -> invalid redirect_uri
redirect https://app.example/cb?x=1 -> invalid redirect_uri
```

What the run shows: `state` comes back unchanged (the client compares it); a code without the right `code_verifier` is useless; the code is one-time; `redirect_uri` is compared by exact match (a path, a look-alike domain and an extra parameter are all refused).

## Client credentials

The application gets a token on its own behalf: `POST /token` with `grant_type=client_credentials`, the client identifier and secret (or another way of authenticating the client). There is no user and no refresh token. Used between services.

## Scope

`scope` is a list of rights that the client requests and the server grants (for example `read`, `orders:write`). The resource server checks that the token has the needed scope and that the token was issued for it (`aud`).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Tokens and JWT](../04-tokens-and-jwt/basics.en.md).

## Sources

- [RFC 6749: The OAuth 2.0 Authorization Framework](https://www.rfc-editor.org/rfc/rfc6749)
- [RFC 7636: Proof Key for Code Exchange (PKCE)](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6750: Bearer Token Usage](https://www.rfc-editor.org/rfc/rfc6750)
- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
