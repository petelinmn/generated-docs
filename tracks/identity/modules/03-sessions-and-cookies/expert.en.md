---
title: "Sessions and cookies: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
versions: ".NET 11, Python 3.14, RFC 6265bis (draft), OWASP Session Management Cheat Sheet"
status: draft
updated: 2026-12-15
---

# Sessions and cookies: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**What the browser does with `Set-Cookie`.** It parses the string and checks the limits (the RFC 6265bis draft): a name + value pair over 4096 octets — the cookie is dropped entirely; an attribute value longer than 1024 octets — the attribute is ignored; the lifetime is recommended to be capped at 400 days; many implementations limit headers to 8192 octets. Prefixes are matched case-insensitively.

**Prefixes.** `__Secure-` requires the `Secure` attribute. `__Host-` requires `Secure`, `Path=/` and no `Domain`: such a cookie cannot be set from a neighbouring subdomain and it is bound to a single host. An example of a valid line from the draft: `Set-Cookie: __Host-SID=12345; Secure; Path=/`. OWASP recommends `__Host-` for session identifiers.

**SameSite.** The values are `Strict`, `Lax`, `None`. For an unrecognized value the draft prescribes a default mode equivalent to `Lax`. Do not rely on the default: set it explicitly (in .NET `SameSiteMode.Unspecified` adds no attribute at all).

**State on the server.** The session store must be shared by all instances (a separate fast cache such as [Redis](../../../redis/overview.en.md)), or requests are pinned to an instance. The store also determines the capabilities: "sign out on all devices" means deleting all records of the user.

## Reference

| Parameter | Value |
|---|---|
| identifier entropy | ≥ 64 bits minimum; from a generator — ≥ 128 bits recommended |
| cookie name | generic, not revealing the technology; `__Host-` |
| attributes | `Secure; HttpOnly; SameSite=…; Path=/`, no `Domain` |
| a new identifier | after sign-in and privilege increase |
| timeouts | idle and absolute; values by the value of the resource |
| sign-out | delete the record on the server (+ clear the cookie) |
| response header | `Cache-Control: no-store` for responses with the identifier |

## Gotchas

### Gotcha 1. The default attributes in .NET

`Cookies.Append("theme", "dark")` without `CookieOptions` gives `theme=dark; path=/`: neither `Secure`, nor `HttpOnly`, nor `SameSite` (verified). That is unacceptable for session cookies.

### Gotcha 2. `Path` is not a security boundary

The RFC 6265bis draft says outright that security cannot rely on `Path`: a script of another page of the same origin can read the cookie if it is not `HttpOnly`.

### Gotcha 3. Deleting the cookie ≠ sign-out

Client-side clearing does not invalidate a stolen identifier. Delete the record on the server (verified: after `logout` `get` returns `None`).

### Gotcha 4. The same identifier after sign-in

Without changing the identifier after sign-in, fixation is possible (verified: `fixation, no rotation: True ada`).

### Gotcha 5. `Domain` and subdomains

`Domain=example.com` hands the cookie to all subdomains: a vulnerable or untrusted subdomain can read or overwrite it. Without `Domain` (and with `__Host-`) the cookie belongs to a single host.

### Gotcha 6. An identifier in the URL

An identifier in a URL ends up in logs, history and the `Referer` header. Pass it only in a cookie.

## Code review checklist

- [ ] The identifier is from a CSPRNG, ≥ 128 bits, opaque, contains no user data.
- [ ] Cookie: `__Host-`, `Secure`, `HttpOnly`, an explicit `SameSite`, `Path=/`, no `Domain`.
- [ ] A new identifier is issued after sign-in and a change of rights; foreign identifiers are not accepted.
- [ ] An idle timeout and an absolute lifetime are set.
- [ ] Sign-out deletes the session on the server.
- [ ] The identifier is not in `localStorage`, not in a URL, not in logs.
- [ ] Responses with the identifier carry `Cache-Control: no-store`.

## Interview questions

**1. What is session fixation and how do you defend against it?**

<details><summary>Answer</summary>

The attacker slips a known identifier to the victim and waits for sign-in. Defence: a new identifier after sign-in and privilege increase, and refusing unknown identifiers.

</details>

**2. (Trick) Is deleting the cookie on sign-out enough?**

<details><summary>Answer</summary>

No: a stolen identifier keeps working. The session is deleted on the server.

</details>

**3. What entropy must a session identifier have?**

<details><summary>Answer</summary>

At least 64 bits; when you generate it yourself — at least 128 bits from a CSPRNG (OWASP). `token_urlsafe(32)` gives 256 bits.

</details>

**4. What do `Secure`, `HttpOnly`, `SameSite` do?**

<details><summary>Answer</summary>

`Secure` — only a secure channel; `HttpOnly` — not available to script; `SameSite` — limits sending in cross-site requests.

</details>

**5. How does `__Host-` differ from `__Secure-`?**

<details><summary>Answer</summary>

Both require `Secure`; `__Host-` also requires `Path=/` and no `Domain`, binding the cookie to a single host.

</details>

**6. (Trick) What does `Cookies.Append` in ASP.NET Core give without `CookieOptions`?**

<details><summary>Answer</summary>

A cookie with no `Secure`, `HttpOnly` or `SameSite` (`theme=dark; path=/`).

</details>

**7. Why two timeouts?**

<details><summary>Answer</summary>

Idleness protects an abandoned session, the absolute lifetime protects against endless extension by activity (verified: the session expired after 28900 s although it was in use).

</details>

**8. May a session identifier be kept in `localStorage`?**

<details><summary>Answer</summary>

No: any script of the page will read it. A cookie with `HttpOnly` is needed.

</details>

**9. (Trick) Why is `Domain=example.com` dangerous?**

<details><summary>Answer</summary>

The cookie goes to all subdomains, and an untrusted subdomain can read or overwrite it.

</details>

**10. How do you implement "sign out on all devices"?**

<details><summary>Answer</summary>

Delete all server-side records of the user; this is possible precisely because the state is on the server.

</details>

**11. Why does `Path` not protect?**

<details><summary>Answer</summary>

A script of any page of the same origin can read the cookie if it is not `HttpOnly`; the RFC 6265bis draft says security cannot rely on `Path`.

</details>

## Cheat sheet

```text
sid = token_urlsafe(32)   new one after sign-in   only ones we issued
Set-Cookie: __Host-sid=...; Secure; HttpOnly; SameSite=Lax; Path=/
timeouts: idle + absolute   sign-out = delete on the server
not in localStorage, not in a URL   Cache-Control: no-store
```

## Related materials

- [Advanced](advanced.en.md), [Application security · CSRF](../../../application-security/modules/04-cross-site-requests/expert.en.md).

## Sources

- [Cookies: HTTP State Management Mechanism (the RFC 6265bis draft), sections 4.1 and 5](https://httpwg.org/http-extensions/draft-ietf-httpbis-rfc6265bis.html)
- [OWASP: Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
