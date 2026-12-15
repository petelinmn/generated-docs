---
title: "Authentication and authorization: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 01-authn-vs-authz
part: 1
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4"
status: draft
updated: 2026-12-15
---

# Authentication and authorization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP basics · **Time:** ~1 h

## Two questions

Every protected request passes two checks:

| Step | Question | Result on failure |
|---|---|---|
| Authentication | who are you? | `401 Unauthorized` |
| Authorization | may you do this action on this resource? | `403 Forbidden` |

The names mislead: `401 Unauthorized` actually means "no valid credentials". In a `401` response the server must send a `WWW-Authenticate` header (RFC 9110).

## Terms

- **Subject, principal** — the one who acts: a person, a service, a device.
- **Account** — a record of the subject in the system; **identity** — what is asserted about it.
- **Credentials** — what is used to prove identity.
- **Resource, action** — what is acted on and what is done; a permission is the triple "subject, action, resource".

## Authentication factors

| Factor | What it is | Examples |
|---|---|---|
| knowledge | something you know | a password, a PIN |
| possession | something you have | a hardware key, a phone with an app |
| inherence | something you are | a fingerprint, a face |

Multi-factor authentication (MFA) requires **different** factors: a password and a security question are both "knowledge", that is one factor. Details are in the [next module](../02-passwords-and-mfa/basics.en.md).

## 401 and 403 in practice

Verified by running (Python 3.14, built-in `http.server`): a server with two users.

```python
if user is None:                       # authentication failed: who are you?
    return self.reply(401, "who are you?", {"WWW-Authenticate": "Bearer"})
if self.path == "/admin" and user[1] != "admin":   # authorization failed
    return self.reply(403, "not allowed")
```

The results: `/me` without a token — `401`; `/me` with Ada's token — `200 hello ada`; `/admin` with Ada's token — `403`; `/admin` with root's token — `200`.

## A session or a token

After sign-in the server must remember who you are. Two ways:

| | Session | Token |
|---|---|---|
| Where the state is | on the server; the client holds an identifier | in the token itself; the server checks the signature |
| Revocation | delete the record on the server | harder: a revocation list or a short lifetime |
| Scale | a shared store between servers | verification without a store lookup |

More: [sessions and cookies](../03-sessions-and-cookies/overview.en.md), [tokens and JWT](../04-tokens-and-jwt/overview.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Application security · access control](../../../application-security/modules/05-access-control/overview.en.md).

## Sources

- [RFC 9110, section 15.5.2 (401 Unauthorized)](https://www.rfc-editor.org/rfc/rfc9110#name-401-unauthorized)
- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
