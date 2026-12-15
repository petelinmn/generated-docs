---
title: "OAuth attacks and defences: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
versions: "RFC 9700, RFC 9207, RFC 7636, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth attacks and defences: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How attacks combine

Real attacks are chains: an open redirect on a trusted domain + prefix comparison of `redirect_uri` → code interception; no PKCE on the server → a code exchange; no `state` → login CSRF. One missed link is enough. So defences are verified together, not separately.

## Priorities of defences

1. An exact `redirect_uri` on the server (the first line).
2. PKCE mandatory on the server, for all clients.
3. `state`/`nonce` on the client.
4. Short tokens limited by `aud`; refresh rotation.
5. Binding tokens to the sender where the damage is large.
6. Checking `iss` with several providers.

## An open redirect in the client

An open redirect in the application itself (`/go?url=...`) lets a code out from a trusted address. Redirect only to verified paths inside the application.

## Logging and detection

Code reuse, a `state` mismatch, a PKCE refusal, token issuance from unusual addresses are signs of an attack. Record such events ([logging](../../../application-security/modules/13-logging-and-errors/overview.en.md)).

## Checking the provider configuration

Periodically check the console: are there patterns in `redirect_uri`, is mandatory PKCE on, are implicit and the resource owner password allowed, what is the token lifetime.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Application security · API](../../../application-security/modules/11-api-security/advanced.en.md).

## Sources

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 9207: OAuth 2.0 Authorization Server Issuer Identification](https://www.rfc-editor.org/rfc/rfc9207)
- [RFC 7636: Proof Key for Code Exchange](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6819: OAuth 2.0 Threat Model and Security Considerations](https://www.rfc-editor.org/rfc/rfc6819)
- [OWASP: OAuth 2.0 Protocol Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/OAuth2_Cheat_Sheet.html)
