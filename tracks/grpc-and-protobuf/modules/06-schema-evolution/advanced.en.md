---
title: "Schema evolution: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Schema evolution: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How to break compatibility

`bad.proto`:

```protobuf
syntax = "proto3";
package bad;

message User {
  sint32 id = 1;              // different encoding of the same number
  string full_name = 2;
  string phone = 3;           // reuses the number of the removed email
}
```

`broken.py`:

```python
import v1_pb2, bad_pb2

old = v1_pb2.User(id=7, name="Ann", email="ann@example.com").SerializeToString()
new = bad_pb2.User.FromString(old)
print("id:", new.id)
print("phone:", new.phone)
```

```text
id: -4
phone: ann@example.com
```

There is no error, and the data is spoiled: `7` was read as `-4` (another integer encoding) and the old email became a "phone".

## What is allowed

| Change | Safe? |
|---|---|
| add a field with a new number | yes |
| rename a field | on the wire yes; breaks JSON and source code |
| delete a field and reserve its number and name | yes |
| `int32` ↔ `int64`, `uint32`, `bool` | wire compatible, values may be truncated |
| `int32` ↔ `sint32` | no |
| change a number | no |
| reuse a number | no |
| add an enum value | yes, if receivers handle unknown ones |

## Service versions

An incompatible change is a new package (`acme.users.v2`) and a new service next to the old one while clients move.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Editions overview](https://protobuf.dev/editions/overview/)
- [Versioning gRPC services](https://learn.microsoft.com/en-us/aspnet/core/grpc/versioning)
