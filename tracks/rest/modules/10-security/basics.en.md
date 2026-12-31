---
title: "10 · Security: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 10 · Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [06 · Errors](../06-errors/basics.en.md) · **Time:** ~1 h

## What this module is about

In the tea shop the buyer Alice opened her order at `/orders/1` and out of curiosity typed `/orders/2`. If the server showed Bob's order, that is a leak, with no hacking at all. By the end the reader can tell authentication from authorization, close other people's objects and understands what CORS does.

## Setup

Save the server to `shop.py` and run `python shop.py`:

```python
import hashlib
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

# SHA-256 of a token -> user. Real tokens are random and issued by an authorization server.
USERS = {hashlib.sha256(token).hexdigest(): name
         for token, name in ((b"alice-token", "alice"), (b"bob-token", "bob"))}
orders = {1: {"id": 1, "owner": "alice", "status": "new", "comment": ""},
          2: {"id": 2, "owner": "bob", "status": "new", "comment": ""}}
invoices = {1: {"id": 1, "owner": "alice", "total": 1400},
            2: {"id": 2, "owner": "bob", "total": 500}}
ORIGINS = {"https://shop.tea.example"}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        if body is not None:
            media = "application/problem+json" if status >= 400 else "application/json"
            self.send_header("Content-Type", media)
        if status != 204:
            self.send_header("Content-Length", str(len(data)))
        origin = self.headers.get("Origin")
        if origin in ORIGINS:
            self.send_header("Access-Control-Allow-Origin", origin)
        self.send_header("Vary", "Origin")
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title, headers=()):
        self.reply(status, {"title": title, "status": status}, headers)

    def user(self):
        scheme, _, token = self.headers.get("Authorization", "").partition(" ")
        name = USERS.get(hashlib.sha256(token.encode()).hexdigest()) if scheme.lower() == "bearer" else None
        if name is None:
            self.problem(401, "Unauthorized", [("WWW-Authenticate", 'Bearer realm="tea"')])
        return name

    def find(self, table, prefix):
        number = self.path.removeprefix(prefix)
        return table.get(int(number)) if number.isdecimal() else None

    def do_OPTIONS(self):
        """Preflight: the browser asks before sending the real request."""
        self.reply(204, headers=[("Access-Control-Allow-Methods", "GET, PATCH"),
                                 ("Access-Control-Allow-Headers", "Authorization, Content-Type")]
                   if self.headers.get("Origin") in ORIGINS else [])

    def do_GET(self):
        user = self.user()
        if user is None:
            return
        if self.path.startswith("/orders/"):
            order = self.find(orders, "/orders/")
            if order is None or order["owner"] != user:
                return self.problem(404, "Not Found")
            return self.reply(200, order)
        if self.path.startswith("/invoices/"):
            invoice = self.find(invoices, "/invoices/")  # no owner check
            return self.reply(200, invoice) if invoice else self.problem(404, "Not Found")
        self.problem(404, "Not Found")

    def do_PATCH(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        user = self.user()
        if user is None:
            return
        order = self.find(orders, "/orders/")
        if order is None or order["owner"] != user:
            return self.problem(404, "Not Found")
        try:
            patch = json.loads(raw)
        except ValueError:
            return self.problem(400, "Malformed JSON")
        if not isinstance(patch, dict) or set(patch) - {"comment"}:
            return self.problem(422, "Only the comment can be changed")
        order.update(patch)
        self.reply(200, order)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs. The server is for training: it listens on `127.0.0.1` without TLS, and the tokens are written in the code. A real API allows neither.

## The model: a pass and doors

A guard at the entrance checks your pass — that is **authentication** (who you are). But a pass to the building does not open every office: each door has its own check — that is **authorization** (what you may do).

```mermaid
flowchart LR
  R["request"] --> T["TLS"] --> A{"who is it?"}
  A -->|"unknown"| U["401"]
  A -->|"user"| O{"may touch this object?"}
  O -->|"no"| N["404"]
  O -->|"yes"| F{"may change these fields?"}
  F -->|"no"| V["422"]
  F -->|"yes"| OK["2xx"]
```

**TLS** encrypts the connection and confirms that the server is the right one; without it the token is visible to everyone on the way. More in the [TLS module](../../../networks/modules/06-tls/overview.en.md).

## Who came

```bash
curl -i http://127.0.0.1:8765/orders/1
```

```text
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json
Content-Length: 40
Vary: Origin
WWW-Authenticate: Bearer realm="tea"

{"title": "Unauthorized", "status": 401}
```

`401` means "not identified", despite its name. `WWW-Authenticate` states the expected scheme. A **bearer token** is a string that grants access to anyone who presents it, so it is guarded like a password.

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token'
```

```text
{"id": 1, "owner": "alice", "status": "new", "comment": ""}
```

The server stores not the tokens but their hashes: a leaked table yields no usable keys.

## Someone else's object

```bash
curl -i http://127.0.0.1:8765/orders/2 -H 'Authorization: Bearer alice-token'
```

```text
HTTP/1.1 404 Not Found

{"title": "Not Found", "status": 404}
```

The response is the same as for a missing order: Alice does not learn whether order 2 exists. Now the neighbouring address:

```bash
curl -i http://127.0.0.1:8765/invoices/2 -H 'Authorization: Bearer alice-token'
```

```text
HTTP/1.1 200 OK

{"id": 2, "owner": "bob", "total": 500}
```

Alice reads Bob's invoice. The owner check was forgotten in the invoice handler. This is **broken object level authorization** (BOLA, also known as IDOR) — the first item of the OWASP API Security Top 10. Replacing numbers with random UUIDs makes guessing harder but does not replace the check: identifiers end up in links and logs.

## Extra fields

Alice tries to declare the order paid:

```bash
curl -i -X PATCH http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token' -d '{"status":"paid"}'
```

```text
HTTP/1.1 422 Unprocessable Content

{"title": "Only the comment can be changed", "status": 422}
```

The object is hers, the field is not. If a server merges the request body into the record as a whole, the client changes anything: that is **mass assignment**. Allowed fields are listed explicitly. The comment can be changed:

```bash
curl -i -X PATCH http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token' -d '{"comment":"after 6 pm"}'
```

```text
{"id": 1, "owner": "alice", "status": "new", "comment": "after 6 pm"}
```

## CORS

A browser does not let a page of one **origin** (scheme, host, port) read responses of another until that one permits it. The permission is **CORS**. Before a request with `Authorization` the browser itself sends a preliminary `OPTIONS`:

```bash
curl -i -X OPTIONS http://127.0.0.1:8765/orders/1 -H 'Origin: https://shop.tea.example' -H 'Access-Control-Request-Method: PATCH'
```

```text
HTTP/1.1 204 No Content
Access-Control-Allow-Origin: https://shop.tea.example
Vary: Origin
Access-Control-Allow-Methods: GET, PATCH
Access-Control-Allow-Headers: Authorization, Content-Type
```

With `Origin: https://evil.example` there are no permission headers, and the browser will not send the real request. But the same `GET` from `curl` with that `Origin` and a token gets `200`: CORS restricts only the browser and protects the user, not the API.

## When to use what

| Sign-in way | Fits | Does not fit |
|---|---|---|
| API key | server calls server, per-client accounting | code that reaches the user |
| OAuth 2.0 | access on a user's behalf, third-party apps | a one-command script |
| Session cookie | your own web UI on the same site | third-party clients |
| Mutual TLS | services inside a company, banks | mass users |

## Try it yourself

<details>
<summary>Request /orders/99 and /orders/2 as Alice. Is there a difference?</summary>

No: both are `404`. That is the point.

</details>

<details>
<summary>Send a PATCH with {"owner": "bob"} to your own order.</summary>

`422`: the field is not in the allowed set.

</details>

<details>
<summary>Replace alice-token with a wrong one.</summary>

`401`, as without the header: the server does not hint what exactly is wrong.

</details>

## Beginner mistakes

- ❌ Only the sign-in is checked → ✅ check the owner in every handler.
- ❌ A token in the address → ✅ in a header: addresses are logged.
- ❌ "CORS protects the API" → ✅ authentication and authorization protect it.
- ❌ The whole request body into the database → ✅ a list of allowed fields.

## Summary

- TLS is mandatory, a token is a secret.
- `401` — not identified; other people's objects hide behind `404`.
- The owner is checked on every object, fields against a list.
- CORS is a permission for the browser, not server protection.

**Next:** the API rules are described in words and code. How to write them so that both people and programs can read them is in module [11 · OpenAPI and the contract](../11-openapi-and-contracts/basics.en.md).

## Related materials

- [API security](../../../application-security/modules/11-api-security/basics.en.md)

## Sources

- [RFC 6750: Bearer Token Usage](https://www.rfc-editor.org/rfc/rfc6750.html)
- [OWASP API Security Top 10 2023](https://owasp.org/API-Security/editions/2023/en/0x11-t10/)
- [Fetch Standard: CORS protocol](https://fetch.spec.whatwg.org/#http-cors-protocol)
