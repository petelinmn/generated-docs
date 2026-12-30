---
title: "Security in the browser: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Security in the browser: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## CSRF

A foreign site makes the browser send a request with your cookies. Protection: `SameSite`, a token in the request, checking `Origin` or `Sec-Fetch-Site`. `GET` must not change data.

## iframe and postMessage

```js
window.addEventListener('message', event => {
  if (event.origin !== 'https://pay.example') return;
  handle(event.data);
});
frame.contentWindow.postMessage({ type: 'start' }, 'https://pay.example');
```

Always check `origin` and name the recipient. Foreign content goes into `<iframe sandbox>`.

## Headers

| Header | Why |
|---|---|
| `Strict-Transport-Security` | HTTPS only |
| `Content-Security-Policy: frame-ancestors` | against clickjacking |
| `X-Content-Type-Options: nosniff` | no type guessing |
| `Referrer-Policy` | what goes into `Referer` |
| `Permissions-Policy` | camera, geolocation and so on |

## Third-party scripts

A script from a CDN has all the rights of the page. `integrity="sha384-…" crossorigin="anonymous"` checks that the file was not substituted.

## Trusted Types

`require-trusted-types-for 'script'` in CSP forbids passing strings to dangerous sinks (`innerHTML`) without checking.

## Best practices

- First `Content-Security-Policy-Report-Only` and collecting violations.
- A list of allowed CORS origins, not reflecting any `Origin`.

## Common mistakes

- ❌ Reflecting `Origin` together with `Allow-Credentials`.
- ❌ An `href` from user data without checking the scheme (`javascript:`).

## Related materials

- [Authentication and sessions](../../../identity/overview.en.md)

## Sources

- [OWASP: CSRF Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [MDN: postMessage](https://developer.mozilla.org/en-US/docs/Web/API/Window/postMessage)
