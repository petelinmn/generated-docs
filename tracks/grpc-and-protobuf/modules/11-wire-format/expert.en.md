---
title: "The wire format: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# The wire format: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Wire types

| Type | Meaning | Used for |
|---|---|---|
| 0 | varint | `int32`, `int64`, `uint32`, `sint*`, `bool`, `enum` |
| 1 | 8 bytes | `fixed64`, `sfixed64`, `double` |
| 2 | length + bytes | `string`, `bytes`, messages, packed lists |
| 5 | 4 bytes | `fixed32`, `sfixed32`, `float` |

Types 3 and 4 are the obsolete groups.

## What follows from this

- A nested message is indistinguishable on the wire from a string or bytes: the schema decides the type.
- If a scalar field occurs twice, the last value is taken; messages are merged.
- Repeated numbers in proto3 are packed into one record.

## HPACK

HTTP/2 headers are compressed: repeated paths and metadata take much less in the second call. So the contents of `HEADERS` cannot be read without the connection state, and the example shows only frame types.

## Reference

| Number | A good type |
|---|---|
| small non-negative | `int32`, `uint32` |
| often negative | `sint32`, `sint64` |
| big random (hash, id) | `fixed32`, `fixed64` |

| gRPC prefix | Size |
|---|---|
| compression flag | 1 byte |
| message length (big-endian) | 4 bytes |

## Gotchas

### Gotcha 1. Negative numbers in `int32`

They take 11 bytes with the tag; use `sint32`.

### Gotcha 2. Parsing with a wrong schema "succeeds"

Type 2 values are interchangeable: bytes may be taken for a nested message.

### Gotcha 3. One `DATA` is one message

Not guaranteed: a big message is cut into several frames, and one frame may hold several.

## Code review checklist

- [ ] Number types are chosen by range
- [ ] Frequent fields have numbers 1–15
- [ ] Lists of numbers are packed
- [ ] Nobody relies on field order
- [ ] Debugging proxies do not stay in production
- [ ] Secrets do not get into traffic dumps

## Interview questions

**1. What is a varint?**

<details><summary>Answer</summary>

A variable-length number: 7 bits per byte.

</details>

**2. How is a tag built?**

<details><summary>Answer</summary>

The field number and the wire type.

</details>

**3. Why ZigZag?**

<details><summary>Answer</summary>

So that small negatives are short.

</details>

**4. How many bytes is the gRPC message prefix?**

<details><summary>Answer</summary>

Five.

</details>

**5. Trick: is the field name visible in bytes?**

<details><summary>Answer</summary>

No.

</details>

**6. How does a string differ from a nested message on the wire?**

<details><summary>Answer</summary>

Not at all by type.

</details>

**7. What is packed?**

<details><summary>Answer</summary>

All elements of a list in one record.

</details>

**8. Where is `grpc-status`?**

<details><summary>Answer</summary>

In the final `HEADERS`.

</details>

**9. What is HPACK?**

<details><summary>Answer</summary>

HTTP/2 header compression.

</details>

**10. What is a stream in HTTP/2?**

<details><summary>Answer</summary>

An independent sequence of frames inside a connection.

</details>

## Cheat sheet

```text
tag = field << 3 | wire_type; varint = 7 bits per byte
negative int32 is 10 bytes; sint32 uses zigzag
gRPC message = 1 flag byte + 4 length bytes + protobuf
call = HEADERS, DATA..., HEADERS (trailers)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113.html)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541.html)
