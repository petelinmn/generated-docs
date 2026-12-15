---
title: "OAuth 2.0: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
versions: "RFC 6749, RFC 6750, RFC 7636, RFC 9700, .NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth 2.0: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Choosing a flow

| Situation | Flow |
|---|---|
| a web application with a server, an SPA, mobile, desktop (a user is present) | the authorization code + PKCE |
| a service calls a service (no user) | client credentials |
| a device without a browser (TV, console) | the device authorization grant (RFC 8628) |
| Implicit, the resource owner password (ROPC) | do not use (RFC 9700) |

RFC 9700 (Best Current Practice, 2025): PKCE for all clients where possible and mandatory for public ones; `redirect_uri` is compared by exact string match; implicit — do not use; ROPC — do not use.

## Public and confidential clients

- A **confidential** client can keep a secret (a server application): it authenticates at the token endpoint.
- A **public** client (an SPA, a mobile application) cannot keep a secret: it relies on PKCE and an exact `redirect_uri`.

A client secret in a mobile application or in JavaScript becomes public: it will be extracted.

## `state` and request forgery

`state` is a random value that the client creates before sending, binds to the session and compares on return. Without it an attacker slips the victim their own `code`, and the victim "signs in" to someone else's account or links someone else's account (CSRF on `redirect_uri`). In the model the check is `q["state"][0] == state`.

## Refreshing tokens

A refresh token is obtained with the user's consent; it is exchanged for a new access token. For public clients RFC 9700 requires either binding the token to the sender or rotating refresh tokens with reuse detection ([tokens](../04-tokens-and-jwt/advanced.en.md)).

## What the resource server checks

1. The token was issued by a trusted server (`iss`, the signature or introspection).
2. The token is meant for it (`aud`).
3. The token has not expired (`exp`).
4. The token has the needed scope (`scope`) for this operation.
5. Ownership of the object by the subject is checked separately ([authorization models](../05-authorization-models/advanced.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Application security · API security](../../../application-security/modules/11-api-security/advanced.en.md).

## Sources

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 8628: OAuth 2.0 Device Authorization Grant](https://www.rfc-editor.org/rfc/rfc8628)
- [RFC 7009: Token Revocation](https://www.rfc-editor.org/rfc/rfc7009), [RFC 7662: Token Introspection](https://www.rfc-editor.org/rfc/rfc7662)
