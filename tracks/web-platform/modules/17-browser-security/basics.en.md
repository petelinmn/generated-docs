---
title: "Security in the browser: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Security in the browser: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 07](../07-forms/overview.en.md), [module 16](../16-caching-and-service-workers/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop shows buyers' reviews and takes the catalog from a separate API. A review with an `img` tag and a script inside can steal the session of everyone who reads it, and a request to the API is suddenly "blocked by CORS".

By the end you can explain what the browser forbids and why, set up CORS, output foreign text safely and limit scripts with a policy.

## The model: flats in a building

Every origin has its own flat: its cookies, storage and DOM. A neighbour cannot walk in. CORS is an invitation to a particular neighbour. XSS is a stranger who got inside your flat: the walls no longer help.

```mermaid
flowchart LR
  A["https://shop.example"] -->|fetch| B["https://api.example"]
  B -->|response + Access-Control-Allow-Origin| A
```

An origin is the triple scheme, host, port. `http://localhost:3000` and `http://localhost:4000` differ.

## Key concepts

**The same-origin policy** is the browser's basic rule: a script of one page does not read the data of another origin. Without it any open site could read your mail in the next tab using your own cookies.

**A cookie** is a small value the server asks the browser to store and send with requests to it. It usually holds a session identifier: whoever has it is you. That is why cookies are protected by separate attributes.

**CORS** (Cross-Origin Resource Sharing) is the server's way of telling the browser "a page of this origin may read this response". The server decides, the browser enforces; requests from a command-line tool or another server are not affected by these rules.

**XSS** (cross-site scripting) is a script you did not write running on your site. It works with the page's rights: reads the DOM, sends requests on the user's behalf, substitutes forms.

**Escaping** turns special characters into harmless ones: `<` becomes `&lt;`, and the browser shows the sign instead of starting a tag.

**CSP** (Content Security Policy) is a list of rules from the server about where a page may take scripts, styles and images from. It does not fix a vulnerability but keeps injected code from running.

## CORS

The API server is on port 4000, the page on 3000:

```js
// api.mjs
import http from 'node:http';
http.createServer((req, res) => {
  console.log(req.method, req.url);
  if (req.url === '/open' || req.url === '/put') res.setHeader('Access-Control-Allow-Origin', '*');
  if (req.method === 'OPTIONS') return res.writeHead(204, { 'Access-Control-Allow-Methods': 'PUT' }).end();
  res.end('ok data');
}).listen(4000);
```

```text
GET /closed: TypeError: Failed to fetch | api saw: GET /closed
GET /open (ACAO *): ok data | api saw: GET /open
PUT /put: ok data | api saw: OPTIONS /put, PUT /put
```

Reading it:

- The `/closed` request **reached the server** and was carried out; the browser merely did not give the response to the page. CORS does not protect a server from actions.
- The `Access-Control-Allow-Origin` header allowed reading.
- For `PUT` the browser first asked permission with an `OPTIONS` request (preflight).

With cookies `*` will not do: a specific origin and `Access-Control-Allow-Credentials: true` are needed.

## Cookies and storage

```js
// server sends: Set-Cookie: sid=1; HttpOnly; SameSite=Lax   and   Set-Cookie: theme=dark
console.log('document.cookie = ' + document.cookie);
```

```text
document.cookie = theme=dark
other origin sees localStorage token: null
```

An `HttpOnly` cookie is invisible to script, and another origin's storage is inaccessible.

| Attribute | Protects against |
|---|---|
| `HttpOnly` | reading by script |
| `Secure` | sending without HTTPS |
| `SameSite=Lax` / `Strict` | sending from other sites (CSRF) |

## XSS

```js
const review = '<img src="x" onerror="console.log(\'xss: onerror from innerHTML\')">';
box.innerHTML = review;          // runs the code
box.textContent = '<img src=x onerror=alert(1)>';  // shows text
console.log('textContent gives: ' + box.innerHTML);
```

```text
xss: onerror from innerHTML
textContent gives: &lt;img src=x onerror=alert(1)&gt;
```

`innerHTML` parses the string as markup, and the handler runs. `textContent` keeps text as text.

## CSP: the second line

A policy in a header says which scripts are allowed. A page with `Content-Security-Policy: script-src 'self' 'nonce-abc'`:

```html
<body>
<script>window.a = 'no nonce';</script>
<script nonce="abc">
  console.log('inline with nonce ran');
  document.addEventListener('securitypolicyviolation', e => console.log('violation: ' + e.effectiveDirective));
  const s = document.createElement('script'); s.textContent = 'window.b = 1'; document.body.append(s);
  document.body.insertAdjacentHTML('beforeend', '<img src="/none" onerror="window.c = 1">');
</script>
```

```text
inline with nonce ran
violation: script-src-elem
violation: script-src-elem
violation: script-src-attr
```

Only the script with the right `nonce` ran. The first `script-src-elem` violation comes from the script in the markup: the event is delivered asynchronously, and a listener added later still receives it; the second comes from the inserted script. The inserted script without it and the attribute handler were blocked. A `nonce` is random and new for every response.

## When to use what

Foreign text is output with `textContent` or framework templates. If foreign markup is needed, use a proven sanitizer (DOMPurify). CSP is always added as a second layer, not instead of escaping.

## Try it yourself

<details>
<summary>Remove <code>Access-Control-Allow-Origin</code> from <code>/put</code>.</summary>

`OPTIONS` gives no permission, and `PUT` is not sent at all.

</details>

<details>
<summary>Remove <code>HttpOnly</code> from <code>sid</code>.</summary>

`document.cookie` shows `sid` too, and an injected script can steal it.

</details>

<details>
<summary>Put <code>'unsafe-inline'</code> in the policy instead of the nonce.</summary>

All inline scripts and handlers run: protection against XSS nearly vanishes.

</details>

## Beginner mistakes

- ❌ Foreign data in `innerHTML`.
- ❌ "CORS protects the API".
- ❌ Tokens in `localStorage` without weighing the XSS risk.
- ❌ Secrets in page code.

## Summary

- Isolation is by origin.
- CORS loosens it for reading responses.
- Foreign text is output as text; CSP is the backup.
- Permission checks belong on the server.

**Next:** the last module — how to make your own isolated elements, [module 18](../18-web-components/overview.en.md). CSRF, iframes and headers are in [advanced theory](advanced.en.md).

## Related materials

- [Application security](../../../application-security/overview.en.md)

## Sources

- [MDN: Same-origin policy](https://developer.mozilla.org/en-US/docs/Web/Security/Defenses/Same-origin_policy)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
