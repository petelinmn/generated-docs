---
title: "Cross-site requests: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site requests: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Fetch Metadata

Modern browsers report in the `Sec-Fetch-Site` header where a request came from: `same-origin`, `same-site`, `cross-site` or `none` (the user typed the address). A page cannot forge this header. The server rejects cross-site requests that change state. If the header is absent, a fallback is needed: comparing `Origin`.

## What ASP.NET Core 11 does

In .NET 11, apps built with `WebApplication.CreateBuilder` get automatic CSRF protection based on these headers. A check on an app with no configuration at all (`/form` accepts form fields, `/json` a JSON body):

```text
form same-origin: 200
form cross-site: 400
form same-site: 400
form foreign Origin: 400
form no browser headers: 200
json cross-site: 200
```

Three conclusions:

- `same-site` is rejected too: a neighbouring subdomain is not treated as your own.
- A request without `Sec-Fetch-Site` and `Origin` is allowed: it is not a browser.
- The rejection takes effect where a form is read (MVC, form binding in minimal APIs, Blazor SSR). An endpoint with a JSON body is not rejected by itself.

It can be turned off per endpoint with `DisableAntiforgery()`. The antiforgery tokens of `AddAntiforgery` and `UseAntiforgery` remain available for older apps and as an extra layer.

## Tokens

| Scheme | How it works | Condition |
|---|---|---|
| synchronizer token | the token is kept in the server session | the server has state |
| signed double-submit cookie | the token is in a cookie and in the request, signed with HMAC and bound to the session | stateless |
| naive double-submit | cookie and field are compared without a signature | do not use: bypassed if the attacker can write cookies |

```python
import hashlib, hmac, secrets

key = secrets.token_bytes(32)

def issue(session_id):
    nonce = secrets.token_hex(16)
    mac = hmac.new(key, f"{session_id}!{nonce}".encode(), hashlib.sha256).hexdigest()
    return f"{mac}.{nonce}"

def check(session_id, token):
    mac, _, nonce = token.partition(".")
    expected = hmac.new(key, f"{session_id}!{nonce}".encode(), hashlib.sha256).hexdigest()
    return hmac.compare_digest(mac.encode(), expected.encode())

t = issue("alice")
print(check("alice", t))
print(check("mallory", t))
print(check("alice", "0" * 64 + ".abc"))
```

```text
True
False
False
```

## CORS

CORS (cross-origin resource sharing) is permission for another origin to read a response. The server answers with `Access-Control-Allow-Origin`, and the browser decides whether to hand the response to the script.

```csharp
builder.Services.AddCors(o => o.AddPolicy("front", p => p
    .WithOrigins("https://app.example").AllowCredentials().WithMethods("GET", "PUT").WithHeaders("Content-Type")));
```

Answers to `GET /me` with different `Origin` values:

```text
https://app.example: 200, allow=https://app.example, body=secret
https://evil.example: 200, allow=-, body=secret
http://app.example: 200, allow=-, body=secret
```

The server executed all three requests and returned the body. No header means the browser will not show the response to the script, but the action on the server has already happened. CORS does not protect against CSRF and does not replace authorization.

## Preflight

Before a "non-simple" request the browser sends `OPTIONS`. Only `GET`, `HEAD` and `POST` with safelisted headers and a `Content-Type` of `application/x-www-form-urlencoded`, `multipart/form-data` or `text/plain` go without a preflight. That is why in the experiment above the `text/plain` request reached the server, while for the `application/json` request only `OPTIONS` arrived.

```text
preflight: 204
Access-Control-Allow-Credentials: true
Access-Control-Allow-Headers: Content-Type
Access-Control-Allow-Methods: GET,PUT
Access-Control-Allow-Origin: https://app.example
```

## Clickjacking

A foreign page shows yours in a transparent frame, and the user clicks an invisible button. Forbid framing:

```text
Content-Security-Policy: frame-ancestors 'none'
X-Frame-Options: DENY
```

`frame-ancestors` is the modern way, `X-Frame-Options` is for old browsers. `SameSite` helps too: in a frame on a foreign site the cookie is not attached.

## Best practices

- Session cookie: `__Host-`, `Secure`, `HttpOnly`, explicit `SameSite`.
- In CORS, list exact origins; do not reflect the received `Origin`.
- For critical actions ask for the password or a second factor.
- Protect the sign-in form as well: an attacker can sign the victim in to the attacker's account (login CSRF).

## Common mistakes

- ❌ `SetIsOriginAllowed(_ => true)` together with `AllowCredentials()` → ✅ `WithOrigins(...)`.
- ❌ `origin.EndsWith("bank.example")` → ✅ exact comparison.
- ❌ Allowing the `null` origin → ✅ sandboxes and local files, for example, get it.

## Related materials

- [Blazor security](../../../blazor/modules/18-security/overview.en.md)
- [Angular security](../../../angular/modules/18-security/overview.en.md)

## Sources

- [ASP.NET Core: anti-request forgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-11.0)
- [ASP.NET Core: CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-11.0)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
