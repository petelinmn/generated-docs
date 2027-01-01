---
title: "Schema evolution"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 06-schema-evolution
part: 2
levels: [1, 2, 3, 4]
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Schema evolution

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Old and new versions of clients and servers work together if the rules are kept: **numbers are not reused**, removed fields are reserved, types change only to compatible ones.

## Key ideas

- The number is the contract
- `reserved` for the removed
- Not all types are interchangeable
- Compatibility errors are silent
- Breaking means a new version

## Minimal example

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

## When you need this

- **Always:** as soon as more than one deployment uses the schema.
- **Especially:** messages that lie in queues and storages.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | two versions and compatibility |
| [2. Advanced](advanced.en.md) | breakage and the table of changes |
| [3. Expert](expert.en.md) | editions, unknown fields |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: metadata and interceptors](../07-metadata-and-interceptors/overview.en.md)
- [The wire format](../11-wire-format/overview.en.md)
- [Kafka: evolution of message schemas](../../../kafka/overview.en.md)
- [Architecture and system design](../../../system-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [03 · Contracts and evolution (Go microservices)](../../../go-microservices/modules/03-contracts/overview.en.md)
