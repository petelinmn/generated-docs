---
title: "Cross-site requests: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site requests: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP, cookies, [XSS](../03-xss/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A user signs in to a bank and then opens a foreign page. That page holds a form that submits itself to the bank. The browser attaches the bank's cookie, and the server sees an ordinary request from a signed-in user.

## Origin and site

| Compared with `https://app.example.com` | Same origin? | Same site? |
|---|---|---|
| `https://app.example.com/a` | yes | yes |
| `https://api.example.com` | no | yes |
| `https://app.example.com:8443` | no | yes |
| `http://app.example.com` | no | no |
| `https://example.org` | no | no |

The same-origin policy stops a page from reading responses of another origin. Sending a form, an image or some `fetch` requests there is still possible.

## CSRF

CSRF (cross-site request forgery) is forging a request on behalf of the user. The attacker does not see the response; it is enough for the action to happen.

```html
<form method="post" action="https://bank.example/transfer">
  <input type="hidden" name="to" value="mallory">
  <input type="hidden" name="amount" value="100">
</form>
<script>document.forms[0].submit()</script>
```

## The SameSite attribute

`SameSite` decides whether a cookie is attached to cross-site requests.

| Value | When the cookie is sent from a foreign site |
|---|---|
| `Strict` | never |
| `Lax` | only on link clicks and other top-level navigation with a safe method |
| `None` | always; requires `Secure` |

A check in Edge 159: a server on `localhost` set three cookies (`lax`, `strict` and `plain` without `SameSite`), and a page on `127.0.0.1` called it. The server recorded:

```text
POST /form | cookies: - | Sec-Fetch-Site: cross-site
POST /text | cookies: - | Sec-Fetch-Site: cross-site
OPTIONS /json | cookies: - | Sec-Fetch-Site: cross-site
GET /link | cookies: lax plain | Sec-Fetch-Site: cross-site
POST /form-top | cookies: plain | Sec-Fetch-Site: cross-site
```

These are a form in a hidden frame, two `fetch` calls, a navigation to the bank page and a form submitted from the whole window. Note the last line: the cookie without `SameSite` went along with a cross-site `POST`. Edge treats it as `Lax` but still sends a freshly set cookie on a top-level `POST` navigation. Set `SameSite` explicitly.

## A token against CSRF

The server gives the page a random value and requires it back in the request. A foreign page cannot read the value because of the same-origin policy. Frameworks do this themselves: ASP.NET Core adds a token to forms and checks it.

## Beginner mistakes

- ❌ Deleting through a `GET /delete?id=5` link → ✅ `POST` or `DELETE`.
- ❌ "We use JSON, so CSRF is impossible" → ✅ check `Content-Type` and where the request came from.
- ❌ Relying on default browser behaviour → ✅ explicit `SameSite` and protection on the server.

## Related materials

- [HTTP: cookies and headers](../../../networks/modules/05-http/overview.en.md)
- [JavaScript security](../../../javascript/modules/20-security/overview.en.md)

## Sources

- [OWASP: CSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [MDN: Set-Cookie](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
- [MDN: Same-origin policy](https://developer.mozilla.org/en-US/docs/Web/Security/Defenses/Same-origin_policy)
