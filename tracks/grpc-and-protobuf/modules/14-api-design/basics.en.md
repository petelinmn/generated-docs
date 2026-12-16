---
title: "API design: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# API design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Schema evolution](../06-schema-evolution/overview.en.md), [Errors and deadlines](../05-errors-and-deadlines/overview.en.md) · **Time:** ~3 h

The module is about the techniques described in Google API Improvement Proposals (AIP). The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## Pagination

`library.proto`:

```protobuf
syntax = "proto3";
package library.v1;

import "google/protobuf/field_mask.proto";

message Book {
  int64 id = 1;
  string title = 2;
  string author = 3;
  uint32 year = 4;
}

message ListBooksRequest {
  uint32 page_size = 1;
  string page_token = 2;        // opaque for the client
}

message ListBooksResponse {
  repeated Book books = 1;
  string next_page_token = 2;   // empty on the last page
}

message UpdateBookRequest {
  Book book = 1;
  google.protobuf.FieldMask update_mask = 2;
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. library.proto
```

`paging.py`:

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

The token is opaque to the client, the last page gives an empty token, and the server limits the page size itself.

## What to remember

- Own request and response
- A list is always paginated
- Update with a mask
- Long work is an operation
- The version is in the package

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Google API Improvement Proposals](https://google.aip.dev/general)
- [AIP-158: Pagination](https://google.aip.dev/158)
- [AIP-134: Update](https://google.aip.dev/134)
- [AIP-151: Long-running operations](https://google.aip.dev/151)
- [Buf style guide](https://buf.build/docs/best-practices/style-guide/)
