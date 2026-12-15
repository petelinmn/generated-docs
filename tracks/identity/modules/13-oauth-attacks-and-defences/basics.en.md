---
title: "OAuth attacks and defences: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
versions: "RFC 9700, RFC 9207, RFC 7636, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth attacks and defences: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OAuth 2.0](../06-oauth2/basics.en.md), [OpenID Connect](../07-openid-connect/basics.en.md) · **Time:** ~2 h

All the runs below were made on one model (Python 3.14): an authorization server whose defences are switched by flags, so both the success of an attack and its blocking are visible.

```python
class Server:
    """Authorization server with switchable defences, to compare vulnerable and fixed behaviour."""
    def __init__(self, *, exact_redirect, require_pkce):
        self.exact, self.pkce = exact_redirect, require_pkce
        self.registered = "https://app.example/cb"
        self.codes = {}

    def redirect_ok(self, uri):
        return uri == self.registered if self.exact else uri.startswith(self.registered)

    def authorize(self, uri, challenge, user="ada", state=""):
        if not self.redirect_ok(uri): raise PermissionError("redirect_uri not allowed")
        if self.pkce and not challenge: raise PermissionError("PKCE required")
        code = secrets.token_urlsafe(16)
        self.codes[code] = (challenge, user)
        return uri + ("&" if "?" in uri else "?") + urlencode({"code": code, "state": state})

    def token(self, code, verifier=None):
        challenge, user = self.codes.pop(code)
        if challenge and (verifier is None or s256(verifier) != challenge): raise PermissionError("PKCE mismatch")
        return f"token-for-{user}"
```

## 1. `redirect_uri` substitution

If the server compares the address by prefix, the attacker finds an address with the same beginning to which the code will be sent.

```text
prefix match, redirect to https://app.example/cb/../../evil ATTACK SUCCEEDS -> https://app.example/cb/../../evil?code=<issued>&state=
exact match, redirect to https://app.example/cb/../../evil blocked: redirect_uri not allowed
```

The defence: an exact string match. Do not use patterns or "allowed prefixes", including in the provider console.

## 2. Code interception

A code can leak through logs, a browser extension or a mobile application's URL scheme. Without PKCE a thief exchanges the code for a token; with PKCE they cannot.

```text
PKCE off, thief exchanges the code           ATTACK SUCCEEDS -> token-for-ada
PKCE required, thief exchanges the code      blocked: PKCE mismatch
```

## 3. A PKCE downgrade

If the server accepts a request without `code_challenge` too, the attacker simply removes it from the request and the protection is gone.

```text
server requires PKCE: False                  ATTACK SUCCEEDS -> https://app.example/cb?code=<issued>&state=
server requires PKCE: True                   blocked: PKCE required
```

The defence: the server **requires** PKCE and rejects a code exchange with a verifier if the request had no `code_challenge`.

## 4. Login CSRF

The attacker signs in at the provider as themselves, gets a code and makes the victim's browser send it to the application's `redirect_uri`: the victim ends up in someone else's account. The defence is `state`: the application creates a random value, keeps it in the session and compares it on return.

```text
client without state check                   ATTACK SUCCEEDS -> victim logged in as attacker
client with state check                      blocked: state mismatch
```

## What else

- **Mix-up** and the `iss` parameter — the [providers module](../08-identity-providers/advanced.en.md).
- **Tokens in the address**: do not use implicit; the code is exchanged on the server.
- **Token leakage**: a short lifetime, limiting `aud`, binding to a certificate ([service authentication](../10-service-authentication/basics.en.md)).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [OAuth 2.0](../06-oauth2/basics.en.md).

## Sources

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 9207: OAuth 2.0 Authorization Server Issuer Identification](https://www.rfc-editor.org/rfc/rfc9207)
- [RFC 7636: Proof Key for Code Exchange](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6819: OAuth 2.0 Threat Model and Security Considerations](https://www.rfc-editor.org/rfc/rfc6819)
- [OWASP: OAuth 2.0 Protocol Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/OAuth2_Cheat_Sheet.html)
