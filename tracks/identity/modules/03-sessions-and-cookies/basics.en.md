---
title: "Sessions and cookies: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
versions: ".NET 11, Python 3.14, RFC 6265bis (draft), OWASP Session Management Cheat Sheet"
status: draft
updated: 2026-12-15
---

# Sessions and cookies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [authentication and authorization](../01-authn-vs-authz/basics.en.md), HTTP headers · **Time:** ~1.5 h

## How a server-side session works

1. The user signs in (password, MFA).
2. The server creates a record in a store: the identifier, the user, the creation time and the last activity time.
3. The identifier is sent to the client in a `Set-Cookie` header.
4. The browser adds the cookie to every request; the server finds the record and recognizes the user.

Verified by running (Python 3.14):

```python
class SessionStore:
    def create(self, user=None):
        sid = secrets.token_urlsafe(32)                       # 256 random bits from the OS CSPRNG
        self.data[sid] = {"user": user, "created": self.now, "seen": self.now}
        return sid

    def get(self, sid):
        s = self.data.get(sid)
        if s is None:
            return None                                       # never accept an ID we did not issue
        if self.now - s["seen"] > self.idle or self.now - s["created"] > self.absolute:
            del self.data[sid]
            return None
        s["seen"] = self.now
        return s
```

The identifier is 32 random bytes (`token_urlsafe(32)`): 43 characters, 256 bits. OWASP recommends at least 64 bits of entropy for an identifier and, when generating your own, a cryptographically secure generator with a size of at least 128 bits. The identifier must be opaque: no user names or timestamps inside.

## Cookie attributes

Verified: Python (`http.cookies`) produces for a session cookie

```text
Set-Cookie: __Host-sid=...; HttpOnly; Max-Age=28800; Path=/; SameSite=Lax; Secure
```

| Attribute | What it does |
|---|---|
| `Secure` | the cookie is sent only over a secure channel |
| `HttpOnly` | the cookie is not available to script (`document.cookie`): theft through XSS is harder |
| `SameSite` | `Strict`, `Lax` or `None`: when the cookie is sent in cross-site requests |
| `Max-Age`, `Expires` | lifetime; when both are present `Max-Age` takes precedence |
| `Domain` | if absent, the cookie is returned only to the origin host (no subdomains) |
| `Path` | the path scope; security cannot rely on it |

`Secure` and `HttpOnly` are independent of each other. `__Host-` in the name is a prefix: the browser accepts such a cookie only if it was set with `Secure`, `Path=/` and no `Domain`.

## Cookies in ASP.NET Core

Verified by running (ASP.NET Core 11, `TestServer`):

```csharp
c.Response.Cookies.Append("__Host-sid", "abc123", new CookieOptions
{
    HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, Path = "/", MaxAge = TimeSpan.FromHours(8),
});
```

```text
/login:   __Host-sid=abc123; max-age=28800; path=/; secure; samesite=lax; httponly
/logout:  __Host-sid=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; secure
/default: theme=dark; path=/
```

The last line is a trap: by default `CookieOptions` adds neither `Secure`, nor `HttpOnly`, nor `SameSite`. Set the attributes explicitly. Sign-out (`Cookies.Delete`) sets the cookie in the past; `Path` and `Secure` must match the original.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Application security · cross-site requests](../../../application-security/modules/04-cross-site-requests/basics.en.md).

## Sources

- [OWASP: Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [Cookies: HTTP State Management Mechanism (the RFC 6265bis draft)](https://httpwg.org/http-extensions/draft-ietf-httpbis-rfc6265bis.html)
- [ASP.NET Core: CookieOptions](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.cookieoptions)
