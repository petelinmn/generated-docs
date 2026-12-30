---
title: "Security in the browser: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Security in the browser: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Kinds of XSS

| Kind | Where the code comes from |
|---|---|
| reflected | from the request into the server response |
| stored | from a database |
| DOM | only in the browser: source → sink |

Sinks: `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write`, `eval`, `setTimeout` with a string, `location`, `javascript:` links.

## Simple requests and preflight

`GET`, `HEAD`, `POST` with "safe" headers and types (`text/plain`, a form) go without preflight. So CORS does not replace CSRF protection.

## Origin isolation

`Cross-Origin-Opener-Policy` and `Cross-Origin-Embedder-Policy` give `crossOriginIsolated` — needed for `SharedArrayBuffer`.

## A strict CSP

```http
Content-Security-Policy: script-src 'nonce-R4nd0m' 'strict-dynamic'; object-src 'none'; base-uri 'none'
```

Domain lists are bypassed more often than `nonce` with `strict-dynamic`.

## Gotchas

- "Same-site" is wider than "same-origin": subdomains of one site.
- A cookie `Path` is not a security boundary.
- A `meta` CSP does not support `frame-ancestors`.
- `SameSite=Lax` sends the cookie on a top-level link navigation.
- The `__Host-` prefix requires `Secure`, `Path=/` and forbids `Domain`.

## Trade-offs and alternatives

`HttpOnly` cookies protect a token from reading but need CSRF protection; a token in script memory is not sent automatically but is available to injected code. The BFF option keeps tokens on the server.

## Code review

Bad:

```js
res.setHeader('Access-Control-Allow-Origin', req.headers.origin);
res.setHeader('Access-Control-Allow-Credentials', 'true');
list.innerHTML += `<li>${review.text}</li>`;
```

Comments: any site reads personal responses; a review runs as markup.

Better:

```js
if (ALLOWED.has(req.headers.origin)) {
  res.setHeader('Access-Control-Allow-Origin', req.headers.origin);
  res.setHeader('Access-Control-Allow-Credentials', 'true');
  res.setHeader('Vary', 'Origin');
}
const li = document.createElement('li');
li.textContent = review.text;
list.append(li);
```

## Code review checklist

- Does foreign data reach dangerous sinks?
- Where do allowed origins come from?
- Are there `HttpOnly`, `Secure`, `SameSite`?
- Is the message `origin` checked?
- Does the server check permissions?

## Interview questions

**1. What is an origin?**

<details><summary>Answer</summary>

Scheme, host, port.

</details>

**2. Does a request blocked by CORS arrive?**

<details><summary>Answer</summary>

A simple one does; the response is not available.

</details>

**3. What is a preflight?**

<details><summary>Answer</summary>

A preliminary `OPTIONS`.

</details>

**4. Kinds of XSS?**

<details><summary>Answer</summary>

Reflected, stored, DOM.

</details>

**5. How to protect?**

<details><summary>Answer</summary>

Escaping, safe APIs, CSP.

</details>

**6. What is CSRF?**

<details><summary>Answer</summary>

A request on the user's behalf from another site.

</details>

**7. What does `HttpOnly` give?**

<details><summary>Answer</summary>

Script cannot read the cookie.

</details>

**8. Why a `nonce`?**

<details><summary>Answer</summary>

To allow particular inline scripts.

</details>

**9. What is clickjacking?**

<details><summary>Answer</summary>

Clicks on an invisible foreign frame; protection is `frame-ancestors`.

</details>

**10. What is SRI?**

<details><summary>Answer</summary>

Checking a file hash.

</details>

**11. Can checks in the page be trusted?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

- `textContent` · CSP with a nonce · `HttpOnly; Secure; SameSite` · an origin list.

## Related materials

- [Web components](../18-web-components/overview.en.md)

## Sources

- [OWASP: XSS Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [web.dev: Strict CSP](https://web.dev/articles/strict-csp)
