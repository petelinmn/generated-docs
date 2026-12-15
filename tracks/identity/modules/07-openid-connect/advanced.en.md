---
title: "OpenID Connect: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The user identifier

The pair (`iss`, `sub`) is unique and stable. Do not use email, name or phone as a key: they change, and across providers they coincide for different people. When linking an external account to a local one, store exactly (`iss`, `sub`).

## `nonce`: binding a token to an attempt

The application creates a random `nonce`, saves it in the session and sends it in the sign-in request; the provider returns it in the ID token and the application compares it. This stops a token intercepted from another sign-in from being used. The difference from `state`: `state` ties the response to the request (CSRF protection), `nonce` ties the ID token to the client's session (replay protection).

## What `acr`, `amr`, `auth_time` mean

An application that needs strong authentication requests `acr_values` or `max_age` and checks what is returned: `amr` shows the methods (password, code, key), `auth_time` — when the user signed in. Verified on the model: `max_age=300` rejects a token whose `auth_time` is older than five minutes.

## UserInfo and token size

Profile data can be obtained on the `userinfo` endpoint with the access token instead of putting it into the ID token. The token is then smaller and the data fresher. The `userinfo` response must contain the same `sub` as the ID token: the application compares them.

## Sign-out

OIDC defines client-initiated sign-out (RP-Initiated Logout): the application redirects the user to the provider's `end_session_endpoint`. The application's local session is ended separately: signing out of the provider does not delete the application's server-side session automatically ([sessions](../03-sessions-and-cookies/advanced.en.md)).

## What to do with the ID token next

The ID token is a one-time proof of sign-in. After verification the application creates **its own** session (a cookie) and does not send the ID token to an API as a bearer token: it has a different recipient (`aud` = the client).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [ASP.NET Core · authentication](../../../aspnet-core/modules/09-authentication/basics.en.md).

## Sources

- [OpenID Connect Core 1.0, section 3.1.3.7 (ID token validation)](https://openid.net/specs/openid-connect-core-1_0.html#IDTokenValidation)
- [OpenID Connect RP-Initiated Logout 1.0](https://openid.net/specs/openid-connect-rpinitiated-1_0.html)
