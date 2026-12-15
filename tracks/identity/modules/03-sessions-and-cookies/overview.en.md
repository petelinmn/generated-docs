---
title: "Sessions and cookies"
lang: en
track: identity
kind: module
doc: overview
slug: 03-sessions-and-cookies
part: 1
levels: [1, 2, 3, 4]
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
versions: ".NET 11, Python 3.14, RFC 6265bis (draft), OWASP Session Management Cheat Sheet"
status: draft
updated: 2026-12-15
---

# Sessions and cookies

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A server-side session is a record on the server about a signed-in user; the client receives only a random identifier in a cookie. Security rests on three things: the identifier is unguessable, the cookie is protected by attributes (`Secure`, `HttpOnly`, `SameSite`, the `__Host-` prefix), and the session lifecycle — creation after sign-in with a new identifier, timeouts and deletion on sign-out — is managed by the server.

## Key ideas

- The session identifier is a random opaque value from a cryptographic generator with at least 64 bits of entropy (128 bits or more is recommended).
- The cookie with the identifier is set with `Secure`, `HttpOnly`, `SameSite` and the `__Host-` prefix.
- After sign-in and any privilege increase a **new** identifier is issued: otherwise session fixation is possible.
- The server accepts only identifiers it issued.
- A session has an idle timeout and an absolute lifetime.
- Sign-out deletes the session on the server; deleting the cookie on the client is only a supplement.
- Identifiers and tokens are not kept in `localStorage` and `sessionStorage`.

## Minimal example

```python
import secrets
sid = secrets.token_urlsafe(32)
print(len(sid), "chars,", 32 * 8, "bits")
```

```text
43 chars, 256 bits
```

## When to use and when not to

- ✅ Classic server-rendered web applications: a server-side session.
- ✅ Immediate revocation of access is needed (sign out everywhere, blocking).
- ❌ An identifier in the URL (`?sid=...`) or in `localStorage`.
- ❌ Long-lived state in an external token with no way to revoke it where revocation is mandatory.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a server-side session, the identifier, cookie attributes |
| [2. Advanced](advanced.en.md) | session fixation, timeouts, sign-out, storage |
| [3. Expert](expert.en.md) | cookie limits, prefixes, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Passwords and multi-factor authentication](../02-passwords-and-mfa/overview.en.md)
- - Basics: [Authentication and authorization](../01-authn-vs-authz/overview.en.md)
- - Cross-site requests and `SameSite`: [Application security · CSRF](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- - Session store: [Redis](../../../redis/overview.en.md)
- - In ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md)
- - [Track glossary](../../glossary.en.md)
