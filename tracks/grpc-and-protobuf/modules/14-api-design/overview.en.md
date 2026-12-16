---
title: "API design"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 14-api-design
part: 3
levels: [1, 2, 3, 4]
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# API design

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A good gRPC API is predictable: resources and standard methods, **separate request and response messages**, pagination with an opaque token, partial update with **FieldMask** and long-running operations instead of long calls.

## Key ideas

- Own request and response
- A list is always paginated
- Update with a mask
- Long work is an operation
- The version is in the package

## Minimal example

```python
import base64

import library_pb2 as pb

BOOKS = [pb.Book(id=i, title=f"Book {i}") for i in (1, 2, 4, 7, 9)]
MAX_PAGE = 100


def list_books(request):
    after = int(base64.urlsafe_b64decode(request.page_token) or 0) if request.page_token else 0
    size = min(request.page_size or 2, MAX_PAGE)
    rows = [b for b in BOOKS if b.id > after][: size + 1]          # one extra row shows "there is more"
    token = base64.urlsafe_b64encode(str(rows[size - 1].id).encode()).decode() if len(rows) > size else ""
    return pb.ListBooksResponse(books=rows[:size], next_page_token=token)


token = ""
while True:
    page = list_books(pb.ListBooksRequest(page_size=2, page_token=token))
    print([b.id for b in page.books], repr(page.next_page_token))
    token = page.next_page_token
    if not token:
        break
```

```text
[1, 2] 'Mg=='
[4, 7] 'Nw=='
[9] ''
```

## When you need this

- **A public or shared API:** follow these rules from day one.
- **An internal prototype:** at least a package with a version and own Request/Response.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | pagination |
| [2. Advanced](advanced.en.md) | FieldMask, names, long-running operations |
| [3. Expert](expert.en.md) | idempotency, tokens, versions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: alternatives](../15-alternatives/overview.en.md)
- [Architecture and system design: API design](../../../system-design/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [PostgreSQL: keyset pagination](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
