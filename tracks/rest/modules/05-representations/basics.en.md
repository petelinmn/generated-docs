---
title: "05 · Representations: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 05 · Representations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [01 · HTTP for APIs](../01-http-basics/basics.en.md), JSON · **Time:** ~1 h

## What this module is about

The orders of the "Tea Stall" are read by the application and by accounting: the application needs JSON, accounting needs a CSV table. And in JSON itself the team already has questions: why did the order number "change" in the browser, and why did a sum become `0.30000000000000004`. By the end of the module the reader can return a resource in several formats and write values so that they cannot be read in different ways.

## Preparation

Save the server as `shop.py` and run `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

order = {"id": "9007199254740993", "createdAt": "2026-12-31T09:30:00Z",
         "total": {"amount": "1290.00", "currency": "RUB"}, "comment": None}


def as_csv():
    return f"id,total,currency\r\n{order['id']},{order['total']['amount']},{order['total']['currency']}\r\n"


OFFERS = {"application/json": lambda: json.dumps(order), "text/csv": as_csv}


def choose(accept):
    ranges = []
    for item in (accept or "*/*").split(","):
        media, *params = [part.strip() for part in item.split(";")]
        q = 1.0
        for param in params:
            if param.startswith("q="):
                q = float(param[2:])
        ranges.append((media, q))
    best, best_q = None, 0.0
    for offer in OFFERS:
        main = offer.split("/")[0]
        matches = [(media.count("*"), q) for media, q in ranges if media in (offer, main + "/*", "*/*")]
        if matches:
            q = min(matches)[1]
            if q > best_q:
                best, best_q = offer, q
    return best


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, media, text):
        data = text.encode()
        self.send_response(status)
        self.send_header("Content-Type", media + "; charset=utf-8")
        self.send_header("Vary", "Accept")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def do_GET(self):
        if self.path != "/orders/1":
            return self.reply(404, "application/json", '{"error": "not found"}')
        media = choose(self.headers.get("Accept"))
        if media is None:
            return self.reply(406, "application/json", json.dumps({"supported": list(OFFERS)}))
        self.reply(200, media, OFFERS[media]())


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs.

## The model: one order, different papers

An order exists in the database. The customer gets a receipt printed, the warehouse a delivery note. These are different **representations** of one resource. Choosing a representation by the client's wishes is called **content negotiation**.

```mermaid
flowchart LR
  R["order 1"] --> N{"Accept"}
  N -->|"application/json"| J["JSON"]
  N -->|"text/csv"| C["CSV"]
  N -->|"application/xml"| E["406"]
```

A format is called a **media type**: `application/json`, `text/csv`, `image/png`.

## Accept and Content-Type

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Accept: */*'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Vary: Accept
Content-Length: 131

{"id": "9007199254740993", "createdAt": "2026-12-31T09:30:00Z", "total": {"amount": "1290.00", "currency": "RUB"}, "comment": null}
```

`*/*` means "any", and the server takes its main format. Now ask for a table:

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Accept: text/csv'
```

```text
HTTP/1.1 200 OK
Content-Type: text/csv; charset=utf-8
Vary: Accept
Content-Length: 49

id,total,currency
9007199254740993,1290.00,RUB
```

The same address, the same resource, different bytes. `Vary: Accept` warns a cache that the response depends on the `Accept` header. And if there is no such format:

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Accept: application/xml'
```

```text
HTTP/1.1 406 Not Acceptable
Content-Type: application/json; charset=utf-8
Vary: Accept
Content-Length: 47

{"supported": ["application/json", "text/csv"]}
```

`406` says "I cannot return it like that". Do not confuse it with `415`: that one is about the format of the body the client sent.

## Numbers

JSON does not limit the size of a number, programs do. JavaScript stores numbers as 64-bit floating point:

```javascript
const o = JSON.parse('{"id": 9007199254740993, "a": 0.1, "b": 0.2}');
console.log(o.id, o.a + o.b);
```

```text
9007199254740992 0.30000000000000004
```

The identifier changed by one without any error: integers are exact only up to 2^53 − 1. That is why large identifiers are sent as strings, like `"id"` in the example.

## Money

The second figure in the same output shows that decimal fractions are inexact in binary form. Two reliable ways:

| Way | Example | Note |
|---|---|---|
| An integer in minor units | `{"amount": 129000, "currency": "RUB"}` | one has to know how many digits the currency has |
| A decimal string | `{"amount": "1290.00", "currency": "RUB"}` | the client parses it into a decimal type |

An amount without a currency is not an amount: the currency code (ISO 4217) is sent next to it.

## Dates and time

A point in time is written as a string by RFC 3339: `2026-12-31T09:30:00Z`. `Z` means UTC; an offset may be given: `2026-12-31T12:30:00+03:00` is the same moment. A string without a zone is read differently on different machines. A date without a time (`2026-12-31`, for example a delivery day) is a separate type: it is not turned into midnight UTC.

## Names and empty values

The naming style (`createdAt` or `created_at`) is chosen once. Three states of a field differ:

| Notation | Usual meaning |
|---|---|
| `"comment": "call first"` | there is a value |
| `"comment": null` | there is no value |
| no field | not sent or not to be seen |

An empty collection is `[]`, not `null`: the client needs no separate check.

## When to use

| Format | Strength | When to take it |
|---|---|---|
| JSON | readable, supported everywhere | the main format of an API |
| CSV | opens in a spreadsheet editor | exports of flat lists |
| [Protocol Buffers](../../../grpc-and-protobuf/overview.en.md) | compactness and a schema | internal calls with heavy traffic |
| XML | required by existing systems | integrations |

## Try it yourself

<details>
<summary>Send Accept: text/* — which format arrives?</summary>

CSV: of the server's offers only `text/csv` fits `text/*`.

</details>

<details>
<summary>Send Accept: application/json;q=0.5, text/csv — what will the server choose?</summary>

CSV. `q` is the weight of a preference: CSV has 1 by default, JSON 0.5.

</details>

<details>
<summary>Remove the quotes around id in the order dictionary and read the response in a browser — what changes?</summary>

The JSON on the wire will be correct, but `JSON.parse` will return `9007199254740992`.

</details>

## Beginner mistakes

- ❌ The format in the address and in the header at once and inconsistently → ✅ one main way.
- ❌ Money as a fractional number → ✅ minor units or a string, with a currency.
- ❌ `"31.12.2026 12:30"` → ✅ `"2026-12-31T09:30:00Z"`.
- ❌ Returning `200` with JSON when only XML was asked for, without saying so → ✅ decide and document: `406` or a default format.

## Summary

- There is one resource, there may be several representations.
- `Accept` asks, `Content-Type` names, `406` refuses.
- A response depending on a header declares `Vary`.
- Large integers and money need special notation.
- Time carries a zone; the rules for `null` are uniform.

**Next:** in this module an error looked now like `{"error": ...}`, now like `{"supported": ...}`. A single error format is the topic of [06 · Errors](../06-errors/basics.en.md).

## Related materials

- [Networks · HTTP](../../../networks/modules/05-http/overview.en.md)

## Sources

- [RFC 9110: content negotiation](https://www.rfc-editor.org/rfc/rfc9110.html#name-content-negotiation)
- [RFC 8259: JSON](https://www.rfc-editor.org/rfc/rfc8259.html)
- [RFC 3339: date and time](https://www.rfc-editor.org/rfc/rfc3339.html)
