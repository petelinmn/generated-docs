---
title: "Cross-site requests"
lang: en
track: application-security
kind: module
doc: overview
slug: 04-cross-site-requests
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site requests

🌐 [Русский](overview.ru.md) · **English**

## In short

A foreign site can make the user's browser send a request to yours, and the browser attaches cookies. The same-origin policy stops the foreign page from reading the response but does not cancel the request itself. That is where CSRF comes from. CORS relaxes this policy; it does not add protection.

## Key ideas

- An origin is scheme, host and port; a site is broader: scheme and registrable domain.
- CSRF relies on cookies being attached automatically.
- CSRF defences: checking `Sec-Fetch-Site` or `Origin`, a token, `SameSite`.
- Never change state with `GET`.
- CORS lets a foreign page read the response; it is not authorization.
- XSS on your own page bypasses every CSRF defence.
- Framing is forbidden with `frame-ancestors`.

## Minimal example

```python
ALLOWED = "https://bank.example"
for origin in ["https://bank.example", "https://bank.example.evil.net"]:
    print(origin, origin.startswith(ALLOWED), origin == ALLOWED)
```

```text
https://bank.example True True
https://bank.example.evil.net True False
```

Compare the whole origin, not its beginning.

## When to apply it and when not

- ✅ CSRF protection is needed when the browser attaches credentials by itself: cookies, HTTP authentication, a client certificate.
- ❌ An API that accepts only a token in the `Authorization` header is not exposed to classic CSRF.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | origin and site, cookies, CSRF and its defence |
| [2. Advanced theory](advanced.en.md) | Fetch Metadata, protection in ASP.NET Core, CORS, clickjacking |
| [3. Expert theory](expert.en.md) | SameSite and CORS rules, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 04-cross-site-requests level 5` |
| 6. Tests | not created yet — `/learn application-security 04-cross-site-requests level 6` |

## Related materials

- Prerequisites: [HTTP](../../../networks/modules/05-http/overview.en.md), [XSS](../03-xss/overview.en.md)
- In the browser: [JavaScript security](../../../javascript/modules/20-security/overview.en.md), [fetch and the DOM](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- Next step: [05 · Access control](../05-access-control/overview.en.md)
- ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md)
- [Identity · Sessions and cookies](../../../identity/modules/03-sessions-and-cookies/overview.en.md)
- [10 · Security (Django)](../../../django/modules/10-security/overview.en.md)
