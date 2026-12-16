---
title: "Protocol Buffers"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 02-protobuf-basics
part: 1
levels: [1, 2, 3, 4]
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Protocol Buffers** is a schema language and a binary format. Fields are identified by **numbers**, not names; ordinary proto3 fields have default values which are not sent, while `optional`, `oneof`, `repeated` and `map` describe the other cases.

## Key ideas

- A field is a number
- Defaults are not sent
- `optional` gives presence
- Enums are open
- Bytes are not canonical

## Minimal example

```python
from google.protobuf import json_format
import shop_pb2

order = shop_pb2.Order(id=7, status=shop_pb2.STATUS_PAID, labels={"source": "web"})
order.items.add(sku="tea", quantity=2)

data = order.SerializeToString()
copy = shop_pb2.Order.FromString(data)
print(len(data), "bytes")
print(copy, end="")
print(json_format.MessageToJson(copy, indent=None))
```

```text
28 bytes
id: 7
status: STATUS_PAID
items {
  sku: "tea"
  quantity: 2
}
labels {
  key: "source"
  value: "web"
}
{"id": "7", "status": "STATUS_PAID", "items": [{"sku": "tea", "quantity": 2}], "labels": {"source": "web"}}
```

## When you need this

- **Fits:** contracts between services, compact storage and queues.
- **Does not fit:** files that people read and edit.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the schema, generation, types |
| [2. Advanced](advanced.en.md) | presence, oneof, enums, numbers |
| [3. Expert](expert.en.md) | bytes, well-known types, editions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: the first service](../03-first-service/overview.en.md)
- [Schema evolution](../06-schema-evolution/overview.en.md)
- [Kafka: protobuf as a message format](../../../kafka/overview.en.md)
- [Python](../../../python/overview.en.md)
- [Track glossary](../../glossary.en.md)
