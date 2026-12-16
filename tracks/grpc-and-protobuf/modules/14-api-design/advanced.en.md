---
title: "API design: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# API design: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Partial update

`mask.py`:

```python
from google.protobuf import field_mask_pb2

import library_pb2 as pb

stored = pb.Book(id=1, title="Dune", author="Herbert", year=1965)
request = pb.UpdateBookRequest(book=pb.Book(id=1, title="Dune (revised)"),
                               update_mask=field_mask_pb2.FieldMask(paths=["title"]))

request.update_mask.MergeMessage(request.book, stored, replace_message_field=True, replace_repeated_field=True)
print(stored, end="")

naive = pb.Book(id=1, title="Dune", author="Herbert", year=1965)
naive.CopyFrom(request.book)                      # without a mask the other fields are lost
print("---")
print(naive, end="")
```

```text
id: 1
title: "Dune (revised)"
author: "Herbert"
year: 1965
---
id: 1
title: "Dune (revised)"
```

With the mask only `title` changed. Replacing the whole object lost the author and the year.

## Names and structure

- a package with a version: `library.v1`;
- a `LibraryService` service, methods `GetBook`, `ListBooks`, `CreateBook`, `UpdateBook`, `DeleteBook`;
- each method has its own `XxxRequest` and `XxxResponse`, so fields can be added without breaking;
- enums with `_UNSPECIFIED = 0`.

## Long-running operations

If work takes minutes, a method returns an operation at once (`google.longrunning.Operation`) and the client polls it or subscribes. A call with a huge deadline is fragile: a broken connection loses the result.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Google API Improvement Proposals](https://google.aip.dev/general)
- [AIP-158: Pagination](https://google.aip.dev/158)
- [AIP-134: Update](https://google.aip.dev/134)
- [AIP-151: Long-running operations](https://google.aip.dev/151)
- [Buf style guide](https://buf.build/docs/best-practices/style-guide/)
