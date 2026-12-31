---
title: "07 · Collections: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 07 · Collections: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [03 · Resources and URIs](../03-resource-modeling/basics.en.md), [06 · Errors](../06-errors/basics.en.md) · **Time:** ~1 h

## What this module is about

The tea shop had five products, and `GET /products` returned all of them. A year later there are thousands: the response weighs megabytes, a buyer's phone parses it for seconds, the database reads the whole table. Earlier modules showed that a collection is a [resource](../03-resource-modeling/basics.en.md) and that a bad request gets [Problem Details](../06-errors/basics.en.md). By the end the reader can return a collection in pages, filter and sort it, and choose between an offset and a cursor.

## Setup

Save the server to `shop.py` and run `python shop.py`:

```python
import base64
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qsl, urlencode, urlsplit

products = [
    {"id": 1, "name": "sencha", "kind": "green", "price": 700},
    {"id": 2, "name": "puer", "kind": "dark", "price": 1500},
    {"id": 3, "name": "assam", "kind": "black", "price": 500},
    {"id": 4, "name": "gyokuro", "kind": "green", "price": 2400},
    {"id": 5, "name": "keemun", "kind": "black", "price": 900},
]
ALLOWED = {"limit", "offset", "cursor", "sort", "kind", "fields"}
SORTS = {"id", "-id", "price", "-price"}


def encode(key):
    return base64.urlsafe_b64encode(json.dumps(key).encode()).decode()


def number(query, name, default):
    value = query.get(name, str(default))
    if not value.isdecimal():
        raise ValueError(name + " must be a non-negative integer")
    return int(value)


def decode(cursor):
    try:
        key = json.loads(base64.urlsafe_b64decode(cursor))
    except ValueError:
        key = None
    if not (isinstance(key, list) and len(key) == 2 and all(type(v) is int for v in key)):
        raise ValueError("bad cursor")
    return key


def list_products(query):
    unknown = set(query) - ALLOWED
    if unknown:
        raise ValueError("unknown parameter: " + ", ".join(sorted(unknown)))
    sort = query.get("sort", "id")
    if sort not in SORTS:
        raise ValueError("unknown sort: " + sort)
    limit = number(query, "limit", 2)
    if not 1 <= limit <= 100:
        raise ValueError("limit must be from 1 to 100")
    field, sign = sort.lstrip("-"), -1 if sort.startswith("-") else 1

    def key(product):
        return [sign * product[field], product["id"]]  # id breaks ties

    items = sorted((p for p in products if query.get("kind") in (None, p["kind"])), key=key)
    if "cursor" in query:
        last = decode(query["cursor"])
        items = [p for p in items if key(p) > last]
    else:
        items = items[number(query, "offset", 0):]
    page, rest = items[:limit], items[limit:]
    body = {"items": page}
    if rest:
        params = {k: v for k, v in query.items() if k not in ("offset", "cursor")}
        params["cursor"] = encode(key(page[-1]))
        body["next"] = "/products?" + urlencode(params)
    if "fields" in query:
        names = query["fields"].split(",")
        body["items"] = [{n: p[n] for n in names if n in p} for p in page]
    return body


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_body(self, status, body, media="application/json", headers=()):
        data = json.dumps(body).encode()
        self.send_response(status)
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def do_GET(self):
        url = urlsplit(self.path)
        if url.path != "/products":
            return self.send_body(404, {"title": "Not Found", "status": 404}, "application/problem+json")
        try:
            body = list_products(dict(parse_qsl(url.query)))
        except ValueError as error:
            problem = {"title": "Bad query", "status": 400, "detail": str(error)}
            return self.send_body(400, problem, "application/problem+json")
        links = [("Link", f'<{body["next"]}>; rel="next"')] if "next" in body else []
        self.send_body(200, body, headers=links)

    def do_POST(self):
        product = json.loads(self.rfile.read(int(self.headers.get("Content-Length", 0))))
        product["id"] = len(products) + 1
        products.append(product)
        self.send_body(201, product, headers=[("Location", f"/products/{product['id']}")])


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs. The default page size is 2 so that pages show up with five products; a real API uses 20–100.

## The model: a bookmark versus a page number

A book can be opened "at page 3" or where the bookmark is. Glue a new leaf at the front and page three becomes a different page, while the bookmark stays at the same place in the text. **Pagination** (returning a list in parts) works the same way: by **offset** ("skip N items") or by **cursor** ("give what follows this item").

```mermaid
flowchart LR
  L["all products"] --> F["filter"] --> S["sort"] --> P["cut one page"] --> R["items + next link"]
```

The order of steps matters: the page is cut from an already filtered and ordered list.

## The first page

```bash
curl -i "http://127.0.0.1:8765/products?sort=price"
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 184
Link: </products?sort=price&cursor=WzcwMCwgMV0%3D>; rel="next"

{"items": [{"id": 3, "name": "assam", "kind": "black", "price": 500}, {"id": 1, "name": "sencha", "kind": "green", "price": 700}], "next": "/products?sort=price&cursor=WzcwMCwgMV0%3D"}
```

The response is an object, not a bare array: next to `items` there is room for a link and other facts about the page. The `next` link is repeated in the `Link` header (RFC 8288); one way is enough, as long as it is the same across the API. The client does not build the address itself. When nothing follows, `next` is absent.

## Offset over changing data

While the buyer looks at the first page, a cheap product is added. Then the buyer asks for the second page by offset:

```bash
curl -i -X POST http://127.0.0.1:8765/products -d '{"name":"bancha","kind":"green","price":300}'
curl -i "http://127.0.0.1:8765/products?sort=price&offset=2"
```

```text
{"items": [{"id": 1, "name": "sencha", "kind": "green", "price": 700}, {"id": 5, "name": "keemun", "kind": "black", "price": 900}], ...}
```

`sencha` arrived a second time. The new product took the first place and shifted everyone by one. A deletion would do the opposite: an item would vanish between pages, and nobody would notice.

## The cursor

The same moment, but following the `next` link from the first response:

```bash
curl -i "http://127.0.0.1:8765/products?sort=price&cursor=WzcwMCwgMV0%3D"
```

```text
{"items": [{"id": 5, "name": "keemun", "kind": "black", "price": 900}, {"id": 2, "name": "puer", "kind": "dark", "price": 1500}], ...}
```

No repeats. A **cursor** is a string in which the server recorded the key of the last returned item: here the price `700` and `id` `1`, encoded in base64. The next page is the items whose key is greater. Insertions at the front do not affect it.

The `id` in the key is there because of equal prices: without it two products at 700 are indistinguishable, and one of them can get lost at a page boundary.

## Filters, sorting, fields

```bash
curl -i "http://127.0.0.1:8765/products?kind=green&sort=-price&fields=name,price"
```

```text
{"items": [{"name": "gyokuro", "price": 2400}, {"name": "sencha", "price": 700}], "next": "/products?kind=green&sort=-price&fields=name%2Cprice&cursor=Wy03MDAsIDFd"}
```

- `kind=green` is a **filter**: the parameter name matches the field name.
- `sort=-price` means descending price; a minus before the name is a common convention.
- `fields=name,price` is **field selection**: a mobile list needs no descriptions or photos.

The `next` link kept the filter, the sorting and the fields: the next page belongs to the same query.

## A bad query

```bash
curl -i "http://127.0.0.1:8765/products?colour=red"
curl -i "http://127.0.0.1:8765/products?limit=1000"
```

```text
{"title": "Bad query", "status": 400, "detail": "unknown parameter: colour"}
{"title": "Bad query", "status": 400, "detail": "limit must be from 1 to 100"}
```

Both responses are `400`. A silently skipped filter would return all products, and the client would think they are all red. Many APIs still ignore unknown parameters for compatibility; the choice has to be made once and documented. The `limit` bound protects the server.

## When to use what

| Way | Fits | Does not fit |
|---|---|---|
| Offset (`offset`, `page`) | page numbers, jumping to the middle, small lists | frequent inserts, deep pages |
| Cursor | feeds, synchronisation, large tables | "open page 57" |
| No pages | a short fixed dictionary | anything that grows |
| [GraphQL](../../../graphql/overview.en.md) | the client picks fields and relations | too much for a simple API |

## Try it yourself

<details>
<summary>What does ?offset=50 return — an error or an empty list?</summary>

`200` and `{"items": []}` without `next`: the request is valid, there is just nothing past the end.

</details>

<details>
<summary>After the first page add the most expensive product. Will a cursor walk see it?</summary>

Yes: it lands at the end, that is, after the cursor.

</details>

<details>
<summary>What happens if a cursor from sort=price is sent with sort=-price?</summary>

An empty list without an error: the key `[700, 1]` means nothing for the reverse order. See the [expert level](expert.en.md).

</details>

## Beginner mistakes

- ❌ `GET` returns the whole collection → ✅ pages from day one: adding them later is a breaking change.
- ❌ Sorting only by a non-unique field → ✅ add `id`.
- ❌ The client builds the cursor → ✅ it takes `next`.
- ❌ Any `limit` is accepted → ✅ a bound on the server.

## Summary

- A collection is returned as an object with `items` and a link to the next page.
- An offset repeats and skips items when data changes; a cursor does not.
- The order is unambiguous thanks to `id`.
- Filters, `sort` and `fields` live in the query string, and their set is closed.

**Next:** the list is read again and again, and two administrators edit one product. Caching and protection against a lost update are in module [08 · Caching and concurrency](../08-caching-and-concurrency/basics.en.md).

## Related materials

- [PostgreSQL indexes](../../../postgresql/modules/05-indexes/basics.en.md)

## Sources

- [RFC 8288: Web Linking](https://www.rfc-editor.org/rfc/rfc8288.html)
- [RFC 3986: Query](https://www.rfc-editor.org/rfc/rfc3986.html#section-3.4)
