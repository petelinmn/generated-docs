---
title: "The wire format"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 11-wire-format
part: 3
levels: [1, 2, 3, 4]
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# The wire format

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A protobuf message is "tag + value" records where numbers are encoded as **varint**. gRPC adds a 5-byte prefix to each message and carries it in **HTTP/2** frames.

## Key ideas

- No names in the bytes
- Variable-length numbers
- Negatives as `sint`
- A 5-byte prefix per message
- The status is in trailers

## Minimal example

```python
import wire_pb2


def varint(n):
    out = bytearray()
    while True:
        byte, n = n & 0x7F, n >> 7
        out.append(byte | (0x80 if n else 0))     # high bit: "more bytes follow"
        if not n:
            return bytes(out)


def zigzag(n):
    return (n << 1) ^ (n >> 31)                   # small negatives become small positives


print("150      ->", varint(150).hex(" "))
tag = lambda field, wire_type: varint(field << 3 | wire_type)
mine = tag(1, 0) + varint(150) + tag(2, 2) + varint(2) + b"hi" + tag(3, 0) + varint(zigzag(-1))
real = wire_pb2.Sample(a=150, b="hi", c=-1).SerializeToString()
print("by hand :", mine.hex(" "))
print("protobuf:", real.hex(" "))
print("int32 -1:", len(wire_pb2.Sample(d=-1).SerializeToString()), "bytes")
print("sint32 -1:", len(wire_pb2.Sample(c=-1).SerializeToString()), "bytes")
print("packed  :", wire_pb2.Sample(e=[1, 2, 300]).SerializeToString().hex(" "))
```

```text
150      -> 96 01
by hand : 08 96 01 12 02 68 69 18 01
protobuf: 08 96 01 12 02 68 69 18 01
int32 -1: 11 bytes
sint32 -1: 2 bytes
packed  : 2a 04 01 02 ac 02
```

## When you need this

- **Useful:** debugging, estimating sizes, choosing types.
- **Not needed:** for ordinary service development.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | varint, tags, ZigZag by hand |
| [2. Advanced](advanced.en.md) | HTTP/2 frames through a proxy |
| [3. Expert](expert.en.md) | wire types, HPACK |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: performance](../12-performance/overview.en.md)
- [Schema evolution](../06-schema-evolution/overview.en.md)
- [Networks: HTTP/2](../../../networks/overview.en.md)
- [Computer architecture: number representation](../../../computer-architecture/overview.en.md)
- [Track glossary](../../glossary.en.md)
