---
title: "Protocol Buffers: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Defaults and presence

```python
import shop_pb2

empty = shop_pb2.Order()
print(repr(empty.id), empty.status, list(empty.items))
print("bytes:", empty.SerializeToString())

zero = shop_pb2.Order(id=0, comment="")
print("bytes:", zero.SerializeToString())        # only the optional field is written
print(zero.HasField("comment"), empty.HasField("comment"))
try:
    empty.HasField("id")
except ValueError as error:
    print(error)
```

```text
0 0 []
bytes: b''
bytes: b'*\x00'
True False
Field shop.v1.Order.id does not have presence.
```

An ordinary proto3 field does not tell "not set" from zero or an empty string. If the difference matters, write `optional` (or use a nested message).

## oneof

```python
import shop_pb2

order = shop_pb2.Order()
order.card_token = "tok_1"
print(order.WhichOneof("payment"))
order.invoice_number = "INV-5"                   # clears card_token
print(order.WhichOneof("payment"), repr(order.card_token))
```

```text
card_token
invoice_number ''
```

At most one of the `oneof` fields is set.

## Type errors and enums

```python
import shop_pb2

order = shop_pb2.Order(status=42)                # an unknown number is accepted: proto3 enums are open
print(order.status)
try:
    order.id = "7"
except TypeError as error:
    print(type(error).__name__)
try:
    order.items.add(quantity=-1)
except ValueError as error:
    print(type(error).__name__)
```

```text
42
TypeError
ValueError
```

An unknown enum number is kept: this way a new sender does not break an old receiver. So code must have an "unknown value" branch.

## Field numbers

- numbers 1–15 take one tag byte: give them to frequent fields;
- a published number is not changed or reused;
- the 19000–19999 range is reserved for the implementation.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [Field presence](https://protobuf.dev/programming-guides/field_presence/)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [ProtoJSON format](https://protobuf.dev/programming-guides/json/)
- [Python generated code guide](https://protobuf.dev/reference/python/python-generated/)
