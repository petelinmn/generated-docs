---
title: "14 · Design review and alternatives: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 14 · Design review and alternatives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [04 · Methods and status codes](../04-methods-and-status-codes/basics.en.md), [10 · Security](../10-security/basics.en.md) · **Time:** ~1 h

## What this module is about

A pull request arrives at the tea shop: "added getting and deleting orders". The code works, the tests pass. By the end the reader can find the problems in such a change, rank them by importance and decide whether REST is needed here at all.

## Setup

Save the submitted server to `shop.py` and run `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

orders = [{"id": 1, "owner": "alice", "total": 1400}, {"id": 2, "owner": "bob", "total": 500}]


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        # "Get orders" endpoint from a pull request
        if self.path.startswith("/getOrders"):
            owner = self.path.partition("?user=")[2]
            found = [o for o in orders if not owner or o["owner"] == owner]
            body = {"success": True, "data": found}
        elif self.path.startswith("/deleteOrder?id="):
            orders[:] = [o for o in orders if str(o["id"]) != self.path.partition("=")[2]]
            body = {"success": True}
        else:
            body = {"success": False, "error": "not found"}
        self.send_response(200)
        self.end_headers()
        self.wfile.write(json.dumps(body).encode())


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs.

## The model: accepting a house

A house is not accepted by the colour of its walls: first the load-bearing structures and wiring, then the doors, then the finish. An API is the same: first whatever leads to a leak or data loss.

```mermaid
flowchart TD
  A["1. access and data loss"] --> B["2. HTTP semantics"] --> C["3. growth: pages, limits"] --> D["4. evolution"] --> E["5. naming"]
```

## What the submitted code does

```bash
curl -i http://127.0.0.1:8765/getOrders
curl -i "http://127.0.0.1:8765/deleteOrder?id=2"
curl -i http://127.0.0.1:8765/nothing
```

```text
HTTP/1.0 200 OK

{"success": true, "data": [{"id": 1, "owner": "alice", "total": 1400}, {"id": 2, "owner": "bob", "total": 500}]}
```

```text
HTTP/1.0 200 OK

{"success": true}
```

```text
HTTP/1.0 200 OK

{"success": false, "error": "not found"}
```

## Remarks by importance

| No. | What | Consequence | Importance |
|---|---|---|---|
| 1 | no authentication | anyone sees and deletes everything | blocker |
| 2 | `?user=` decides whose orders to show | another's data by changing a parameter | blocker |
| 3 | deletion through `GET` | following a link or a crawler deletes an order | blocker |
| 4 | always `200` | clients, caches and monitoring take an error for success | high |
| 5 | no `Content-Type` | the client guesses the format | medium |
| 6 | the whole list without pages | the response grows without bound | medium |
| 7 | verbs in addresses | addresses differ from the rest of the API | low |
| 8 | `HTTP/1.0` | one connection per request | low |

A remark useful to the author names the place, the consequence and the fix: "`GET /deleteOrder` changes data; a link prefetch will delete an order. Make it `DELETE /orders/{id}`".

## The fixed version

Save to `fixed.py` and run it instead of `shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

orders = {1: {"id": 1, "owner": "alice", "total": 1400}, 2: {"id": 2, "owner": "bob", "total": 500}}
TOKENS = {"Bearer alice-token": "alice", "Bearer bob-token": "bob"}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        if body is not None:
            self.send_header("Content-Type", "application/problem+json" if status >= 400 else "application/json")
        if status != 204:
            self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title, headers=()):
        self.reply(status, {"title": title, "status": status}, headers)

    def user(self):
        name = TOKENS.get(self.headers.get("Authorization"))
        if name is None:
            self.problem(401, "Unauthorized", [("WWW-Authenticate", "Bearer")])
        return name

    def own_order(self, user):
        number = self.path.removeprefix("/orders/")
        order = orders.get(int(number)) if number.isdecimal() else None
        return order if order and order["owner"] == user else None

    def do_GET(self):
        user = self.user()
        if user is None:
            return
        if self.path == "/orders":
            return self.reply(200, {"items": [o for o in orders.values() if o["owner"] == user]})
        order = self.own_order(user)
        return self.reply(200, order) if order else self.problem(404, "Not Found")

    def do_DELETE(self):
        user = self.user()
        if user is None:
            return
        order = self.own_order(user)
        if order is None:
            return self.problem(404, "Not Found")
        del orders[order["id"]]
        self.reply(204)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

```bash
curl -i http://127.0.0.1:8765/orders
curl -i http://127.0.0.1:8765/orders -H 'Authorization: Bearer alice-token'
curl -i -X DELETE http://127.0.0.1:8765/orders/2 -H 'Authorization: Bearer alice-token'
curl -i -X DELETE http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token'
```

The responses in order (error bodies omitted):

```text
HTTP/1.1 401 Unauthorized
HTTP/1.1 200 OK            {"items": [{"id": 1, "owner": "alice", "total": 1400}]}
HTTP/1.1 404 Not Found
HTTP/1.1 204 No Content
```

The owner comes from the token, not from a parameter; someone else's order is indistinguishable from a missing one. Pages are not added here: that is the next remark, not a reason to hold back the leak fix. The debt is recorded.

## When to use what

REST is not the answer to everything.

| Criterion | REST | [gRPC](../../../grpc-and-protobuf/overview.en.md) | [GraphQL](../../../graphql/overview.en.md) |
|---|---|---|---|
| contract | OpenAPI, optional | `.proto`, mandatory | a schema, mandatory |
| clients | any | generated code needed; from a browser through gRPC-Web | a library or a plain `POST` |
| HTTP cache | out of the box | no | takes effort |
| streams | SSE | built in, both ways | subscriptions |
| field selection | limited | no | the main property |
| fits | public APIs, integrations | calls between your own services | different screens with different data |

Styles are combined: gRPC inside, REST outside.

## Try it yourself

<details>
<summary>Run POST /orders against the fixed server.</summary>

`501` with an HTML page: the standard library's response. One more remark — the error format; it should be `405` with `Allow` and Problem Details.

</details>

<details>
<summary>Delete order 1 twice. Is it idempotent with different codes?</summary>

Yes: `204`, then `404`, and the server state is the same.

</details>

<details>
<summary>Call the submitted /getOrders?user= with an empty value.</summary>

All orders come back: an empty string turns the filter off.

</details>

## Beginner mistakes

- ❌ A review starts with names → ✅ with access and data.
- ❌ "I do not like it" → ✅ the consequence and an example.
- ❌ Twenty remarks without priority → ✅ mark the blockers.
- ❌ A review after the mobile client is released → ✅ review the description before the code.

## Summary

- The order of checking: access, semantics, growth, evolution, names.
- A remark = place, consequence, fix.
- Shared rules save arguments.
- REST, gRPC and GraphQL solve different problems.

**Next:** implementing such an API is covered in the [ASP.NET Core](../../../aspnet-core/overview.en.md) track.

## Related materials

- [API security](../../../application-security/modules/11-api-security/basics.en.md)

## Sources

- [RFC 9110: Safe Methods](https://www.rfc-editor.org/rfc/rfc9110.html#name-safe-methods)
- [OWASP API Security Top 10 2023](https://owasp.org/API-Security/editions/2023/en/0x11-t10/)
