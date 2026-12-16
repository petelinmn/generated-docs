---
title: "Protocol Buffers: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [RPC and gRPC](../01-rpc-and-grpc-intro/overview.en.md) · **Time:** ~2 h

The module is about how to describe messages and how the generated classes behave. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## The schema

`shop.proto`:

```protobuf
syntax = "proto3";

package shop.v1;

enum Status {
  STATUS_UNSPECIFIED = 0;   // the zero value is the default
  STATUS_NEW = 1;
  STATUS_PAID = 2;
}

message Item {
  string sku = 1;
  uint32 quantity = 2;
}

message Order {
  int64 id = 1;
  Status status = 2;
  repeated Item items = 3;
  map<string, string> labels = 4;
  optional string comment = 5;
  oneof payment {
    string card_token = 6;
    string invoice_number = 7;
  }
}
```

## Generation and serialization

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. shop.proto
```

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

In the JSON form `int64` is a string and an enum is the value name.

## Types

| Type | Examples |
|---|---|
| integers | `int32`, `int64`, `uint32`, `sint32`, `fixed64` |
| fractional | `float`, `double` |
| other scalars | `bool`, `string` (UTF-8), `bytes` |
| composite | `message`, `enum`, `repeated`, `map`, `oneof` |

## What to remember

- A field is a number
- Defaults are not sent
- `optional` gives presence
- Enums are open
- Bytes are not canonical

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [Field presence](https://protobuf.dev/programming-guides/field_presence/)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [ProtoJSON format](https://protobuf.dev/programming-guides/json/)
- [Python generated code guide](https://protobuf.dev/reference/python/python-generated/)
