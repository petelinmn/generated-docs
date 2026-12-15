---
title: "OAuth attacks and defences"
lang: en
track: identity
kind: module
doc: overview
slug: 13-oauth-attacks-and-defences
part: 3
levels: [1, 2, 3, 4]
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
versions: "RFC 9700, RFC 9207, RFC 7636, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth attacks and defences

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The OAuth flow goes through the browser, redirects and addresses, so it has typical vulnerabilities: `redirect_uri` substitution, code interception, a PKCE downgrade, request forgery at sign-in (login CSRF), provider substitution (mix-up), token leakage. The defences are known and collected in RFC 9700: exact address comparison, mandatory PKCE, `state` and `nonce`, issuer verification, short-lived and limited tokens. The module shows each attack on a server model with switchable defences.

## Key ideas

- `redirect_uri` substitution: the code goes to the attacker; the defence is an exact string comparison.
- Code interception: a thief without `code_verifier` gets no token; the defence is PKCE.
- A PKCE downgrade: the server must require `code_challenge`.
- Login CSRF: the defence is `state` bound to the session.
- Mix-up: the defence is separate provider settings and verifying the issuer (`iss`).
- Token leakage: a short lifetime, `aud`, binding to the sender, refresh rotation.
- The source of recommendations is RFC 9700.

## Minimal example

```python
registered = "https://app.example/cb"
evil = "https://app.example/cb/../../evil"
print(evil.startswith(registered), evil == registered)
```

```text
True False
```

## When to use and when not to

- ✅ Checking your own flow implementation and provider configuration.
- ✅ Reviewing OAuth/OIDC code and settings.
- ❌ Believing that PKCE on the client closes the downgrade: PKCE on the server is needed.
- ❌ Using patterns in `redirect_uri` and tokens in the address.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `redirect_uri` substitution, code interception, a PKCE downgrade |
| [2. Advanced](advanced.en.md) | login CSRF, mix-up, token leakage |
| [3. Expert](expert.en.md) | RFC 9700 recommendations, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Implementation in Python](../12-implementation-in-python/overview.en.md)
- - Protocol: [OAuth 2.0](../06-oauth2/overview.en.md), [OpenID Connect](../07-openid-connect/overview.en.md)
- - Tokens: [Tokens and JWT](../04-tokens-and-jwt/overview.en.md)
- - Cross-site requests: [Application security · CSRF](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- - [Track glossary](../../glossary.en.md)
