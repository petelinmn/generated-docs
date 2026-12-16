---
title: "Schema evolution: basics"
lang: en
track: grpc-and-protobuf
kind: module
doc: basics
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Schema evolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Protocol Buffers](../02-protobuf-basics/overview.en.md) · **Time:** ~2 h

The module is about which `.proto` changes are safe and what happens when the rules are broken. The output is copied from a run: .NET SDK 11 with `Grpc.AspNetCore` 2.85 and `Grpc.Tools`, Python with `grpcio` 1.86 and `protobuf` 7.37 (protoc 35.1). Servers listen on a free loopback port.

## Two versions of a schema

`v1.proto`:

```protobuf
syntax = "proto3";
package v1;

message User {
  int32 id = 1;
  string name = 2;
  string email = 3;
}
```

`v2.proto`:

```protobuf
syntax = "proto3";
package v2;

message User {
  int64 id = 1;               // int32 -> int64 is wire compatible
  string full_name = 2;       // renamed, same number
  reserved 3;                 // email was removed
  reserved "email";
  optional string phone = 4;  // new field
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. v1.proto v2.proto bad.proto
```

## Compatibility both ways

`compat.py`:

```python
import v1_pb2, v2_pb2

old = v1_pb2.User(id=7, name="Ann", email="ann@example.com").SerializeToString()
new = v2_pb2.User.FromString(old)
print("new reads old:", new.id, new.full_name, new.HasField("phone"))

data = v2_pb2.User(id=8, full_name="Bob", phone="555").SerializeToString()
back = v1_pb2.User.FromString(data)
print("old reads new:", back.id, back.name, repr(back.email))

# an old service in the middle: parse, change, send on
back.name = "Robert"
relayed = v2_pb2.User.FromString(back.SerializeToString())
print("after relay:", relayed.full_name, relayed.phone)
```

```text
new reads old: 7 Ann False
old reads new: 8 Bob ''
after relay: Robert 555
```

- New code reads old data: the missing field is simply absent.
- Old code reads new data: it skips the unknown field.
- A field the old service does not know survives relaying: `phone` arrived after parsing and serializing again in v1.

## What to remember

- The number is the contract
- `reserved` for the removed
- Not all types are interchangeable
- Compatibility errors are silent
- Breaking means a new version

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Editions overview](https://protobuf.dev/editions/overview/)
- [Versioning gRPC services](https://learn.microsoft.com/en-us/aspnet/core/grpc/versioning)
