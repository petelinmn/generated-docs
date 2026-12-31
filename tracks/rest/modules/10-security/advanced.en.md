---
title: "10 · Security: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 10 · Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## API keys

- Long and random, with a recognisable prefix so that leaks in repositories can be found.
- Shown once, stored as a hash.
- Has an owner, permissions, a lifetime and can be revoked.
- Two keys at a time are enough to replace one without downtime.

A key identifies an application, not a person.

## OAuth 2.0

A user lets an application access data without giving it the password. Participants: the resource owner, the client, the authorization server, the API (resource server).

| Flow | For whom |
|---|---|
| Authorization Code + PKCE | web, mobile, desktop |
| Client Credentials | a server without a user |
| Device Authorization | devices without a keyboard |

Implicit and handing the password to the client are not recommended (RFC 9700).

A **scope** limits what a token may do: `orders:read`. A scope does not replace the owner check: the right to read orders does not mean other people's.

## Checking a token

A **JWT** is a signed set of claims that the API verifies itself. It checks the signature with an allowed algorithm, the issuer `iss`, the audience `aud`, the expiry `exp`. The content is encoded, not encrypted. Revoking such a token early is hard, so its lifetime is kept short. An opaque token is checked by asking the authorization server (introspection) — revocation works at once, but a request is needed.

## CORS in more detail

| Rule | Meaning |
|---|---|
| simple requests | `GET`, `HEAD`, some `POST` go without a preflight |
| `Access-Control-Allow-Credentials` | needed for cookies, incompatible with `*` |
| `Access-Control-Max-Age` | how long a preflight is cached |
| `Access-Control-Expose-Headers` | which response headers a script sees |

A browser sends a simple request right away and only withholds the response from the script: a changing action has already happened. Forged requests with cookies are stopped by [separate measures](../../../application-security/modules/04-cross-site-requests/overview.en.md).

## Other measures

- Limits on body size, JSON depth and number of items.
- [Rate limits](../09-reliability/basics.en.md), especially on sign-in.
- Separate input and output models, so an extra field is not returned.
- Checking addresses the server fetches at a client's request ([SSRF](../../../application-security/modules/06-ssrf/overview.en.md)).
- An inventory of all addresses: a forgotten old version is an entrance too.

## Best practices

- Deny by default: a new address is closed until opened.
- The owner filter goes straight into the database query.
- An "other user" test for every address.
- Secrets and tokens do not reach logs.

## Common mistakes

- ❌ The role is taken from the body or an unsigned header → ✅ from a verified token.
- ❌ `Access-Control-Allow-Origin` echoes any `Origin` together with credentials → ✅ a whitelist.
- ❌ Only the user interface checks permissions → ✅ the server does.

## Related materials

- [Access control](../../../application-security/modules/05-access-control/overview.en.md)

## Sources

- [RFC 9700: OAuth 2.0 Security Best Current Practice](https://www.rfc-editor.org/rfc/rfc9700.html)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725.html)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636.html)
