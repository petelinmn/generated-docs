---
title: "Security in the browser"
lang: en
track: web-platform
kind: module
doc: overview
slug: 17-browser-security
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Security in the browser

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The browser keeps a bank tab next to a random site, so it isolates them by origin. A developer loosens isolation where needed (CORS) and strengthens protection against code injection (escaping, CSP, cookie attributes).

## Key ideas

- An origin is scheme, host and port.
- CORS allows reading a response from another origin; it does not protect the server.
- XSS is a foreign script on your site.
- CSP limits what can execute.
- `HttpOnly`, `Secure`, `SameSite` protect cookies.

## Minimal example

```js
element.textContent = userInput; // never element.innerHTML
```

## When you need it

- ✅ Always, when there are users and foreign data.
- ❌ Relying only on checks in the browser.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | same-origin, CORS, XSS, CSP, cookies |
| [2. Advanced](advanced.en.md) | CSRF, headers, iframe and postMessage, Trusted Types |
| [3. Expert](expert.en.md) | origin isolation, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 17-browser-security level 5` |
| 6. Tests | not generated yet — `/learn web-platform 17-browser-security level 6` |

## Related materials

- Before: [07 · Forms](../07-forms/overview.en.md)
- Next: [18 · Web components](../18-web-components/overview.en.md)
- [15 · Architecture and security (Vue)](../../../vue/modules/15-architecture-and-security/overview.en.md)
- [11 · Threads and limits (Rust Wasm)](../../../rust-wasm/modules/11-threads-and-limits/overview.en.md)
