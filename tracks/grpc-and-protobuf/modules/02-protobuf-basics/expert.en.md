---
title: "Protocol Buffers: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Protocol Buffers: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What is in the bytes

A message is a sequence of "tag + value" records where the tag encodes the field number and the wire type. A receiver skips unknown fields (and keeps them when serializing again). Details in the [wire format module](../11-wire-format/basics.en.md).

## Order and determinism

The order of fields in bytes is not guaranteed by the standard, and `map` contents may serialize in different orders. Do not compare or sign serialized bytes as if they were canonical.

## Well-known types

`google.protobuf.Timestamp`, `Duration`, `FieldMask`, `Empty`, `Struct`, `Any` and wrappers (`Int32Value` and others) are ready types from the library. There is no standard scalar for money: integer minor units or `google.type.Money` are used.

## proto2, proto3, editions

`syntax = "proto3"` is the most common variant; editions replace the proto2 and proto3 split with a set of configurable features.

## Reference

| Construct | Example |
|---|---|
| package | `package shop.v1;` |
| import | `import "google/protobuf/timestamp.proto";` |
| list | `repeated Item items = 3;` |
| dictionary | `map<string, string> labels = 4;` |
| presence | `optional string comment = 5;` |
| choice | `oneof payment { ... }` |
| reservation | `reserved 8, 9; reserved "old_name";` |

| Python | Action |
|---|---|
| `SerializeToString()` | to bytes |
| `Type.FromString(data)` | from bytes |
| `HasField(name)` | whether a field with presence is set |
| `WhichOneof(name)` | which field is chosen |
| `json_format` | JSON both ways |

## Gotchas

### Gotcha 1. Zero and "not set" look the same

For a scalar without `optional` `HasField` raises `ValueError` and the value is `0`, `""` or `false`.

### Gotcha 2. An unknown enum is not an error

`Order(status=42)` is accepted; a `switch` without a default branch misses it.

### Gotcha 3. Bytes as a cache key

Equal messages need not give equal bytes.

## Code review checklist

- [ ] Numbers are not changed or reused
- [ ] Enums have an `_UNSPECIFIED = 0` value
- [ ] `optional` where absence matters
- [ ] Frequent fields have numbers 1–15
- [ ] Time is `Timestamp`, money is not `double`
- [ ] The package contains a version

## Interview questions

**1. What identifies a field on the wire?**

<details><summary>Answer</summary>

The number, not the name.

</details>

**2. What happens to a default field without `optional`?**

<details><summary>Answer</summary>

It is not serialized.

</details>

**3. Why `optional`?**

<details><summary>Answer</summary>

To tell "not set" from the default value.

</details>

**4. What is `oneof`?**

<details><summary>Answer</summary>

At most one of the fields.

</details>

**5. Why does an enum start with 0?**

<details><summary>Answer</summary>

Zero is the default value; usually `_UNSPECIFIED`.

</details>

**6. Trick: does parsing fail on an unknown enum?**

<details><summary>Answer</summary>

No, the number is kept.

</details>

**7. Which numbers are cheaper?**

<details><summary>Answer</summary>

1–15.

</details>

**8. How to describe time?**

<details><summary>Answer</summary>

`google.protobuf.Timestamp`.

</details>

**9. Why is `int64` a string in JSON?**

<details><summary>Answer</summary>

JSON numbers in JavaScript lose precision above 2^53.

</details>

**10. Can messages be compared by bytes?**

<details><summary>Answer</summary>

There is no guarantee of a canonical form.

</details>

## Cheat sheet

```text
field number is the identity; never reuse it
defaults are not serialized; optional gives presence
oneof: at most one; enums are open; keep *_UNSPECIFIED = 0
numbers 1-15 take one tag byte
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Language Guide (proto3)](https://protobuf.dev/programming-guides/proto3/)
- [Field presence](https://protobuf.dev/programming-guides/field_presence/)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [ProtoJSON format](https://protobuf.dev/programming-guides/json/)
- [Python generated code guide](https://protobuf.dev/reference/python/python-generated/)
