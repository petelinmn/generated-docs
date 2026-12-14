---
title: "Cross-site requests: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site requests: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The browser answers three different questions by three different rules.

| Question | Rule |
|---|---|
| may the script read the response | same-origin policy and CORS |
| is the cookie attached | `SameSite`, `Domain`, `Path`, `Secure` |
| is a preflight needed | method, headers, `Content-Type` |

```mermaid
sequenceDiagram
    participant E as evil.example
    participant B as Browser
    participant S as bank.example
    E->>B: fetch PUT, credentials include
    B->>S: OPTIONS, Origin: evil.example
    S-->>B: no Access-Control-Allow-Origin
    Note over B: PUT is never sent
```

## Reference

### Cookie prefixes

| Prefix | Requirements |
|---|---|
| `__Secure-` | the `Secure` attribute, set over HTTPS |
| `__Host-` | `Secure`, no `Domain`, `Path=/` |

`__Host-` stops a subdomain from replacing your cookie.

### CORS headers

| Header | Purpose |
|---|---|
| `Access-Control-Allow-Origin` | one origin or `*` |
| `Access-Control-Allow-Credentials` | allow cookies; `*` does not work with it |
| `Access-Control-Allow-Methods` | methods for the preflight |
| `Access-Control-Allow-Headers` | request headers |
| `Access-Control-Expose-Headers` | which response headers the script sees |
| `Access-Control-Max-Age` | how long to cache the preflight |

If the server picks the origin from the request, add `Vary: Origin`, or a cache will return someone else's answer.

### Fetch Metadata headers

| Header | Values |
|---|---|
| `Sec-Fetch-Site` | `same-origin`, `same-site`, `cross-site`, `none` |
| `Sec-Fetch-Mode` | `navigate`, `cors`, `no-cors`, `same-origin`, `websocket` |
| `Sec-Fetch-Dest` | `document`, `iframe`, `image`, `empty` and others |

## Gotchas

### AllowAnyOrigin with credentials

```csharp
c.AllowAnyOrigin().AllowCredentials()
```

A .NET 11 app will not work and reports:

```text
The CORS protocol does not allow specifying a wildcard (any) origin and credentials at the same time. Configure the CORS policy by listing individual origins if credentials needs to be supported.
```

The workaround with `SetIsOriginAllowed(_ => true)` raises no error but leaves the hole: any site reads the user's data.

### Comparing part of the origin string

```python
ALLOWED = "https://bank.example"
for origin in ["https://bank.example", "https://bank.example.evil.net", "https://evilbank.example", "null"]:
    print(origin, origin.startswith(ALLOWED), origin.endswith("bank.example"), origin == ALLOWED)
```

```text
https://bank.example True True True
https://bank.example.evil.net True False False
https://evilbank.example False True False
null False False False
```

### Same-site does not mean trusted

`evil.example.com` and `app.example.com` are one site. A taken-over subdomain sends requests with `Strict` cookies and can overwrite a cookie for the whole domain.

### SameSite ignores ports

`http://localhost:8001` and `http://localhost:8002` are one site but different origins. Local services on neighbouring ports receive each other's cookies: cookies are not isolated by port.

### WebSocket

The same-origin policy does not restrict opening a WebSocket, and cookies are attached by the usual rules. The server must check `Origin` on connection itself, otherwise the connection can be hijacked from a foreign page (cross-site WebSocket hijacking).

## Trade-offs and alternatives

- `Strict` breaks arriving through a link in an email: the user looks signed out. A common answer is two cookies: `Lax` for reading and `Strict` for changes.
- A token in the `Authorization` header removes CSRF, but it has to be stored somewhere, and then the damage from XSS grows.
- A Fetch Metadata check is simpler than tokens and needs no state, but relies on the browser.
- A shared domain for frontend and API (through a reverse proxy) makes CORS unnecessary.

## Interview questions

**1. What is CSRF?**

<details><summary>Answer</summary>

A foreign page makes the browser send a request with the user's credentials.

</details>

**2. Does CORS protect against CSRF?**

<details><summary>Answer</summary>

No. A simple request reaches the server; CORS only hides the response.

</details>

**3. How does an origin differ from a site?**

<details><summary>Answer</summary>

An origin is scheme, host and port. A site is scheme and registrable domain; port and subdomains do not matter.

</details>

**4. What does `SameSite=Lax` do?**

<details><summary>Answer</summary>

It sends the cookie from a foreign site only on top-level navigation with a safe method.

</details>

**5. When does an API not need CSRF protection?**

<details><summary>Answer</summary>

When the browser does not attach credentials by itself: a token in `Authorization`, for example.

</details>

**6. Why does XSS beat CSRF protection?**

<details><summary>Answer</summary>

The script runs on your origin: it reads the token and sends requests that look like your own.

</details>

**7. What is a preflight?**

<details><summary>Answer</summary>

An `OPTIONS` request with which the browser asks permission before sending a non-simple request.

</details>

**8. Why is `*` not allowed with credentials?**

<details><summary>Answer</summary>

Otherwise any site would read the data of a signed-in user; the browser rejects such a response.

</details>

**9. Why bind a CSRF token to the session?**

<details><summary>Answer</summary>

Otherwise the attacker plants the attacker's own valid token on the victim.

</details>

**10. What is clickjacking and how is it prevented?**

<details><summary>Answer</summary>

A click on an invisible page in a frame. The defence is `frame-ancestors` and `X-Frame-Options`.

</details>

**11. Is a sign-in without CSRF protection safe?**

<details><summary>Answer</summary>

No: the victim can be signed in to the attacker's account, and whatever they enter ends up there.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| state change | not `GET`, check `Sec-Fetch-Site` and `Origin`, a token |
| session cookie | `__Host-`, `Secure`, `HttpOnly`, `SameSite=Lax` or `Strict` |
| frontend on another origin | exact list of origins in CORS |
| WebSocket | check `Origin` |
| frames | `frame-ancestors` |

## Related materials

- [HTTP](../../../networks/modules/05-http/overview.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [MDN: Set-Cookie, cookie prefixes](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
- [MDN: Sec-Fetch-Site](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Sec-Fetch-Site)
- [OWASP: Clickjacking Defense Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Clickjacking_Defense_Cheat_Sheet.html)
- [OWASP: WebSocket Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/WebSocket_Security_Cheat_Sheet.html)
